using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using uebungJWT;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

// 🔐 Manual JWT setup using JWKS URI
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(async (options) =>
{
  
    options.Authority = "http://localhost:4200/edge/auth";
    options.Audience = "edge-frontend-hub";
    options.RequireHttpsMetadata = false;
    
    
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        IssuerSigningKey= new JsonWebKey(await new JwtHelper(options.Authority).GetKeysJson()),
        //ValidIssuer = options.Authority,
        ValidateAudience = true,
        ValidAudience = "edge-frontend-hub",
        

    };

    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine("Authentication failed: " + context.Exception.Message);
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            Console.WriteLine("Token validated for: " + context.Principal.Identity?.Name);
            return Task.CompletedTask;
        }        
    };
});


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("admin"));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(options => options.WithOrigins(
        "http://dvsedge/edge/hub",
        "http://192.168.142.240/edge/hub",
        "http://192.168.214.240/edge/hub",
        "https://remoteservice.dvs-technology.com/edge/hub",
        "https://test.connect.dvs-technology.com/edge/hub",
        "https://stage.connect.dvs-technology.com/edge/hub",
        "https://connect.dvs-technology.com/edge/hub")
    .AllowAnyMethod()
     .AllowAnyHeader());

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();