namespace SmartLibrary.Models;

/// <summary>
/// Result returned by validation routines for user input and borrowing eligibility checks.
/// </summary>
public sealed class ValidationResult
{
    public bool IsValid { get; }
    public string ErrorMessage { get; }
    public string FieldName { get; }

    private ValidationResult(bool isValid, string errorMessage, string fieldName)
    {
        IsValid = isValid;
        ErrorMessage = errorMessage;
        FieldName = fieldName;
    }

    public static ValidationResult Success() => new(true, string.Empty, string.Empty);

    public static ValidationResult Fail(string errorMessage, string fieldName = "") =>
        new(false, errorMessage, fieldName);
}

