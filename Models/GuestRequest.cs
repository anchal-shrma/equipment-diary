using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Assignment1.Models
{
    public class GuestRequest
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [RegularExpression(@"^\d{3}-\d{3}-\d{4}$", ErrorMessage = "Invalid phone number format (e.g., 123-456-7890).")]

        public string PhoneNumber { get; set; }

        [Required]
        public string Role { get; set; }

        public enum EquipmentType
        {
            Laptop,
            Phone,
            Tablet,
            Another
        }

        [Required]
        public EquipmentType Type { get; set; }

        // public List<SelectListItem> EquipmentTypes { get; set; } = new List<SelectListItem>
        // {
        //     new SelectListItem(EquipmentType.Laptop.ToString(), ((int)EquipmentType.Laptop).ToString()),
        //     new SelectListItem(EquipmentType.Phone.ToString(), ((int)EquipmentType.Phone).ToString()),
        //     new SelectListItem(EquipmentType.Tablet.ToString(), ((int)EquipmentType.Tablet).ToString()),
        //     new SelectListItem(EquipmentType.Another.ToString(), ((int)EquipmentType.Another).ToString())
        // };

        [Required]
        public string RequestDetails { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Duration must be a positive number.")]
        public int Duration { get; set; }
    }
}