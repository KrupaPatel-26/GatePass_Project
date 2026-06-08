using System;
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace GatePass.Models
{
    public class NewEmployee
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters.")]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone Number is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits.")]
       
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Joining Date is required.")]
        [DataType(DataType.Date)]
        public DateTime JoiningDate { get; set; }

        [Required(ErrorMessage = "Aadharcard number is required.")]
        [StringLength(12, MinimumLength = 12, ErrorMessage = "Aadharcard number must be exactly 12 digits.")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "Aadharcard number must contain only digits.")]
        public string aadharcard { get; set; } = string.Empty;

        // Default status for new employee badge requests
        public string Status { get; set; } = "requested";

        [Required(ErrorMessage = "SBU/Unit is required.")]
        [StringLength(100, ErrorMessage = "SBU/Unit cannot exceed 100 characters.")]
        public string SbuUnit { get; set; } = string.Empty;


        // Properties for storing the uploaded image in MongoDB
        public byte[]? ImageData { get; set; }
        public string? ImageContentType { get; set; }


    }
}
