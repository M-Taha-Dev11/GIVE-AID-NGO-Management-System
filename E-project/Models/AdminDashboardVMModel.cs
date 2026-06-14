using System.ComponentModel.DataAnnotations;

namespace E_project.Models
{
    public class AdminDashboardVMModel
    {
        public int TotalCategories { get; set; }
        public int TotalNGOs { get; set; }
        public decimal TotalDonations { get; set; }
    }
}
