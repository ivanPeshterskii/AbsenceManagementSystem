using AbsenceManagementSystem.Models;

namespace AbsenceManagementSystem.Common;

public static class RecordValidation
{
    public static void ValidateName(string? name, int min, int max)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < min || name.Trim().Length > max)
            throw new InvalidOperationException($"Name must contain between {min} and {max} characters.");
    }

    public static void ValidateAge(int age)
    {
        if (age < 3 || age > 6)
            throw new InvalidOperationException("Age must be between 3 and 6.");
    }

    public static void ValidateAbsence(Absence absence)
    {
        if (absence.Date == default || absence.Date.Date > DateTime.Today)
            throw new InvalidOperationException("Select a valid date that is not in the future.");
        if (absence.Note?.Length > 250)
            throw new InvalidOperationException("Notes cannot exceed 250 characters.");
        absence.Date = absence.Date.Date;
        absence.Note = absence.Note?.Trim();
    }
}
