using Microsoft.Extensions.DependencyInjection.Extensions;
using Telerik.Reporting.Cache.File;
using Telerik.Reporting.Services;
using Telerik.Reporting.Services.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add MVC & NewtonsoftJson
builder.Services.AddControllersWithViews()
    .AddNewtonsoftJson(options => options.SerializerSettings.ContractResolver =
        new Newtonsoft.Json.Serialization.DefaultContractResolver());

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", b =>
        b.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// Telerik Reporting Service Configuration
builder.Services.TryAddSingleton<IReportServiceConfiguration>(sp =>
{
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    return new ReportServiceConfiguration
    {
        //ReportingEngineConfiguration = sp.GetService<IConfiguration>(),
        HostAppId = "MyApp",
        Storage = new FileStorage(),
        ReportSourceResolver = new UriReportSourceResolver(
            Path.Combine(env.WebRootPath, "Reports"))
            .AddFallbackResolver(new TypeReportSourceResolver()),
        ReportSharingTimeout = 30,
        ClientSessionTimeout = 15
    };
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseTelerikReporting();
app.UseRouting();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");
});

app.Run();
