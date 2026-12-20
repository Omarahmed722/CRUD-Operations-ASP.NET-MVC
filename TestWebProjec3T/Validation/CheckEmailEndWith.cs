using System.ComponentModel.DataAnnotations;
using TestWebProjec3T.DAL.Context;
using TestWebProjec3T.DAL.Entites;
using TestWebProjec3T.ModelVM.EmployeeVM;

namespace TestWebProjec3T.Validation
{
    public class CheckEmailEndWith : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not string email || string.IsNullOrWhiteSpace(email))
                return new ValidationResult("Email is required");

            if (!email.EndsWith(".com", StringComparison.OrdinalIgnoreCase))
                return new ValidationResult("Email must end with .com");

            // Resolve the context from the request scope instead of creating a new one,
            // so it is disposed with the request and can be swapped for a test double.
            var db = (EmployeeDbContext?)validationContext.GetService(typeof(EmployeeDbContext));
            if (db is null)
                return ValidationResult.Success;

            int currentId = validationContext.ObjectInstance switch
            {
                Employee employee => employee.Id,
                GetEmployeeVM vm => vm.Id,
                _ => 0
            };

            bool taken = db.employees.Any(e => e.Email == email && e.Id != currentId);
            return taken ? new ValidationResult("Email already exists") : ValidationResult.Success;
        }
    }
}
