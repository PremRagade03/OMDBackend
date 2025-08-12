// using Microsoft.AspNetCore.Authentication.JwtBearer;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.IdentityModel.Tokens;
// using OnlineMedDonation.Models;
// using System.Text;

// var builder = WebApplication.CreateBuilder(args);

// // ✅ Add DbContext
// builder.Services.AddDbContext<MedDonationContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// // ✅ Add Controllers
// builder.Services.AddControllers();

// // ✅ Add CORS for React frontend
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowFrontend", policy =>
//     {
//         policy.WithOrigins("http://localhost:5173", "https://localhost:5174", "https://localhost:5175") // frontend ports
//               .AllowAnyHeader()
//               .AllowAnyMethod()
//               .AllowCredentials();
//     });
// });

// // ✅ Configure JWT Authentication
// var jwtKey = builder.Configuration["Jwt:Key"];
// var jwtIssuer = builder.Configuration["Jwt:Issuer"];
// var jwtAudience = builder.Configuration["Jwt:Audience"];

// builder.Services.AddAuthentication(options =>
// {
//     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
// })
// .AddJwtBearer(options =>
// {
//     options.TokenValidationParameters = new TokenValidationParameters
//     {
//         ValidateIssuer = true,
//         ValidateAudience = true,
//         ValidateLifetime = true,
//         ValidateIssuerSigningKey = true,
//         ValidIssuer = jwtIssuer,
//         ValidAudience = jwtAudience,
//         IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
//     };

//     // Optional: Required if using cookies with frontend
//     options.Events = new JwtBearerEvents
//     {
//         OnMessageReceived = context =>
//         {
//             var accessToken = context.Request.Headers["Authorization"];
//             if (!string.IsNullOrEmpty(accessToken) && accessToken.ToString().StartsWith("Bearer "))
//             {
//                 context.Token = accessToken.ToString().Substring("Bearer ".Length).Trim();
//             }
//             return Task.CompletedTask;
//         }
//     };
// });

// // ✅ Add Authorization
// builder.Services.AddAuthorization();

// var app = builder.Build();

// // ✅ Apply CORS policy
// app.UseCors("AllowFrontend");

// // ✅ Configure Middleware
// if (!app.Environment.IsDevelopment())
// {
//     app.UseExceptionHandler("/Error");
//     app.UseHsts();
// }

// app.UseHttpsRedirection();
// app.UseStaticFiles();

// app.UseRouting();

// app.UseAuthentication();
// app.UseAuthorization();

// app.MapControllers();

// app.Run();


using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OnlineMedDonation.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ✅ Securely inject secrets from environment variables
var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD");
var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY");

var config = builder.Configuration;
var connectionTemplate = config.GetConnectionString("DefaultConnection");
var connectionString = connectionTemplate?.Replace("{DB_PASSWORD}", dbPassword);

// ✅ Add DbContext with real connection string
builder.Services.AddDbContext<MedDonationContext>(options =>
    options.UseSqlServer(connectionString));

// ✅ Add Controllers
builder.Services.AddControllers();

// ✅ CORS - Allow frontend (open policy for Render or restrict to your deployed frontend URL)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .AllowAnyOrigin() // ❗ In production, replace with your frontend domain
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ✅ Configure JWT Authentication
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
        ValidateIssuerSigningKey = true,
        ValidIssuer = config["Jwt:Issuer"],
        ValidAudience = config["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

// ✅ Add Authorization
builder.Services.AddAuthorization();

var app = builder.Build();

// ✅ Use CORS
app.UseCors("AllowFrontend");

// ✅ Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
