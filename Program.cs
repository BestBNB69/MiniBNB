
using System;
using Models.AppDbContext;
using Microsoft.EntityFrameworkCore;
using Scrutor;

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
    var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]);

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAngular", policy =>
        {
            policy
                .WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
    });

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
    builder.Services.AddSwaggerGen();

    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")
        )
    );
    builder.Services.Scan(scan => scan
    .FromAssemblies(AppDomain.CurrentDomain.GetAssemblies())
    .AddClasses(classes => classes.Where(t => t.Name.EndsWith("Service")))
    .AsSelf()
    .WithScopedLifetime()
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


    using (var scope = app.Services.CreateScope())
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
    }

    app.UseAuthentication();
    app.UseAuthorization();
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