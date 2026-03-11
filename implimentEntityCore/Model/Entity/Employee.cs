using System.ComponentModel.DataAnnotations;

namespace implimentEntityCore.Model.Entity
{
    public class Employee
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        [Required]
        public string EmailId { get; set; } = string.Empty;
    }
}
public class EmployeeRequest
{
    public string Name { get; set; }
    public string? PhoneNumber { get; set; }
    public string EmailId { get; set; }
}
