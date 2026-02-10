using Microsoft.AspNetCore.Http.Features;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos
{
    public class DoctorResultDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Full name is required")]

        public string FullName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public int YearsOfExperience { get; set; }
        public string Status { get; set; }= string.Empty;
        public decimal Price { get; set; }
        public string Location { get; set; } = string.Empty;
        public string  DepartmentName { get; set; }=string.Empty;
       public string Email {  get; set; } = string.Empty;


    }
}
