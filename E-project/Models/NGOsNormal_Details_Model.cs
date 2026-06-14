namespace E_project.Models
{
    public class NGOsNormal_Details_Model
    {
        public int NGOId { get; set; }
        public string NGOName { get; set; }
        public string CategoryName { get; set; } // From Categories table
        public string Description { get; set; }
        public string Address { get; set; }
        public string ContactEmail { get; set; }
        public string ContactPhone { get; set; }
    }
}
