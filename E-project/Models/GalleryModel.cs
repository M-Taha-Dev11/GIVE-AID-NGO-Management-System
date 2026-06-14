using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_project.Models
{
    public class GalleryModel
    {
        [Key]
        public int ImageId { get; set; }

        public int NGOId { get; set; }  // already exists in DB

        public string ImagePath { get; set; }
        public string Caption { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.Now;

    }
}
