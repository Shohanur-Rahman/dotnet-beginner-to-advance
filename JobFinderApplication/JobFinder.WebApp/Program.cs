using JobFinder.Business.Configuration;
using JobFinder.Common.Configuration;
using JobFinder.Common.Settings;
using JobFinder.Data.Configuration;
using JobFinder.Data.DB;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<JobFinderDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddOptions<EmailSettings>()
            .Bind(builder.Configuration.GetSection("EmailSettings"))
            .ValidateDataAnnotations();

builder.Services.AddRepoServices().AddInfrastructureServices().AddBusinessServices();

builder.Services.AddAutoMapper(cfg =>
{
    //cfg.LicenseKey = "<license key here>";
}, AppDomain.CurrentDomain.GetAssemblies());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();


app.MapControllerRoute(
           name: "areas",
           pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
         ).WithStaticAssets(); ;

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
