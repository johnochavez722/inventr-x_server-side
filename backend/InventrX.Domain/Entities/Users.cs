using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace InventrX.Domain.Entities
{
    public class Users
    {
        [Key]
        public Guid Id { get; set; }

        [Required, MaxLength(100)]
        public string Firstname { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Lastname { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHashed { get; set; } = string.Empty;

        // Foreign Key
        public Guid RoleId { get; set; }
        public Roles Roles { get; set; }

        // JSONB column for extra metadata
       /* [Column(TypeName = "jsonb")]
        public JsonDocument Metadata { get; set; }*/  // or Dictionary<string, object>

    }
}
