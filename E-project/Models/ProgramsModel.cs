using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_project.Models
{
    public class ProgramsModel
    {
        [Key]
        public int ProgramId { get; set; }
        public string ProgramName { get; set; }
        public int NGOId { get; set; }
        public string Description { get; set; }
        public DateTime ProgramDate { get; set; }
        public string Location { get; set; }


    }
}
