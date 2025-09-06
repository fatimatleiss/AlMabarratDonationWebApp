
using Xunit;
using Moq;
using System.Threading.Tasks;
using AlMabarratDonationWebApp.Application.Services;
using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Core.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Identity.UI.Services;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;

public class SponsorshipServiceTests
{
    [Fact]
    public async Task CreateAsync_Should_Map_And_Add_Sponsorship()
    {
        // Arrange
        var sponsorshipRepoMock = new Mock<ISponsorshipRepository>();
        var paymentRepoMock = new Mock<ISponsorshipPaymentRepository>();
        var mapperMock = new Mock<IMapper>();
        var orphanServiceMock = new Mock<IOrphanService>();
        var emailSenderMock = new Mock<IEmailSender>();

        var sponsorshipDto = new SponsorshipDto { SponsorshipID = 1, Amount = 100, OrphanID = 2, DonorID = 3 };
        var sponsorshipEntity = new Sponsorship();

        mapperMock.Setup(m => m.Map<Sponsorship>(sponsorshipDto))
                  .Returns(sponsorshipEntity);

        sponsorshipRepoMock.Setup(r => r.AddAsync(sponsorshipEntity))
                           .Returns(Task.CompletedTask);

        var service = new SponsorshipService(
            sponsorshipRepoMock.Object,
            paymentRepoMock.Object,
            mapperMock.Object,
            orphanServiceMock.Object,
            emailSenderMock.Object
        );

        // Act
        await service.CreateAsync(sponsorshipDto);

        // Assert
        mapperMock.Verify(m => m.Map<Sponsorship>(sponsorshipDto), Times.Once);
        sponsorshipRepoMock.Verify(r => r.AddAsync(sponsorshipEntity), Times.Once);
    }
}
