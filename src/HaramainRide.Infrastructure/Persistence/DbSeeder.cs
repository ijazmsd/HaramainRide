using HaramainRide.Domain.Catalog;
using HaramainRide.Domain.Fleet;
using HaramainRide.Domain.Operations;
using HaramainRide.Domain.Seo;
using HaramainRide.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HaramainRide.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, UserManager<ApplicationUser> users, RoleManager<IdentityRole> roles, IConfiguration config)
    {
        foreach (var role in new[] { "Admin", "Customer", "Partner" })
        {
            if (!await roles.RoleExistsAsync(role))
            {
                await roles.CreateAsync(new IdentityRole(role));
            }
        }

        if (!await db.WhatsAppSettings.AnyAsync())
        {
            var number = new string((config["WhatsApp:Number"] ?? "").Where(char.IsDigit).ToArray());
            db.WhatsAppSettings.Add(new WhatsAppSetting
            {
                Id = 1,
                BusinessNumber = number,
                WelcomeMessage = "Hello Haramain Ride! I want to book a taxi in Saudi Arabia. Please share availability and pricing.",
                BookingIntro = "Hello Haramain Ride!",
                SupportMessage = "Hello Haramain Ride! I need help with my booking."
            });
        }

        if (!await db.WebsiteSettings.AnyAsync())
        {
            db.WebsiteSettings.Add(new WebsiteSetting { Id = 1, ContactEmail = config["Website:ContactEmail"] ?? "" });
        }

        if (!await db.Cities.AnyAsync())
        {
            var names = new[] { "Makkah", "Jeddah", "Madinah", "Riyadh", "Dammam", "Al Khobar", "Taif", "Yanbu" };
            db.Cities.AddRange(names.Select((name, index) => new City { Name = name, DisplayOrder = index + 1 }));
        }

        if (!await db.Routes.AnyAsync())
        {
            db.Routes.AddRange(
                Route("jeddah-airport-makkah", "Jeddah Airport to Makkah", "Jeddah", "Makkah"),
                Route("makkah-jeddah-airport", "Makkah to Jeddah Airport", "Makkah", "Jeddah"),
                Route("jeddah-madinah", "Jeddah to Madinah", "Jeddah", "Madinah"),
                Route("madinah-makkah", "Madinah to Makkah", "Madinah", "Makkah"),
                Route("makkah-madinah", "Makkah to Madinah", "Makkah", "Madinah"),
                Route("madinah-airport-hotel", "Madinah Airport to Hotel", "Madinah", "Madinah"),
                Route("riyadh-airport-hotel", "Riyadh Airport to Hotel", "Riyadh", "Riyadh"),
                Route("dammam-airport-city", "Dammam Airport to City", "Dammam", "Dammam"),
                Route("riyadh-dammam", "Riyadh to Dammam", "Riyadh", "Dammam"));
        }

        if (!await db.FleetVehicles.AnyAsync())
        {
            db.FleetVehicles.AddRange(
                Vehicle("hyundai-staria", "Hyundai Staria", "Hyundai", "Staria", "Luxury Van", 7, 9, 1,
                    "Luxury van for families, airport transfers, and Umrah transportation. A vehicle is assigned only after a verified partner confirms the request.",
                    "Families, airport transfers, Umrah transportation",
                    "/vehicles/hyundai-staria/exterior.jpg",
                    "[\"/vehicles/hyundai-staria/interior.jpg\"]",
                    """[{"label":"Exterior","author":"Haramain Ride","license":"Supplied by the business","source":""},{"label":"Interior","author":"Ethan Llamas","license":"CC BY-SA 4.0","source":"https://commons.wikimedia.org/wiki/File:Hyundai_Staria_US4_2.2_CRDi_Premium+_HTRAC_9S_Brown_2-tone_embroidered_leather.jpg"}]"""),
                Vehicle("hyundai-h1", "Hyundai H-1", "Hyundai", "H-1", "Family Van", 7, 12, 2,
                    "Family van for family transportation and airport transfers. The photograph is a Hyundai Grand Starex, also sold as the H-1. No interior photograph is on file.",
                    "Family transportation, airport transfers",
                    "/vehicles/hyundai-h1/exterior.jpg",
                    "[]",
                    """[{"label":"Exterior","author":"Ethan Llamas","license":"CC BY 4.0","source":"https://commons.wikimedia.org/wiki/File:Hyundai_Grand_Starex_Urban_2020.jpg"}]"""),
                Vehicle("toyota-hiace", "Toyota HiAce", "Toyota", "HiAce", "Group Transport Van", 8, 15, 3,
                    "Group van for groups, Umrah transportation, intercity transfers, and airport pickup. Photographs show a Toyota HiAce H300. Seat count depends on the configuration.",
                    "Groups, Umrah transportation, intercity transfers, airport pickup",
                    "/vehicles/toyota-hiace/exterior.jpg",
                    "[\"/vehicles/toyota-hiace/interior.jpg\"]",
                    """[{"label":"Exterior","author":"Firzafp","license":"CC0","source":"https://commons.wikimedia.org/wiki/File:Toyota_HiAce_(H300)_(parked)_in_Wyndham_OPI_Hotel_Palembang_-_Rambutan,_Banyuasin,_SS.jpg"},{"label":"Interior","author":"Ethan Llamas","license":"CC BY-SA 4.0","source":"https://commons.wikimedia.org/wiki/File:Toyota_Hiace_2.8_Commuter_Deluxe_2023_(interior).jpg"}]"""),
                Vehicle("toyota-camry", "Toyota Camry", "Toyota", "Camry", "Sedan", 3, 4, 4,
                    "Sedan for business travel, couples, small families, and airport transfers. Configured for 3 to 4 passengers, not counting the driver.",
                    "Business travel, couples, small families, airport transfers",
                    "/vehicles/toyota-camry/exterior.jpg",
                    "[\"/vehicles/toyota-camry/interior.jpg\"]",
                    """[{"label":"Exterior","author":"Hdbdp4","license":"CC BY 4.0","source":"https://commons.wikimedia.org/wiki/File:2025_Toyota_Camry_(XV80)_2.5_HEV.jpg"},{"label":"Interior","author":"Leongyy02","license":"CC BY-SA 4.0","source":"https://commons.wikimedia.org/wiki/File:Toyota_Camry_Elegance_(XV80)_Interior,_Singapore.jpg"}]"""));
        }

        if (!await db.GuideArticles.AnyAsync())
        {
            db.GuideArticles.AddRange(
                Draft("en", "jeddah-airport-to-makkah-guide", "How to arrange a ride from Jeddah Airport to Makkah", "What to send before you fly, without a published driving time or fare.", "Send the terminal if you know it, the Makkah hotel or district, the passenger count, and the luggage count. The request stays pending until a verified partner confirms a vehicle. This guide does not state a journey time or a price."),
                Draft("id", "panduan-transportasi-umrah", "Panduan mengatur transportasi Umrah sebelum berangkat", "Langkah permintaan untuk jamaah Indonesia, tanpa tarif atau waktu tempuh.", "Siapkan nomor penerbangan, hotel di Makkah atau Madinah, jumlah penumpang, dan bagasi. Formulir membuat permintaan Pending. Mobil belum dipesan. Tarif dibalas setelah mitra terverifikasi menerima. Artikel ini menunggu tinjauan sebelum diterbitkan."),
                Draft("ur", "umrah-transport-guide", "سعودی عرب میں عمرہ ٹرانسپورٹ کیسے مانگیں", "پرواز سے پہلے درخواست کا طریقہ، بغیر کرایے یا وقت کے۔", "فلائٹ، ہوٹل، مسافر اور سامان بھیجیں۔ درخواست Pending رہتی ہے۔ یہ مسودہ اس وقت تک شائع نہیں جب تک کوئی شخص اسے منظور نہ کرے۔"),
                Draft("en", "staria-or-hiace", "Choosing between a Hyundai Staria and a Toyota HiAce", "How to pick a request preference for a family or a group.", "Choose the Staria when the party fits its listed passenger range and you want a family van. Choose the HiAce when the group is larger, and wait for the partner to confirm the actual seat layout. Neither listing means a vehicle is free."));
        }

        await db.SaveChangesAsync();

        var adminEmail = (config["Admin:Email"] ?? "").Trim().ToLowerInvariant();
        var adminPassword = config["Admin:Password"] ?? "";
        if (adminEmail.Length > 0 && adminPassword.Length > 0 && await users.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true, FullName = "Haramain Ride operator" };
            var created = await users.CreateAsync(admin, adminPassword);
            if (created.Succeeded)
            {
                await users.AddToRoleAsync(admin, "Admin");
            }
        }
    }

    private static GuideArticle Draft(string language, string slug, string title, string summary, string body) => new()
    {
        LanguageCode = language,
        Slug = slug,
        Title = title,
        Summary = summary,
        Body = body,
        IsPublished = false,
        IncludeInSitemap = false
    };

    private static TransferRoute Route(string slug, string name, string from, string to) => new()
    {
        Slug = slug,
        Name = name,
        FromCity = from,
        ToCity = to,
        Summary = "Quote on request until an administrator publishes a price.",
        IsActive = true
    };

    private static FleetVehicle Vehicle(string slug, string name, string brand, string model, string category, int min, int max, int order, string description, string suitable, string exterior, string interiors, string credits) => new()
    {
        Slug = slug,
        Name = name,
        Brand = brand,
        Model = model,
        Category = category,
        PassengerMin = min,
        PassengerMax = max,
        Description = description,
        SuitableFor = suitable,
        ExteriorImage = exterior,
        InteriorImagesJson = interiors,
        FeaturesJson = "[]",
        CreditsJson = credits,
        IsActive = true,
        DisplayOrder = order
    };
}
