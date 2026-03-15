using BackendApi.Data;
using BackendApi.Mappers;
using AutoMapper;
using Microsoft.Data.Sqlite;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.Data.Common;
using System.Text;
using BackendApi.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = "Data Source=zboxdb.sqlite";

builder.Services.AddScoped<IDbConnection>(_ => new SqliteConnection(connectionString));

builder.Services.AddScoped<BoxRepository>();
builder.Services.AddScoped<LockerRepository>();
builder.Services.AddScoped<AuthRepository>();
builder.Services.AddScoped<ShipmentRepository>();

builder.Services.AddControllers();

builder.Services.AddAutoMapper(typeof(BoxMapper));
builder.Services.AddAutoMapper(typeof(LockerMapper));
builder.Services.AddAutoMapper(typeof(ShipmentMapper));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Box API", Version = "v2.05" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Bearer {token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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

var jwtSettings = builder.Configuration.GetSection("Jwt");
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
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero, // delete me
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]))
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("UserOnly", policy => policy.RequireRole("User"));
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMyApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5069")
                .AllowAnyMethod() 
                .AllowAnyHeader() 
                .AllowCredentials();
        });
});

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var dbConnection = scope.ServiceProvider.GetRequiredService<IDbConnection>();
    dbConnection.Open();

    var createTables = new string[]
    {
        @"
            CREATE TABLE IF NOT EXISTS Boxes (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Latitude REAL NOT NULL,
                Longitude REAL NOT NULL
            );
        ",
        @"
            CREATE TABLE IF NOT EXISTS Lockers (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                BoxId INTEGER NULL,
                State INTEGER NOT NULL,
                FOREIGN KEY (BoxId) REFERENCES Boxes(Id) ON DELETE SET NULL
            );
        ",
        @"
            CREATE TABLE IF NOT EXISTS LockerStateHistory (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                LockerId INTEGER NOT NULL,
                State INTEGER NOT NULL,
                ChangedAt DATETIME NOT NULL,
                FOREIGN KEY (LockerId) REFERENCES Lockers(Id)
            );
        ",
        @"
            CREATE TABLE IF NOT EXISTS Shipments (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                LockerId INTEGER NOT NULL,
                CustomerEmail TEXT NOT NULL,
                InsertedAt TEXT NOT NULL,
                PickedUpAt TEXT,
                Type INTEGER NOT NULL,
                Price REAL NOT NULL,
                FOREIGN KEY (LockerId) REFERENCES Lockers(Id)
            );
        ",
        @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Email TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                Role INTEGER NOT NULL
            );
        "
    };

    foreach (var tableSql in createTables)
    {
        using var command = dbConnection.CreateCommand();
        command.CommandText = tableSql;
        command.ExecuteNonQuery();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseCors("AllowMyApp");

app.MapControllers();

app.Run();
