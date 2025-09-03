using System.Globalization;
using Microsoft.AspNetCore.Localization;
using AspNet.LocalizationSample;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add controllers with localization
builder.Services.AddControllers()
    .AddDataAnnotationsLocalization(options =>
    {
        options.DataAnnotationLocalizerProvider = (type, factory) =>
            factory.Create(typeof(SharedResources));
    });

// Add localization services
builder.Services.AddLocalization();

// Configure supported cultures
var supportedCultures = new[]
{
    new CultureInfo("en-US"), // English (default)
    new CultureInfo("uk-UA"), // Ukrainian
    new CultureInfo("pl-PL")  // Polish
};

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("en-US");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;

    // Configure culture providers (order matters!)
    options.RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new QueryStringRequestCultureProvider(), // ?culture=uk-UA
        new CookieRequestCultureProvider(),      // Cookie: .AspNetCore.Culture
        new AcceptLanguageHeaderRequestCultureProvider() // Accept-Language header
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Use request localization
app.UseRequestLocalization();

// Map controllers
app.MapControllers();

app.Run();
