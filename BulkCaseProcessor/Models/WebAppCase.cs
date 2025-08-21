using System;
using System.Collections.Generic;

namespace BulkCaseProcessor.Models
{
    public sealed class WebAppCase
    {
        public Product ProductDetails { get; set; } = new();
        public Customer CustomerDetails { get; set; } = new();
        public ProductIssue ProductIssue { get; set; } = new();
        public ServiceDetails ServiceDetails { get; set; } = new();
        public SLA SLA { get; set; } = new();
        public string? CaseType { get; set; }
        public string? CaseStatus { get; set; }
        public string? CaseReferenceNumber { get; set; }
        public int SourceId { get; set; } = 0;
        public string? ServiceWorkOrderType { get; set; }
        public string? RequiredCode { get; set; }
        public string CaseAssignee { get; set; } = string.Empty;
        public string? RowVersion { get; set; }
        public bool IsApi { get; set; } = true;
        public string MachineArea { get; set; } = string.Empty;
        public string MachineStatus { get; set; } = string.Empty;
        public string CancelReasonCode { get; set; } = string.Empty;
        public string CancelReason { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
    }

    public sealed class Product
    {
        public string SerialNumber { get; set; } = string.Empty;
        public string EquipmentNumber { get; set; } = string.Empty;
        public string? EquipmentId { get; set; }
        public string? EquipmentDescription { get; set; }
        public string? ProductFamily { get; set; }
        public string? ProductModel { get; set; }
        public string? ItemNumber { get; set; }
        public string? ItemDescription { get; set; }
        public bool IsParent { get; set; }
        public string? ParentSerialNumber { get; set; }
    }

    public sealed class Customer
    {
        public string? CustomerName { get; set; }
        public string? CustomerNumber { get; set; }
        public string? SiteName { get; set; }
        public string? SiteNumber { get; set; }
        public string? SiteLocation { get; set; }
        public string? CustomerPONumber { get; set; }
        public string? CompanyCode { get; set; }
    }

    public sealed class ProductIssue
    {
        public string ProblemDescription { get; set; } = string.Empty;
        public string? IssueDescription { get; set; }
        public string? SymptomCode { get; set; }
    }

    public sealed class ServiceDetails
    {
        public string? ServiceProviderCode { get; set; }
        public string? CaseOpenedByCode { get; set; }
        public string? ResourceGroup { get; set; }
    }

    public sealed class SLA
    {
        public DateTime? SlaDate { get; set; }
        public DateTime? SlaTime { get; set; }
    }
}
