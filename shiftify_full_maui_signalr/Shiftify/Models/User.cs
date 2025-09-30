using System.ComponentModel.DataAnnotations;

namespace Shiftify.Models
{
    public enum Role { Employee, Manager, Admin }

    public class User
    {
        [Key] public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public Role Role { get; set; } = Role.Employee;
    }
}
