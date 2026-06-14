namespace E_project.Models
{
    public class GalleryImage
    {
        public string ImagePath { get; set; }
        public string Caption { get; set; }
    }
    public class NGODetailsViewModel
    {
        public int NGOId { get; set; }
        public string NGOName { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string ContactEmail { get; set; }
        public string ContactPhone { get; set; }

        public List<GalleryImage> GalleryImages { get; set; } // images for the NGO
    }

}
