using DapperApi.Data;
using DapperApi.Data.Interface;
using emsdemoapi.Data.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("SqlCon")));
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

//builder.Services.AddScoped<IStudent, StudentService>();
//builder.Services.AddScoped<IBranch, BranchService>();
 builder.Services.AddScoped<ICountry, CountryService>();
 builder.Services.AddScoped<IEmployee, EmployeeService>();
builder.Services.AddScoped<IDistrict, DistrictService>();
    builder.Services.AddScoped<ILanguage, LanguageService>();






var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
