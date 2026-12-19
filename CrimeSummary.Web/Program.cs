using CrimeSummary.Web.Clients;
using CrimeSummary.Web.Services;
using CrimeSummary.Web.Validation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Pure logic: no state, safe to share.
builder.Services.AddSingleton<CrimeSearchValidator>();
builder.Services.AddTransient<CrimeSummaryService>();

// The only two places that talk to the network. Base URLs come from appsettings.json.
builder.Services.AddHttpClient<IPoliceCrimeClient, PoliceCrimeClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["PoliceApi:BaseUrl"] ?? "https://data.police.uk/api/");
    client.Timeout = TimeSpan.FromSeconds(15);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("CrimeSummary/1.0");
});

builder.Services.AddHttpClient<IPostcodeClient, PostcodeClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["PostcodesApi:BaseUrl"] ?? "https://api.postcodes.io/");
    client.Timeout = TimeSpan.FromSeconds(15);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("CrimeSummary/1.0");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();

// Lets the integration tests reference the app (WebApplicationFactory<Program>).
public partial class Program { }