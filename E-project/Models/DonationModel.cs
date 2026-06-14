using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace E_project.Models
{
    public class DonationModel
    {
        [Key]
        public int DonationId { get; set; }
        public string UserId { get; set; }
        public int NGOId { get; set; }
        public decimal Amount { get; set; }
        public DateTime  DonationDate { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentMethod { get; set; }
        public string CardNumber { get; set; }
        public string ExpiryDate { get; set; }
        public string CVV { get; set; }
    }
}
