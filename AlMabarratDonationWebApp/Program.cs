using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Core.Repositories.Base;
using AlMabarratDonationWebApp.Infrastructure.Data;
using AlMabarratDonationWebApp.Infrastructure.Repositories;
using AlMabarratDonationWebApp.Infrastructure.Repositories.Base;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Application.Services;
using AlMabarratDonationWebApp.Application.Profiles;
using AlMabarratDonationWebApp.Application.MappingProfiles;
using AlMabarratDonationWebApp.Core.Services;
using AlMabarratDonationWebApp.Service.Services;
using AlMabarratDonationWebApp.Service.MappingProfiles;
using AlMabarratDonationWebApp.Application.Mappings;
using AlMabarratDonationWebApp.Application.Donors.Queries;
using AlMabarratDonationWebApp.Application.Orphans.Queries;
using FluentValidation.AspNetCore;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;
using Serilog;
using AlMabarratDonationWebApp.Application.Campaigns.Queries;
using Microsoft.AspNetCore.Mvc.Razor;
using Stripe;
using System.Globalization;
using AlMabarratDonationWebApp.Services;

var builder = WebApplication.CreateBuilder(args);
// ======================
// Localization (✔ Moved here BEFORE Build())
// ======================
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.AddControllersWithViews()
    .AddViewLocalization(LanguageViewLocationExpanderFormat.SubFolder)
    .AddDataAnnotationsLocalization();

// ======================
// Stripe
// ======================
builder.Services.AddRazorPages();

StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
    options.FormFieldName = "__RequestVerificationToken";
}); 


// ======================
// Serilog Configuration
// ======================
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("Logs/general-log-.txt", rollingInterval: RollingInterval.Day)
    // Filtered loggers...
    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(le =>
            le.Properties.ContainsKey("SourceContext") &&
            le.Properties["SourceContext"].ToString().Contains("SettingsController"))
        .WriteTo.File("Logs/settings-log-.txt", rollingInterval: RollingInterval.Day))
    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(le =>
            le.Properties.ContainsKey("SourceContext") &&
            le.Properties["SourceContext"].ToString().Contains("StaffController"))
        .WriteTo.File("Logs/staff-log-.txt", rollingInterval: RollingInterval.Day))
    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(le =>
            le.Properties.ContainsKey("SourceContext") &&
            le.Properties["SourceContext"].ToString().Contains("SponsorshipController"))
        .WriteTo.File("Logs/sponsorship-log-.txt", rollingInterval: RollingInterval.Day))
    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(le =>
            le.Properties.ContainsKey("SourceContext") &&
            le.Properties["SourceContext"].ToString().Contains("SponsorshipRequestController"))
        .WriteTo.File("Logs/sponsorship-log-.txt", rollingInterval: RollingInterval.Day))
     .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(le =>
            le.Properties.ContainsKey("SourceContext") &&
            le.Properties["SourceContext"].ToString().Contains("SponsorshipRepository"))
        .WriteTo.File("Logs/sponsorshipRepo-log-.txt", rollingInterval: RollingInterval.Day))
    .WriteTo.Logger(lc => lc
    .Filter.ByIncludingOnly(le =>
        le.Properties.ContainsKey("SourceContext") &&
        le.Properties["SourceContext"].ToString().Trim('"').EndsWith("SponsorshipService"))
    .WriteTo.File("Logs/sponsorshipserv-log-.txt", rollingInterval: RollingInterval.Day))

    .CreateLogger();

builder.Host.UseSerilog();

// ======================
// Configuration
// ======================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// ========== Identity/Cookie Configuration ==========
// Fixes login redirect and AccessDenied (forbidden) handling
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";     // For unauthenticated users
    options.AccessDeniedPath = "/Home/Error403";       // For unauthorized users (wrong role)
});

// ======================
// DbContexts
// ======================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// ======================
// Identity Configuration (use ApplicationDbContext)
// ======================
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 1;
    options.SignIn.RequireConfirmedEmail = true;
    options.SignIn.RequireConfirmedAccount = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.SignIn.RequireConfirmedEmail = true;
});
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddTransient<IEmailSender, EmailSender>();

// ======================
// Repositories
// ======================
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ICampaignRepository, CampaignRepository>();
builder.Services.AddScoped<ISponsorshipRequestRepository, SponsorshipRequestRepository>();
builder.Services.AddScoped<ISponsorshipRepository, SponsorshipRepository>();
builder.Services.AddScoped<IStaffRepository, StaffRepository>();
builder.Services.AddScoped<IOrphanRepository, OrphanRepository>();
builder.Services.AddScoped<IDonorRepository, DonorRepository>();
builder.Services.AddScoped<INationalityRepository, NationalityRepository>();
builder.Services.AddScoped<ISponsorshipSettingsRepository, SponsorshipSettingsRepository>();
//builder.Services.AddScoped<IPaymentRepository, SponsorshipSettingsRepository>();
builder.Services.AddScoped<IContactRepository, ContactRepository>();
builder.Services.AddScoped<IDonationTypeRepository, DonationTypeRepository>();
builder.Services.AddScoped<ISponsorshipPaymentRepository, SponsorshipPaymentRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IReminderRepository, ReminderRepository>();

