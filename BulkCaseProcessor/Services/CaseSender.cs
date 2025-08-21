using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using BulkCaseProcessor.Models;
using Microsoft.Extensions.Options;
using BulkCaseProcessor.Options;

namespace BulkCaseProcessor.Services
{
    public sealed class CaseSender : ICaseSender
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly CaseApiOptions _opts;

        public CaseSender(IHttpClientFactory httpFactory, IOptions<CaseApiOptions> opts)
        {
            _httpFactory = httpFactory;
            _opts = opts.Value;
        }

        public async Task<bool> SendCaseAsync(WebAppCase payload)
        {
            var client = _httpFactory.CreateClient("CaseApi");
            var path = string.IsNullOrWhiteSpace(_opts.RelativePath) ? "/api/v1/case" : _opts.RelativePath;
            var resp = await client.PostAsJsonAsync(path, payload);
            return resp.IsSuccessStatusCode;
        }
    }
}
