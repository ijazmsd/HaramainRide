using HaramainRide.Domain.Bookings;
using HaramainRide.Domain.Catalog;
using HaramainRide.Domain.Fleet;
using HaramainRide.Domain.Operations;
using HaramainRide.Domain.Partners;
using HaramainRide.Domain.Seo;
using HaramainRide.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HaramainRide.Infrastructure.Persistence;

public sealed class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingStatusHistory> BookingStatusHistory => Set<BookingStatusHistory>();
    public DbSet<FleetVehicle> FleetVehicles => Set<FleetVehicle>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<TransferRoute> Routes => Set<TransferRoute>();
    public DbSet<PricingRule> PricingRules => Set<PricingRule>();
    public DbSet<TransportPartner> Partners => Set<TransportPartner>();
    public DbSet<PartnerDocument> PartnerDocuments => Set<PartnerDocument>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<PaymentRecord> Payments => Set<PaymentRecord>();
    public DbSet<RefundRecord> Refunds => Set<RefundRecord>();
    public DbSet<CommissionRecord> Commissions => Set<CommissionRecord>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<WhatsAppSetting> WhatsAppSettings => Set<WhatsAppSetting>();
    public DbSet<WebsiteSetting> WebsiteSettings => Set<WebsiteSetting>();
    public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<SeoEntryRecord> SeoEntries => Set<SeoEntryRecord>();
    public DbSet<GuideArticle> GuideArticles => Set<GuideArticle>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<FleetVehicle>(e =>
        {
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Name).HasMaxLength(80);
            e.Property(x => x.Slug).HasMaxLength(80);
            e.Property(x => x.StartingPrice).HasPrecision(12, 2);
        });

        builder.Entity<City>(e =>
        {
            e.HasIndex(x => x.Name).IsUnique();
            e.Property(x => x.Name).HasMaxLength(80);
        });

        builder.Entity<TransferRoute>(e =>
        {
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Name).HasMaxLength(160);
            e.Property(x => x.Slug).HasMaxLength(160);
        });

        builder.Entity<PricingRule>(e =>
        {
            e.HasIndex(x => new { x.RouteId, x.VehicleCategory }).IsUnique();
            e.Property(x => x.PartnerCost).HasPrecision(12, 2);
            e.Property(x => x.SellingPrice).HasPrecision(12, 2);
            e.Property(x => x.WaitingFee).HasPrecision(12, 2);
            e.Property(x => x.AirportFee).HasPrecision(12, 2);
            e.Property(x => x.ReturnDiscountPercent).HasPrecision(5, 2);
            e.Property(x => x.ExtraStopFee).HasPrecision(12, 2);
            e.HasOne(x => x.Route).WithMany().HasForeignKey(x => x.RouteId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Booking>(e =>
        {
            e.HasIndex(x => x.Reference).IsUnique();
            e.HasIndex(x => x.UserId);
            e.HasIndex(x => x.Status);
            e.Property(x => x.Reference).HasMaxLength(16);
            e.Property(x => x.QuotedPrice).HasPrecision(12, 2);
            e.Property(x => x.Email).HasMaxLength(200);
            e.HasOne(x => x.FleetVehicle).WithMany().HasForeignKey(x => x.FleetVehicleId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Partner).WithMany().HasForeignKey(x => x.PartnerId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Driver).WithMany().HasForeignKey(x => x.DriverId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<BookingStatusHistory>(e =>
        {
            e.HasIndex(x => x.BookingId);
            e.HasOne(x => x.Booking).WithMany(x => x.StatusHistory).HasForeignKey(x => x.BookingId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<TransportPartner>(e => e.Property(x => x.CompanyName).HasMaxLength(160));
        builder.Entity<PartnerDocument>(e =>
        {
            e.HasOne(x => x.Partner).WithMany(x => x.Documents).HasForeignKey(x => x.PartnerId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<Driver>(e =>
        {
            e.HasOne(x => x.Partner).WithMany(x => x.Drivers).HasForeignKey(x => x.PartnerId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<PaymentRecord>(e =>
        {
            e.Property(x => x.Amount).HasPrecision(12, 2);
            e.HasIndex(x => x.BookingId);
        });
        builder.Entity<RefundRecord>(e =>
        {
            e.Property(x => x.Amount).HasPrecision(12, 2);
            e.HasOne(x => x.Payment).WithMany().HasForeignKey(x => x.PaymentId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<CommissionRecord>(e =>
        {
            e.Property(x => x.PartnerCost).HasPrecision(12, 2);
            e.Property(x => x.SellingPrice).HasPrecision(12, 2);
            e.Property(x => x.CommissionAmount).HasPrecision(12, 2);
        });
        builder.Entity<AuditLog>(e => e.HasIndex(x => x.CreatedAt));
        builder.Entity<WhatsAppSetting>(e => e.Property(x => x.BusinessNumber).HasMaxLength(20));
        builder.Entity<CustomerProfile>(e => e.HasIndex(x => x.UserId).IsUnique());
        builder.Entity<RefreshToken>(e =>
        {
            e.HasIndex(x => x.TokenHash);
            e.Property(x => x.TokenHash).HasMaxLength(128);
        });
        builder.Entity<SeoEntryRecord>(e =>
        {
            e.HasIndex(x => new { x.PageUrl, x.LanguageCode }).IsUnique();
            e.Property(x => x.PageUrl).HasMaxLength(300);
            e.Property(x => x.LanguageCode).HasMaxLength(8);
            e.Property(x => x.PageTitle).HasMaxLength(180);
            e.Property(x => x.MetaDescription).HasMaxLength(320);
        });
        builder.Entity<GuideArticle>(e =>
        {
            e.HasIndex(x => new { x.LanguageCode, x.Slug }).IsUnique();
            e.Property(x => x.Slug).HasMaxLength(160);
            e.Property(x => x.LanguageCode).HasMaxLength(8);
        });
    }
}
