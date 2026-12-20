using System.ComponentModel.DataAnnotations;
using TestWebProjec3T.DAL.Context;

namespace TestWebProjec3T.Validation
{
    public class CheckUniqueName : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not string name || string.IsNullOrWhiteSpace(name))
                return ValidationResult.Success;

            var db = (EmployeeDbContext?)validationContext.GetService(typeof(EmployeeDbContext));
            if (db is null)
                return ValidationResult.Success;

            bool taken = db.employees.Any(e => e.Name != null && e.Name.ToLower() == name.ToLower());
            return taken ? new ValidationResult("Name must be unique") : ValidationResult.Success;
        }
    }
}
