using SecureAiHelpdesk.Api.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

/*
JsonStringEnumConverter => shows "Open" instead of 0 in JSON.
 If Swagger's example still shows numbers, 
 that's only the docs display. The real requests
  and responses use the words.
*/ 

builder.Services.AddControllers()
        .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();  // Registers the standard error format
builder.Services.AddSingleton<ITicketService, InMemoryTicketService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var app = builder.Build();
app.UseExceptionHandler(); // catches crashes and answers with that format

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
