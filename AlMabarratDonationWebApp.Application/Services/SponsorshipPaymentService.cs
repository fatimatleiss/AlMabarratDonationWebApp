using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Services
{
    public class SponsorshipPaymentService : ISponsorshipPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SponsorshipPaymentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<List<SponsorshipPaymentDto>> GetUpcomingPaymentsAsync(int donorId, DateTime startDate, DateTime endDate)
        {
            var payments = await _unitOfWork.SponsorshipPayments.GetUpcomingByDonorIdAsync(donorId, startDate, endDate);
            return payments.Select(p => new SponsorshipPaymentDto
            {
                Id = p.Id,
                SponsorshipId = p.SponsorshipId,
                DueDate = p.DueDate,
                Amount = p.Amount,
                Status = p.Status,
                MonthGroup = p.DueDate.ToString("MMMM yyyy")
            }).ToList();
        }

        public async Task<bool> PayAsync(int paymentId)
        {
            var payment = await _unitOfWork.SponsorshipPayments.GetByIdAsync(paymentId);
            if (payment == null || payment.Status == "Paid") return false;

            payment.PaidDate = DateTime.Now;
            payment.Status = "Paid";
            await _unitOfWork.SponsorshipPayments.UpdateAsync(payment);
            await _unitOfWork.CompleteAsync();

            var sponsorship = await _unitOfWork.Sponsorships.GetByIdAsync(payment.SponsorshipId);
            var nextDue = sponsorship.SponsorshipType == "Monthly"
                ? payment.DueDate.AddMonths(1)
                : payment.DueDate.AddYears(1);

            var nextPayment = new SponsorshipPayment
            {
                SponsorshipId = sponsorship.SponsorshipID,
                DueDate = nextDue,
                Amount = payment.Amount,
                Status = "Pending"
            };

            await _unitOfWork.SponsorshipPayments.AddAsync(nextPayment);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> PostponeAsync(int paymentId)
        {
            var payment = await _unitOfWork.SponsorshipPayments.GetByIdAsync(paymentId);
            if (payment == null || payment.Status != "Pending") return false;

            var sponsorship = await _unitOfWork.Sponsorships.GetByIdAsync(payment.SponsorshipId);
            payment.DueDate = sponsorship.SponsorshipType == "Monthly"
                ? payment.DueDate.AddMonths(1)
                : payment.DueDate.AddYears(1);
            payment.Status = "Postponed";

            await _unitOfWork.SponsorshipPayments.UpdateAsync(payment);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<List<SponsorshipPaymentDto>> GetRecentPaymentsAsync(int donorId)
        {
            var payments = await _unitOfWork.SponsorshipPayments.GetRecentByDonorIdAsync(donorId);
            return payments.Select(p => new SponsorshipPaymentDto
            {
                Id = p.Id,
                SponsorshipId = p.SponsorshipId,
                DueDate = p.DueDate,
                PaidDate = p.PaidDate,
                Amount = p.Amount,
                Status = p.Status
            }).ToList();
        }
    }
}
