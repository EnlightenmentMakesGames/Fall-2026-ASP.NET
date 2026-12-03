using System.IO;
using Microsoft.Extensions.Logging;
using OpsDemo;

var builder = WebApplication.CreateBuilder(args);

//Configure the logger
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

//Hardcode the App Version
const string appVersion = "1.0.0";
builder.Services.AddSingleton(new AppInfo(appVersion));

var app = builder.Build();

//Set up Middleware
app.UseMiddleware<RequestLoggingMiddleware>();

//A simple root endpoint
app.MapGet("/", () => "Hello World!");

//Health Endpoint
app.MapGet("/health", (AppInfo info) => {
    var utcNow = DateTime.UtcNow;

    //Get the disk free space
    var drive = DriveInfo.GetDrives().FirstOrDefault(d => d.IsReady);
    long freeBytes = drive?.AvailableFreeSpace ?? -1;

    //Set up the payload
    var payload = new {
        status = "Healthy",
        appVersion = info.Version,
        timestamp = utcNow.ToString("o"),
        diskFreeBytes = freeBytes
    };

    //Return the payload
    return Results.Json(payload);
});

app.Run();