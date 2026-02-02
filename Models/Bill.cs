using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BillingMaharashtraAutos.Models
{
    public class Bill
    {
        // Header Information
        [Key]
        public int ReceiptNumber { get; set; }
        public DateTime Date { get; set; }
       

        // Seller Information
        public string SellerName { get; set; }
        public string SellerPhone { get; set; }
        public string SellerAddress { get; set; }

        // Buyer Information
        [Required]
        public string BuyerName { get; set; }
        [Required]
        public string BuyerPhone { get; set; }
        public string BuyerAddress { get; set; }

        // Vehicle Information
        [Required]
        public string VehicleNumber { get; set; }
        public string VehicleType { get; set; }
        public string Model { get; set; }
        public string Make { get; set; }
        [Required]
        public string ChassisNumber { get; set; }
        public string EngineNumber { get; set; }
        public string Color { get; set; }
        [NotMapped]
        public bool AdvancePayment { get; set; }
        [NotMapped]
        public bool FullPayment { get; set; }
        public string PaymentMode { get; set; }
        // Payment Details
        [Column(TypeName = "money")]
        public decimal DecidedAmount { get; set; }
        [Column(TypeName = "money")]
        public decimal AdvanceAmount { get; set; }
        [Column(TypeName = "money")]
        public decimal RemainingAmount { get; set; }
        [Column(TypeName = "money")]
        public decimal TransferCharges { get; set; }
        [Column(TypeName = "money")]
        public decimal Commission { get; set; }
        [Column(TypeName = "money")]
        public decimal TotalAmount { get; set; }         
        [NotMapped]
        public decimal CalculatedRemainingAmount => DecidedAmount - AdvanceAmount;
       
     

    }
}
