using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Core.Services;
using Microsoft.AspNetCore.Identity;
using AlMabarratDonationWebApp.Application.ViewModels;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace AlMabarratDonationWebApp.Service.Services
{
    public class StaffService : IStaffService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _userManager;

        public StaffService(IUnitOfWork unitOfWork, UserManager<AppUser> userManager)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        }

        public async Task<IEnumerable<Staff>> GetAllStaffAsync()
        {
            return await _unitOfWork.Staff.GetAllAsync();
        }

        public async Task<Staff?> GetStaffByIdAsync(int id)
        {
            return await _unitOfWork.Staff.GetStaffWithUserAsync(id);
        }

        public async Task<bool> CreateStaffAsync(CreateStaffDto dto)
        {
            var user = new AppUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                FullName = dto.FullName,
                Address = dto.Address,
                City = dto.City,
                PostalCode = dto.PostalCode,
                Country = dto.Country,
                UserType = "Staff",
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, dto.TemporaryPassword);
            if (!result.Succeeded)
            {
                return false;
            }

            await _userManager.AddToRoleAsync(user, "Staff");

            var staff = new Staff
            {
                UserID = user.Id,
                JoinDate = DateOnly.FromDateTime(dto.JoinDate),
                IsActive = dto.IsActive,
                RequiresPasswordChange = true
            };

            await _unitOfWork.Staff.AddAsync(staff);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> UpdateStaffAsync(int id, UpdateStaffDto dto)
        {
            var staff = await _unitOfWork.Staff.GetByIdAsync(id);
            if (staff == null) return false;

            staff.IsActive = dto.IsActive;
            staff.RequiresPasswordChange = dto.RequiresPasswordChange;

            var user = await _userManager.FindByIdAsync(dto.UserId);
            if (user == null) return false;

            user.FullName = dto.FullName;
            user.Email = dto.Email;
            user.UserName = dto.Email;
            user.PhoneNumber = dto.PhoneNumber;
            user.Address = dto.Address;
            user.City = dto.City;
            user.PostalCode = dto.PostalCode;
            user.Country = dto.Country;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(dto.NewPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passwordResult = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);
                if (!passwordResult.Succeeded)
                {
                    return false;
                }

                staff.RequiresPasswordChange = true;
            }

            await _unitOfWork.Staff.UpdateAsync(staff);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> DeleteStaffAsync(int id)
        {
            var staff = await _unitOfWork.Staff.GetByIdAsync(id);
            if (staff == null) return false;

            var deleted = await _unitOfWork.Staff.DeleteAsync(staff);
            if (!deleted)
                return false;

            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IEnumerable<StaffViewModel>> GetAllStaffWithUsersAsync()
        {
            var staffList = await _unitOfWork.Staff.GetAllWithUsersAsync();

            return staffList.Select(s => new StaffViewModel
            {
                StaffID = s.StaffID,
                JoinDate = s.JoinDate,
                IsActive = s.IsActive,
                RequiresPasswordChange = s.RequiresPasswordChange,
                FullName = s.User.FullName,
                Email = s.User.Email,
                PhoneNumber = s.User.PhoneNumber,
                Address = s.User.Address,
                City = s.User.City,
                PostalCode = s.User.PostalCode,
                Country = s.User.Country
            });
        }
        public async Task<List<Staff>> GetActiveStaffAsync()
        {
            return await _unitOfWork.Staff.GetActiveStaffAsync();
        }
        public async Task<List<Staff>> GetInactiveStaffAsync()
        {
            return await _unitOfWork.Staff.GetInactiveStaffAsync();
        }
        public async Task<bool> IsStaffActiveAsync(string userId)
        {
            return await _unitOfWork.Staff.IsStaffActiveByUserIdAsync(userId);
        }


    }
}
