using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.AdminModule
{
    public class DoctorUpdateDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Full name must be between 3 and 100 characters")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Bio is required")]
        [StringLength(500, ErrorMessage = "Bio cannot exceed 500 characters")]
        public string Bio { get; set; }



        public IFormFile? ImageFile { get; set; }

        [Range(0, 60, ErrorMessage = "Years of experience must be between 0 and 60")]
        public int YearsOfExperience { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [RegularExpression("Available|Busy|OnLeave|Inactive",
            ErrorMessage = "Status must be one of: Available, Busy, OnLeave, Inactive")]
        public string Status { get; set; }

        [Range(1, 10000, ErrorMessage = "Price must be between 1 and 10000")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Location is required")]
        [StringLength(100, ErrorMessage = "Location cannot exceed 100 characters")]
        public string Location { get; set; }

        [Required(ErrorMessage = "DepartmentId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "DepartmentId must be a valid id")]
        public int DepartmentId { get; set; }
    }
}
