using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace LibMgmt.Models
{
    public record Book
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Title { get; set; } = "";

        [Required]
        [StringLength(20)]
        public string Author { get; set; } = "";


        [Required]
        [StringLength(200)]
        public string Description { get; set; } = "";
    }
}
