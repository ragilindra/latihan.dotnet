using LatihanDotnet.BusinessServices;
using LatihanDotnet.DataAccess;
using OfficeOpenXml;

ExcelPackage.License.SetNonCommercialOrganization("LatihanDotnet");

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<NoteBusinessService>();
builder.Services.AddScoped<NoteDataAccess>();
builder.Services.AddScoped<ExcelBusinessService>();
builder.Services.AddScoped<ExcelDataAccess>();
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<QueryDataAccess>();
builder.Services.AddScoped<QueryBusinessService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
