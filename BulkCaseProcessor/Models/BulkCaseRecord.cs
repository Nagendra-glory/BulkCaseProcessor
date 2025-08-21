using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BulkCaseProcessor.Models
{
    [Table("Transaction.BulkCase", Schema = "dbo")]
    public sealed class BulkCaseRecord
    {
        [Key]
        public int BulkCaseId { get; set; }
        public int BatchId { get; set; }

        [Required, MaxLength(80)]
        public string ProblemDescription { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? IssueDescription { get; set; }

        [MaxLength(2)]
        public string? ProblemStatus { get; set; }

        [MaxLength(4)]
        public string? SymptomCode { get; set; }

        [MaxLength(3)]
        public string? CaseOpenedByCode { get; set; }

        [MaxLength(6)]
        public string? ServiceProviderCode { get; set; }

        [MaxLength(10)]
        public string? ResourceGroup { get; set; }

        public string? ServiceWorkOrderType { get; set; }
        public string? CustomerPONumber { get; set; }
        public DateTime? SlaDate { get; set; }
        public DateTime? SlaTime { get; set; }

        [Required]
        public string SerialNumber { get; set; } = string.Empty;

        [Required]
        public string EquipmentNumber { get; set; } = string.Empty;

        public string? EquipmentDescription { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerNumber { get; set; }
        public string? SiteName { get; set; }
        public string? SiteNumber { get; set; }
        public string? SiteLocation { get; set; }
        public string? ProductFamily { get; set; }
        public string? ProductModel { get; set; }
        public string? EquipmentId { get; set; }
        public string? CompanyCode { get; set; }
        public bool IsParent { get; set; }
        public string? ParentSerialNumber { get; set; }
        public string? ItemNumber { get; set; }
        public string? ItemDescription { get; set; }
        public bool IsProcessed { get; set; } = false;
    }
}
