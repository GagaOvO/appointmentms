using System.Reflection;
using System.Runtime;
using System.Text;
using AppointmentMS.Api.Web;
using AppointmentMS.Api.Web.Extensions;
using AppointmentMS.Api.Web.Mappers;
using AppointmentMS.Api.Web.Services;
using AppointmentMS.Api.Web.StartupExtensions.Middlewares;
using AppointmentMS.DataAccess.DataAccess;
using AppointmentMS.DataAccess.Models;
using AppointmentMS.DataAccess.Repositories;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddRouting(options => options.LowercaseUrls = true);

//builder.Services.AddEndpointsApiExplorer();

//Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options => {
            options.SaveToken = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["AppSettings:JWTSecret"]!)),
            };
        });

builder.Services.AddAuthorization();

builder.Services.AddIdentityCore<User>(options =>
    {
        // Password settings
        options.Password.RequiredLength = 8;
        // Lockout settings
        options.Lockout.MaxFailedAccessAttempts = 5;
        // User settings
        options.User.RequireUniqueEmail = true;

        //Sign In settings
        options.SignIn.RequireConfirmedAccount = false;
        options.SignIn.RequireConfirmedEmail = false;
    }).AddRoles<Role>()
    .AddSignInManager()
    .AddEntityFrameworkStores<AppointmentMSDbContext>().AddDefaultTokenProviders();

//Services
builder.Services.AddTransient<IPermissionsFilterService, PermissionsFilterService>();

builder.Services.AddHttpContextAccessor();

// Database
builder.Services.AddDbContextPool<AppointmentMSDbContext>(opt => opt
    .UseNpgsql(builder.Configuration.GetConnectionString("DbContext")));

//Settings
builder.Services.Configure<APMSSettings>(builder.Configuration.GetSection("AppSettings"));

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
    //app.CommitMigrations();
}

app.Run();