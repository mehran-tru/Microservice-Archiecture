using System.ComponentModel.DataAnnotations;

namespace PlaformSerice.Models
{
    public class Platform
    {
        [Key]
        public int ID {get;set;}

        [Required]
        public string Name {get;set;} = string.Empty;

        [Required]
        public string Publisher {get;set;} = string.Empty;

        [Required]

        public string Cost {get;set;} = string.Empty;

    }
}