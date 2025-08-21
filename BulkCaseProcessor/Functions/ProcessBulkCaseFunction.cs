using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;
using BulkCaseProcessor.Models;
using BulkCaseProcessor.Services;

namespace BulkCaseProcessor.Functions
{
    public sealed class ProcessBulkCaseFunction
    {
        private readonly ILogger _logger;
        private readonly IBulkCaseRepository _repo;
        private readonly ICaseSender _sender;

        public ProcessBulkCaseFunction(ILoggerFactory loggerFactory, IBulkCaseRepository repo, ICaseSender sender)
        {
            _logger = loggerFactory.CreateLogger<ProcessBulkCaseFunction>();
            _repo = repo;
            _sender = sender;
        }

        public sealed class RequestDto
        {
            public int BatchId { get; set; }
            public bool OnlyUnprocessed { get; set; } = true;
            public int MaxConcurrency { get; set; } = 5;
        }

        public sealed class ResponseDto
        {
            public int BatchId { get; set; }
            public int TotalRows { get; set; }
            public int Success { get; set; }
            public int Failed { get; set; }
            public int MarkedProcessed { get; set; }
            public int Skipped { get; set; }
        }

        [Function("ProcessBulkCase")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "bulkcase/process")] HttpRequestData req,
            FunctionContext ctx)
        {
            var body = await JsonSerializer.DeserializeAsync<RequestDto>(req.Body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (body == null || body.BatchId <= 0)
            {
                var bad = req.CreateResponse(HttpStatusCode.BadRequest);
                await bad.WriteStringAsync("Provide a valid JSON body with positive 'batchId'.");
                return bad;
            }

            _logger.LogInformation("Processing BatchId {BatchId} (OnlyUnprocessed={OnlyUnprocessed})", body.BatchId, body.OnlyUnprocessed);

            var rows = await _repo.GetByBatchIdAsync(body.BatchId, body.OnlyUnprocessed);
            if (rows.Count == 0)
            {
                var none = req.CreateResponse(HttpStatusCode.OK);
                await none.WriteStringAsync($"No rows found for BatchId {body.BatchId} (OnlyUnprocessed={body.OnlyUnprocessed}).");
                return none;
            }

            var success = 0;
            var failed = 0;
            var marked = 0;
            var skipped = 0;

            var maxConc = body.MaxConcurrency < 1 ? 1 : body.MaxConcurrency;
            using var throttler = new SemaphoreSlim(maxConc);

            var tasks = rows.Select(async row =>
            {
                await throttler.WaitAsync();
                try
                {
                    // Map DB row -> WebAppCase payload
                    var payload = MapToWebAppCase(row);

                    var ok = await _sender.SendCaseAsync(payload);
                    if (ok)
                    {
                        Interlocked.Increment(ref success);
                        await _repo.MarkProcessedAsync(row.BulkCaseId);
                        Interlocked.Increment(ref marked);
                    }
                    else
                    {
                        Interlocked.Increment(ref failed);
                        _logger.LogWarning("Case API failed for BulkCaseId {Id}", row.BulkCaseId);
                    }
                }
                catch (System.Exception ex)
                {
                    Interlocked.Increment(ref failed);
                    _logger.LogError(ex, "Exception for BulkCaseId {Id}", row.BulkCaseId);
                }
                finally
                {
                    throttler.Release();
                }
            }).ToArray();

            await Task.WhenAll(tasks);

            var respDto = new ResponseDto
            {
                BatchId = body.BatchId,
                TotalRows = rows.Count,
                Success = success,
                Failed = failed,
                MarkedProcessed = marked,
                Skipped = skipped
            };

            var resp = req.CreateResponse(HttpStatusCode.OK);
            await resp.WriteAsJsonAsync(respDto);
            return resp;
        }

        private static WebAppCase MapToWebAppCase(BulkCaseRecord r)
        {
            return new WebAppCase
            {
                ProductDetails = new Product
                {
                    SerialNumber = r.SerialNumber,
                    EquipmentNumber = r.EquipmentNumber,
                    EquipmentId = r.EquipmentId,
                    EquipmentDescription = r.EquipmentDescription,
                    ProductFamily = r.ProductFamily,
                    ProductModel = r.ProductModel,
                    ItemNumber = r.ItemNumber,
                    ItemDescription = r.ItemDescription,
                    IsParent = r.IsParent,
                    ParentSerialNumber = r.ParentSerialNumber
                },
                CustomerDetails = new Customer
                {
                    CustomerName = r.CustomerName,
                    CustomerNumber = r.CustomerNumber,
                    SiteName = r.SiteName,
                    SiteNumber = r.SiteNumber,
                    SiteLocation = r.SiteLocation,
                    CustomerPONumber = r.CustomerPONumber,
                    CompanyCode = r.CompanyCode
                },
                ProductIssue = new ProductIssue
                {
                    ProblemDescription = r.ProblemDescription,
                    IssueDescription = r.IssueDescription,
                    SymptomCode = r.SymptomCode
                },
                ServiceDetails = new ServiceDetails
                {
                    ServiceProviderCode = r.ServiceProviderCode,
                    CaseOpenedByCode = r.CaseOpenedByCode,
                    ResourceGroup = r.ResourceGroup
                },
                SLA = new SLA
                {
                    SlaDate = r.SlaDate,
                    SlaTime = r.SlaTime
                },
                CaseType = r.ServiceWorkOrderType,     // choose your own mapping if different
                CaseStatus = r.ProblemStatus,
                CaseReferenceNumber = null,            // not in table; fill if you have it
                SourceId = 0,                          // set if you have a constant/source
                ServiceWorkOrderType = r.ServiceWorkOrderType,
                RequiredCode = r.CompanyCode,
                // Others left as defaults/empty; populate if you have sources
                CreatedBy = r.CaseOpenedByCode ?? string.Empty,
                MachineArea = r.ResourceGroup ?? string.Empty,
                MachineStatus = string.Empty,
                CancelReason = string.Empty,
                CancelReasonCode = string.Empty,
                IsApi = true
            };
        }
    }
}
