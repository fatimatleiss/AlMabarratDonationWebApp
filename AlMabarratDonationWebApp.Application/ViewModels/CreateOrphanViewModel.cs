using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AlMabarratDonationWebApp.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AlMabarratDonationWebApp.Application.ViewModels
{
    public class CreateOrphanViewModel
    {
        [Required]
        public int OrphanID { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        public int Age { get; set; }  


        [Required]
        public string Gender { get; set; }

        [Required]
        public string LostParents { get; set; }

        [Required]
        public string Status { get; set; }



        [Required]
        public DateTime DateJoined { get; set; }


        // Family Information
        [Required]
        public string FatherName { get; set; }

        [Required]
        public string MotherName { get; set; }

        // Health and Nationality
        [Required]
        public string? Nationality { get; set; }

        [Required]
        public string? HealthCondition { get; set; }

        public IEnumerable<SelectListItem> Nationalities { get; set; } = new List<SelectListItem>();
    }
}