// ======================
// MediatR
// ======================
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(GetDonorCountQueryHandler).Assembly);
});
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(GetOrphanCountQueryHandler).Assembly);
});
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(GetSponsorshipCountQueryHandler).Assembly);
});
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(GetActiveCampaignsCountQueryHandler).Assembly);
});
// ======================
// Application Services
// ======================
builder.Services.AddScoped<IDonorService, DonorService>();
builder.Services.AddScoped<IStaffService, StaffService>();
builder.Services.AddScoped<ISponsorshipRequestService, SponsorshipRequestService>();
builder.Services.AddScoped<ICampaignService, CampaignService>();
builder.Services.AddScoped<IOrphanService, OrphanService>();
builder.Services.AddScoped<ISponsorshipSettingsService, SponsorshipSettingsService>();
builder.Services.AddScoped<ISponsorshipService, SponsorshipService>();
builder.Services.AddScoped<ISponsorshipPaymentService, SponsorshipPaymentService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<ContactService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IDonationTypeService, DonationTypeService>();
//builder.Services.AddScoped<ISponsorshipReminderService, SponsorshipReminderService>();
builder.Services.AddHostedService<SponsorshipReminderHostedService>();
builder.Services.AddScoped<IReminderService, ReminderService>();


// ======================
// AutoMapper
// ======================
builder.Services.AddAutoMapper(typeof(DonorProfile));
builder.Services.AddAutoMapper(typeof(OrphanProfile));
builder.Services.AddAutoMapper(typeof(StaffProfile));
builder.Services.AddAutoMapper(typeof(NotificationProfile));
builder.Services.AddAutoMapper(typeof(SponsorshipSettingsProfile).Assembly);
builder.Services.AddAutoMapper(typeof(ContactProfile));
// ======================
// Miscellaneous
// ======================
builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");
builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
    });

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "AlMabarrat API", Version = "v1" });
    c.SupportNonNullableReferenceTypes();
    c.UseAllOfToExtendReferenceSchemas();
});

// ======================
// CORS Policy
// ======================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policyBuilder =>
    {
        policyBuilder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// ======================
// Middleware Pipeline
// ======================
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
// ======================
// Localization Middleware
// ======================

var cultureInfo = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

var supportedCultures = new[] { "en-US", "ar", "fr" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("en-US")
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseCors("AllowAll");


app.UseAuthentication();
app.UseAuthorization();

// ========== Custom StatusCode Pages for 401/403 ==========
// This ensures user-friendly error display!
app.UseStatusCodePages(async context =>
{
    var response = context.HttpContext.Response;

    if (response.StatusCode == 401)
    {
        // Unauthenticated: redirect to login
        response.Redirect("/Identity/Account/Login");
    }
    else if (response.StatusCode == 403)
    {
        // Forbidden: show your user-friendly error page
        response.Redirect("/Home/Error403");
    }
});

// Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AlMabarrat API V1");
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// ======================
// Seed Roles and Admin User
// ======================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var identityContext = services.GetRequiredService<ApplicationDbContext>();
    identityContext.Database.Migrate();

    var context = services.GetRequiredService<AppDbContext>();
    context.Database.Migrate();

    var userManager = services.GetRequiredService<UserManager<AppUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    await SeedRolesAsync(roleManager);
    await SeedAdminUserAsync(userManager, roleManager);
}

async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
{
    string[] roles = { "Admin", "Donor", "Staff" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

async Task SeedAdminUserAsync(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
{
    var adminEmail = "admin@domain.com";
    var adminPassword = "Admin@123";

    var user = await userManager.FindByEmailAsync(adminEmail);
    if (user == null)
    {
        user = new AppUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = "Admin User",
            UserType = "Admin",
            Address = "123 Admin Street",
            City = "Beirut",
            Country = "Lebanon",
            PostalCode = "0000"
        };

        var result = await userManager.CreateAsync(user, adminPassword);
        if (result.Succeeded)
        {
            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirm = await userManager.ConfirmEmailAsync(user, token);

            if (confirm.Succeeded)
            {
                await userManager.UpdateAsync(user);
                await userManager.AddToRoleAsync(user, "Admin");
            }
            else
            {
                throw new Exception("Email confirmation failed: " + string.Join(", ", confirm.Errors.Select(e => e.Description)));
            }
        }
        else
        {
            throw new Exception("Admin creation failed: " + string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }
}

app.Run();
