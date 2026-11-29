using System.ComponentModel.DataAnnotations;

namespace ClinicSpace.Web.Validation;

// For the Terms and Conditions checkbox
public sealed class MustBeTrueAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is true;
}