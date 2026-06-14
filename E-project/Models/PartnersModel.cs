using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;

namespace E_project.Models
{
    public class PartnersModel
    {
        [Key]
        public int PartnerId { get; set; }
        public string PartnerName { get; set; }
        public string Website { get; set; }

    }
}
