using System.ComponentModel.DataAnnotations;

namespace Vedas_College.Models
{
    public class StudentModel
    {
     [Key] public int Roll { get; set; }
        [Required]  public string Name { get; set; } = "";
        [Required] public string Address { get; set; } = "";
        [Required] public string Semester { get; set; } = "";
        [Required] public string Faculty { get; set; } = "";
        [Required] public string College { get; set; } = "";
    }
}
