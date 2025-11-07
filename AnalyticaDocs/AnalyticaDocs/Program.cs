using AnalyticaDocs.Repo;
using AnalyticaDocs.Repository;
using AnalyticaDocs.Services;
using OfficeOpenXml;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session expiration
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddScoped<ICommonUtil, CommonUtil>();
builder.Services.AddScoped<IAdmin, AdminRepo>();
builder.Services.AddScoped<IDeviceModules, DeviceModulesRepo>();
builder.Services.AddScoped<IDevices, DevicesRepo>();
builder.Services.AddScoped<ISurveyNavigation, SurveyNavigation>();
builder.Services.AddScoped<ISurveyTracking, SurveyTrackingRepo>();
builder.Services.AddScoped<ISurveyAssignment, SurveyAssignmentRepo>();
builder.Services.AddScoped<ISublocationManagement, SublocationManagementRepo>();

// Survey Draft System Services
builder.Services.AddScoped<ISurveyDraftService, SurveyDraftService>();
builder.Services.AddScoped<ISurveyReportService, SurveyReportService>();


builder.Services.AddScoped<ISurveyReportService, SurveyReportService>();


QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
ExcelPackage.License.SetNonCommercialOrganization("ABTMS");

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseSession();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=UserLogin}/{action=Index}/{id?}");

app.Run();
