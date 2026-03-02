using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace orm2.Entities
{
    [Index(nameof(UserId), IsUnique = true)]
    public class Profile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string? Bio { get; set; }

        [ForeignKey("UserId")]
        public int UserId { get; set; }

        public virtual User? User { get; set; }
    }
}