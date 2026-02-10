using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MiniBNB.Services;
using Models.AppDbContext;



AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
{
    Console.WriteLine("Unhandled exception:");
    Console.WriteLine(e.ExceptionObject);
};

TaskScheduler.UnobservedTaskException += (sender, e) =>
{
    Console.WriteLine("Unobserved task exception:");
    Console.WriteLine(e.Exception);
    e.SetObserved();
};


try
{
    var builder = WebApplication.CreateBuilder(args);
    var jwtSettings = builder.Configuration.GetSection("Jwt");
    var key = System.Text.Encoding.ASCII.GetBytes(jwtSettings["Key"]);

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAngular", policy =>
        {
            policy
                .WithOrigins("http://localhost:4200")
                .WithOrigins("http://localhost:8000")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
    });

    builder.Services.AddScoped<IListingService, ListingService>();


    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ClockSkew = TimeSpan.Zero
        };
    });

    builder.Services.AddAuthorization();
    builder.Services.AddControllers();
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();

    var test = new OpenApiReference
    {
        Type = ReferenceType.SecurityScheme,
        Id = "Bearer"
    };

    builder.Services.AddSwaggerGen(options =>
    {
        // Add JWT Authentication
        options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter your JWT token in the format: Bearer {your token}"
        });

        options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });

    });

    builder.Services.AddDbContext<AppDbContext>(options =>

    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))

);


    builder.Services.AddHttpContextAccessor();


    builder.Services.Scan(scan => scan
    .FromAssemblies(AppDomain.CurrentDomain.GetAssemblies())
    .AddClasses(classes => classes.Where(t => t.Name.EndsWith("Service")))
    .AsSelf()
    .WithScopedLifetime()
    );

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseStaticFiles();

    /*  using (var scope = app.Services.CreateScope())
      {
          var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

          if (db.Database.CanConnect())
          {
              Console.WriteLine("? Database connection successful");
          }
          else
          {
              Console.WriteLine("? Database connection failed");
          }

          using (var scopeMigration = app.Services.CreateScope())
          {
              var dbMigration = scopeMigration.ServiceProvider.GetRequiredService<AppDbContext>();
              dbMigration.Database.Migrate();
          }
      }*/


    app.UseCors("AllowAngular");
    app.UseHttpsRedirection();

    app.UseAuthentication();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine("Startup exception caught:");
    Console.WriteLine(ex.ToString());
    Console.WriteLine("Press any key to exit...");
    Console.ReadKey();
}

public partial class Program { }