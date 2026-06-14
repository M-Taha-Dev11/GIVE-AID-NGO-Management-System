using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_project.Models
{
    public class NGOModel
    {
        [Key]
        public int NGOId { get; set; }
        public string NGOName { get; set; }
        public int CategoryId { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string ContactEmail { get; set; }
        public string ContactPhone { get; set; }
        public CategoryModel Category { get; set; }
    }
}
