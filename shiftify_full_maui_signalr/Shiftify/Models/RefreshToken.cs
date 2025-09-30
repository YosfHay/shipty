using System.ComponentModel.DataAnnotations;

namespace Shiftify.Models
{
    public class RefreshToken
    {
        [Key] public int Id { get; set; }
        public string Token { get; set; } = default!;
        public DateTime Expires { get; set; }
        public int UserId { get; set; }
    }
}
