using FluentValidation;
using PrivateEntityApp.DTO;
using System.Text.RegularExpressions;

namespace PrivateEntityApp.Validators;

public class UpdatePrivateEntityValidator : AbstractValidator<CreatePrivateEntityDto>
{
     public UpdatePrivateEntityValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("FirstName is required")
                .Length(2, 50).WithMessage("FirstName must be between 2 and 50 characters")
                .Must(BeValidName).WithMessage("FirstName must contain only Georgian or Latin letters, not both");
            
            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("LastName is required")
                .Length(2, 50).WithMessage("LastName must be between 2 and 50 characters")
                .Must(BeValidName).WithMessage("LastName must contain only Georgian or Latin letters, not both");
            
            RuleFor(x => x.PersonalNumber)
                .NotEmpty().WithMessage("PersonalNumber is required")
                .Matches(@"^\d{11}$").WithMessage("PersonalNumber must be exactly 11 digits");
            
            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("DateOfBirth is required")
                .Must(BeAtLeast18YearsOld).WithMessage("Private entity must be at least 18 years old");
            
            RuleFor(x => x.CityId)
                .GreaterThan(0).WithMessage("Valid CityId is required");
            
            RuleForEach(x => x.PhoneNumbers)
                .ChildRules(phone =>
                {
                    phone.RuleFor(p => p.Number)
                        .NotEmpty().WithMessage("Phone number is required")
                        .Length(4, 50).WithMessage("Phone number must be between 4 and 50 characters");
                });
            
        }
        
        private bool BeValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;
            
            var georgianPattern = @"^[\u10A0-\u10FF]+$";
            var latinPattern = @"^[a-zA-Z]+$";
            
            bool isGeorgian = Regex.IsMatch(name, georgianPattern);
            bool isLatin = Regex.IsMatch(name, latinPattern);
            
            return isGeorgian || isLatin;
        }
        
        private bool BeAtLeast18YearsOld(DateTime dateOfBirth)
        {
            var today = DateTime.Today;
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age)) age--;
            return age >= 18;
        }
        
}