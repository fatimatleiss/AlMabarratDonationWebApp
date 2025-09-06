using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.DTO
{
        public class DonorDto
        {
            public int Id { get; set; }
            public string AppUserId { get; set; } = null!;
            public string? Email { get; set; }
            public string? AppUserName { get; set; }
            public string? Address { get; set; }
            public string? City { get; set; }
            public string? PostalCode { get; set; }
            public string? Country { get; set; }
            public bool IsActive { get; set; }
            public DateTime CreationDate { get; set; }
        }
    }