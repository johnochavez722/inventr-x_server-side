using System.ComponentModel.DataAnnotations;

namespace InventrX.Domain.Entities
{
    public class Roles
    {
        [Key]
        public Guid Id { get; set; }

        [Required, MaxLength(50)]
        public string RoleName { get; set; } = string.Empty;

        public ICollection<Users> Users { get; set; }
    }
}
