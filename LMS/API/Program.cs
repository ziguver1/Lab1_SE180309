using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using PRN232.LMS.Repositories.Data;
using Repositories.Implements;
using Repositories.Interfaces;
using Services.Implements;
using Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<LmsDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IStudentService, StudentService>();

builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<ICourseService, CourseService>();

builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<ISubjectService, SubjectService>();

builder.Services.AddScoped<ISemesterRepository, SemesterRepository>();
builder.Services.AddScoped<ISemesterService, SemesterService>();

builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "LMS REST API",
        Version = "v1",
        Description = "RESTful API for Learning Management System - PRN232 Lab 1"
    });

    options.EnableAnnotations();

    var apiXmlPath = Path.Combine(AppContext.BaseDirectory, "API.xml");
    if (File.Exists(apiXmlPath))
    {
        options.IncludeXmlComments(apiXmlPath);
    }

    var servicesXmlPath = Path.Combine(AppContext.BaseDirectory, "Services.xml");
    if (File.Exists(servicesXmlPath))
    {
        options.IncludeXmlComments(servicesXmlPath);
    }
});

var app = builder.Build();

// Automatically apply database migrations on startup with a retry loop (to wait for the DB container to boot)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    var context = services.GetRequiredService<LmsDbContext>();
    
    var retryCount = 6;
    var delayBetweenRetriesSeconds = 10;
    
    for (int retry = 1; retry <= retryCount; retry++)
    {
        try
        {
            logger.LogInformation("Attempting to apply migrations on startup (Attempt {Attempt}/{Total})...", retry, retryCount);
            context.Database.Migrate();
            logger.LogInformation("Migrations applied successfully.");
            break;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to apply migrations on attempt {Attempt}. Database might not be ready.", retry);
            if (retry == retryCount)
            {
                logger.LogError(ex, "Exceeded maximum retry attempts for applying migrations. Exiting.");
                throw;
            }
            Thread.Sleep(TimeSpan.FromSeconds(delayBetweenRetriesSeconds));
        }
    }
}

app.UseSwagger(options =>
{
    options.RouteTemplate = "openapi/{documentName}.json";
});

app.UseSwaggerUI(options =>
{
    options.RoutePrefix = "docs";
    options.SwaggerEndpoint("/openapi/v1.json", "LMS REST API v1");
    options.DocumentTitle = "LMS REST API Documentation";
});

app.MapGet("/", context =>
{
    context.Response.Redirect("/docs");
    return Task.CompletedTask;
});

app.UseAuthorization();

app.MapControllers();

app.Run();