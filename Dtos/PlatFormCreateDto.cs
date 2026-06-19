using System.ComponentModel.DataAnnotations;

namespace PlaformSerice.Dtos
{
    public class PlatFormCreateDto
    {
    
    [Required]
    public string Name {get;set;} = string.Empty;

    [Required]
    public string Publisher {get;set;} = string.Empty;

    [Required]
    public string Cost {get;set;} = string.Empty;
    
    }
}