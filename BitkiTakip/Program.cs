using System.Text.Json.Serialization;
using BitkiTakip.Repositories;
using BitkiTakip.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddSingleton<IBitkiRepository, JsonBitkiRepository>();
builder.Services.AddScoped<IBitkiServisi, BitkiServisi>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();
