using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Antiforgery;
using ServiceOps.Web.Services;
using ServiceOps.Web.Dtos;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(allowIntegerValues: false));
    });

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter(allowIntegerValues: false));
});

builder.Services.AddAntiforgery();
builder.Services.AddSingleton<IncidentService>();

var app = builder.Build();

app.MapControllers();

app.UseAntiforgery();

//I dont know whatever stuff this is yet so ya: all Comment out.
//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseRouting();

//app.UseAuthorization();

//app.MapStaticAssets();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}")
//    .WithStaticAssets();

    app.MapGet("/", (HttpContext context, IAntiforgery antiforgery) =>
    {
        // i am not sure if incident register needs antiforgery or hidden type 
        //or not do explain later but i am using what i learned.
        var tokens = antiforgery.GetAndStoreTokens(context);

        return Results.Content(
        $"""
        <h1> Register Incident</h1>
        <form action="/send" method="post">
            <input type = "hidden" name="{tokens.FormFieldName}"

                value="{tokens.RequestToken}">
            <input type="text" name="title">
            <input type="text" name="description">
            <button type="submit">Register</button>
        </form>
    """,
        "text/html"
        );
    });

    app.MapPost("/send", ([FromForm] CreateIncidentDto newIncident, IncidentService service) =>
    {
        var incident = service.CreateIncident(newIncident);
        return incident == null ? Results.BadRequest("Empty Field cannot be registered."):
         Results.Ok(incident);
    });

    app.MapGet("/incidents", (IncidentService service) =>
    {
        var incidents = service.GetAllIncidents();

        return Results.Ok(incidents);
    });

    app.MapGet("/GetIncident/{id}", (int id, IncidentService service) =>
    {
        if(id <= 0)
        {
            return Results.BadRequest("Id must be greater than zero.");
        }
        var incident = service.GetIncidentById(id);
        if(incident == null)
        {
            return Results.NotFound("Incident is not found.");
        }
        return Results.Ok(incident);
        
    });

    app.Run();
