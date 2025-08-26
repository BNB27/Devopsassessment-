using System.ComponentModel.DataAnnotations;
namespace Conversioncalculator.Models
{
    public class Convertae
    {
        [Key]
        public int conid { get; set; }
        [Required]
        public string convcname {  get; set; }
        [Required]
        public int camount {  get; set; }
        [Required]
        public string ccurrency { get; set; }
    }
}
