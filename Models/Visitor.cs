using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GatePass.Models
{
    public class Visitor 
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [Required(ErrorMessage = "Full Name is required.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Arrival Time is required.")]
        [DataType(DataType.DateTime)]
        public DateTime ArrivalTime { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone Number is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits.")]
        public string PhoneNumber { get; set; } = string.Empty;

        public string Barcode { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty; // "active" or "inactive"

        [Required(ErrorMessage = "Employee to meet is required.")]
        public string EmployeeToMeet { get; set; } = string.Empty; // Employee visitor is meeting

        [Required(ErrorMessage = "SBU/Unit is required.")]
        public string SbuUnit { get; set; } = string.Empty; // SBU/Unit the visitor is associated with

        [Required(ErrorMessage = "Purpose is required.")]
        public string Purpose { get; set; } = string.Empty; // Purpose of the visit


        public class StatusUpdateRequest
        {
            public string Status { get; set; }
        }

    }
}
