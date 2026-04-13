using System.ComponentModel.DataAnnotations;
namespace AtasozuDefteri.Models
{
    public class Atasozu
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Lütfen atasözü metnini giriniz.")]
        [Display(Name = "Atasözü")]
        public string Metin { get; set; }
    }
}
