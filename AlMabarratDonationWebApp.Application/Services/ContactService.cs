using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Services
{
    public class ContactService
    {
        private readonly IContactRepository _repository;

        public ContactService(IContactRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ContactReadDto>> GetAllAsync()
        {
            var contacts = await _repository.GetAllAsync();

            return contacts.Select(c => new ContactReadDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                Subject = c.Subject,
                Message = c.Message,
                DateSent = c.DateSent,
                IsReplied = c.IsReplied
            }).ToList();
        }

        public async Task<ContactReadDto?> GetByIdAsync(int id)
        {
            var c = await _repository.GetByIdAsync(id);
            if (c == null) return null;

            return new ContactReadDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                Subject = c.Subject,
                Message = c.Message,
                DateSent = c.DateSent,
                IsReplied = c.IsReplied
            };
        }

        public async Task CreateAsync(ContactCreateDto dto)
        {
            var contact = new Contact
            {
                Name = dto.Name,
                Email = dto.Email,
                Subject = dto.Subject,
                Message = dto.Message,
                DateSent = DateTime.Now,
                IsReplied = false
            };

            await _repository.AddAsync(contact); 
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return false;

            await _repository.DeleteAsync(id); 
            return true;
        }

        public async Task<bool> MarkAsRepliedAsync(int id)
        {
            var contact = await _repository.GetByIdAsync(id);
            if (contact == null) return false;

            contact.IsReplied = true;
            await _repository.UpdateAsync(contact); 
            return true;
        }
    }

}