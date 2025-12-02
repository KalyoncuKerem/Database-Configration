using Business.Abstract;
using Business.Concrete;
using DataAccess.Contexts;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using AutoMapper.Configuration;

using DataAccess.Profiles;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseInMemoryDatabase("ConStringTestDb");
});

//  AutoMapper 15.1.0 DI
builder.Services.AddAutoMapper(cfg =>
{
    cfg.LicenseKey = "eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxNzk0ODczNjAwIiwiaWF0IjoiMTc2MzQxODM5OCIsImFjY291bnRfaWQiOiIwMTlhOTNlY2UzODA3YTA2OGYzYjIzZmFlMjk0MDhjOSIsImN1c3RvbWVyX2lkIjoiY3RtXzAxa2E5eXRxd3pkbTVzcWdqczRuZG5qdGY0Iiwic3ViX2lkIjoiLSIsImVkaXRpb24iOiIwIiwidHlwZSI6IjIifQ.fGjVx513Mfsh6qlpdC6KXju8OMEUwDN-ZIJMuVuMLWickt6-POrysWGlM9ChtoPm20ZuFi_DFgkyUh6sMhx-Fp_AwlVf55iu_2O-5YW3OzqgJDCM6OPbHuMCxJBJAyGF1BEOXFeV3WetBeVKluAwHVAQhBRys6PpgZlbMVMdthl1TbolY9ccxMYUZEySRbw8aP8SsnQztjwbP3OZdiE-uIM6OEDTdUxQfYVt_cF3smLdQLApbrL3rtzUmcPb6bV-O-aFVa-QDKe48k7QH8HaWrBqqkxxPOtVzw3Ab5qFfQtO8DwAaeIiX8Bi8TNzzCnD_t4viPEJmMIxWXrXIAK0LQ";  // sitesinden aldýðýn key
}, typeof(ConStringProfile).Assembly);


// Encryption service
builder.Services.AddScoped<IEncryptionService, EncryptionManager>();
// Business servisi
builder.Services.AddScoped<IConStringService, ConStringManager>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularClient", policy =>
    {
        policy.WithOrigins("http://localhost:4200")  // Angular dev adresi
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddScoped<IConStringService, ConStringManager>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}



app.UseCors("AllowAngularClient");  //CORS politikasýný kullan

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
