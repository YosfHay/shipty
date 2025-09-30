using System.ComponentModel.DataAnnotations;

namespace Shiftify.Models
{
    public class SwapRequest
    {
        [Key] public int Id { get; set; }
        public int ShiftId { get; set; }
        public Shift? Shift { get; set; }
        public int RequesterUserId { get; set; }
        public User? RequesterUser { get; set; }
        public int? RequestedWithUserId { get; set; }
        public User? RequestedWithUser { get; set; }
        public string Status { get; set; } = "open";
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
