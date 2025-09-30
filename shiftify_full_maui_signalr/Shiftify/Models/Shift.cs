using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shiftify.Models
{
    public class Shift
    {
        [Key] public int Id { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Position { get; set; } = default!;
        public int? AssignedUserId { get; set; }
        public User? AssignedUser { get; set; }
        public string Status { get; set; } = "open";
    }
}
