using System;
using System.Collections.Generic;
using AlMabarratDonationWebApp.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlMabarratDonationWebApp.Infrastructure.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

    public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

    public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    public virtual DbSet<Campaign> Campaigns { get; set; }

    public virtual DbSet<Contact> Contacts { get; set; }

    public virtual DbSet<DonationType> DonationTypes { get; set; }

    public virtual DbSet<Donor> Donors { get; set; }

    public virtual DbSet<GeneralDonation> GeneralDonations { get; set; }

    public virtual DbSet<Nationality> Nationalities { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<NotificationType> NotificationTypes { get; set; }

    public virtual DbSet<Orphan> Orphans { get; set; }

    public virtual DbSet<Sponsorship> Sponsorships { get; set; }

    public virtual DbSet<SponsorshipPayment> SponsorshipPayments { get; set; }

    public virtual DbSet<SponsorshipRequest> SponsorshipRequests { get; set; }

    public virtual DbSet<SponsorshipSetting> SponsorshipSettings { get; set; }

    public virtual DbSet<Staff> Staff { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AspNetUser>(entity =>
        {
            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "AspNetUserRole",
                    r => r.HasOne<AspNetRole>().WithMany().HasForeignKey("RoleId"),
                    l => l.HasOne<AspNetUser>().WithMany().HasForeignKey("UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("AspNetUserRoles");
                    });
        });

        modelBuilder.Entity<Campaign>(entity =>
        {
            entity.HasKey(e => e.CampaignID).HasName("PK__Campaign__3F5E8D79088D1FB4");

            entity.Property(e => e.Country).HasDefaultValue("Lebanon");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.CurrentAmount).HasDefaultValue(0m);
            entity.Property(e => e.IsActive).HasDefaultValue(false);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Contact>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Contact__3214EC07374027D0");

            entity.Property(e => e.DateSent).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsReplied).HasDefaultValue(false);
        });

        modelBuilder.Entity<DonationType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Donation__3214EC079EC4A0F3");
        });

        modelBuilder.Entity<GeneralDonation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GeneralD__3214EC070BDAA0CE");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.DonationType).WithMany(p => p.GeneralDonations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GeneralDonation_DonationType");

            entity.HasOne(d => d.Donor).WithMany(p => p.GeneralDonations).HasConstraintName("FK_GeneralDonation_Donor");
        });

        modelBuilder.Entity<Nationality>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__National__3214EC072F4E5FFF");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PK__Notifica__20CF2E12594839B6");

            entity.Property(e => e.DateCreated).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.NotificationType).WithMany(p => p.Notifications)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notification_NotificationType");

            entity.HasOne(d => d.RecipientUser).WithMany(p => p.NotificationRecipientUsers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notification_AspNetUsers");

            entity.HasOne(d => d.SenderUser).WithMany(p => p.NotificationSenderUsers).HasConstraintName("FK_Notification_Sender_AspNetUsers");
        });

        modelBuilder.Entity<NotificationType>(entity =>
        {
            entity.HasKey(e => e.NotificationTypeId).HasName("PK__Notifica__299002C15916C3FA");
        });

        modelBuilder.Entity<Orphan>(entity =>
        {
            entity.HasKey(e => e.OrphanID).HasName("PK__Orphan__97894C80E5B393D5");

            entity.Property(e => e.Age).HasComputedColumnSql("(datediff(year,[DateOfBirth],getdate())-case when datepart(month,[DateOfBirth])>datepart(month,getdate()) OR datepart(month,[DateOfBirth])=datepart(month,getdate()) AND datepart(day,[DateOfBirth])>datepart(day,getdate()) then (1) else (0) end)", false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.SponsorshipStatus).HasDefaultValue("Not Sponsored");
        });

        modelBuilder.Entity<Sponsorship>(entity =>
        {
            entity.HasKey(e => e.SponsorshipID).HasName("PK__Sponsors__B69FD0516D64787D");

            entity.Property(e => e.DateAssigned).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status).HasDefaultValue("Active");

            entity.HasOne(d => d.Donor).WithMany(p => p.Sponsorships).HasConstraintName("FK__Sponsorsh__Donor__7E37BEF6");

            entity.HasOne(d => d.Orphan).WithMany(p => p.Sponsorships).HasConstraintName("FK_Sponsorship_Orphan");

            entity.HasOne(d => d.SponsorshipRequest).WithMany(p => p.Sponsorships)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Sponsorship_SponsorshipRequests");
        });

        modelBuilder.Entity<SponsorshipPayment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Sponsors__3214EC07927B9EF8");

            entity.HasOne(d => d.Sponsorship).WithMany(p => p.SponsorshipPayments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Sponsorsh__Spons__05D8E0BE");
        });

        modelBuilder.Entity<SponsorshipRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Sponsors__3214EC078354975D");
        });

        modelBuilder.Entity<SponsorshipSetting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Sponsors__3214EC0787718B32");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.JoinDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.RequiresPasswordChange).HasDefaultValue(true);

            entity.HasOne(d => d.User).WithMany(p => p.Staff)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Staff_AspNetUsers");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
