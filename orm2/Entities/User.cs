using System.ComponentModel.DataAnnotations;

namespace orm2.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string? Email { get; set; }

        public virtual Profile? Profile { get; set; }
    }
}