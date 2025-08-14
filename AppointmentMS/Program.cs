using System.Reflection;
using AppointmentMS.Api.Web.Extensions;
using AppointmentMS.Api.Web.Mappers;
using AppointmentMS.Api.Web.RequestValidators;
using AppointmentMS.Api.Web.Services;
using AppointmentMS.Api.Web.StartupExtensions.Middlewares;
using AppointmentMS.DataAccess.DataAccess;
using AppointmentMS.DataAccess.Models;
using AppointmentMS.DataAccess.Repositories;
using MediatR;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddRouting(options => options.LowercaseUrls = true);

//builder.Services.AddEndpointsApiExplorer();

//Authentication
builder.Services.AddAuthentication(options =>
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/docs/index.html";
    })
    .AddCookie(IdentityConstants.ApplicationScheme).AddBearerToken(IdentityConstants.BearerScheme);

builder.Services.AddIdentityCore<User>(options =>
    {
        // Password settings
        options.Password.RequiredLength = 8;
        // Lockout settings
        options.Lockout.MaxFailedAccessAttempts = 5;
        // User settings
        options.User.RequireUniqueEmail = true;
    }).AddApiEndpoints()
    .AddSignInManager()
    .AddRoles<Role>()
    .AddEntityFrameworkStores<AppointmentMSDbContext>();

//Services
builder.Services.AddTransient<IPermissionsFilterService, PermissionsFilterService>();

// Database
builder.Services.AddDbContextPool<AppointmentMSDbContext>(opt => opt
    .UseNpgsql(builder.Configuration.GetConnectionString("DbContext")));


// Repo's
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAppointmentsRepository, AppointmentsRepository>();
builder.Services.AddScoped<IUsersRepository, UsersRepository>();
builder.Services.AddScoped<IServicesRepository, ServicesRepository>();
builder.Services.AddScoped<IBranchesRepository, BranchesRepository>();
builder.Services.AddScoped<IOfferedServicesBranchRepository, OfferedServicesBranchRepository>();
builder.Services.AddScoped<IUserRolesRepository, UserRolesRepository>();

builder.Services.AddAutoMapper(typeof(AutoMapperProfile));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
var app = builder.Build();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ExceptionMiddleware>();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AppointmentsMS API");
        c.RoutePrefix = "docs";
    });
    app.CommitMigrations();
}

app.Run();