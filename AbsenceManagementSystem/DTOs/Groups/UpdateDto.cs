namespace AbsenceManagementSystem.DTOs.Groups
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using AbsenceManagementSystem.Common.Attributes;
    using AbsenceManagementSystem.Common.ExceptionMessages;
    using AbsenceManagementSystem.Common.Validations;

    public class UpdateDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = ErrorMessage.RequiredNameOfGroup)]
        [StringLength(GroupValidations.MaximumLenghtName,
            MinimumLength = GroupValidations.MinimumLenghtName)]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessage.RequiredAgeOfGroup)]
        [Range(3, 6, ErrorMessage = "Age must be between 3 and 6.")]
        public int AgeGroup { get; set; }

    }
}

