using Task_Manager.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Task_Manager.Authorization;
var builder = WebApplication.CreateBuilder(args);
var key = "This_is_secret_key_12345";
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<TaskServices>();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).
AddJwtBearer(options=>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = false;
    options.TokenValidationParameters=new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey= new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        RoleClaimType=ClaimTypes.Role
    };
});
builder.Services.AddAuthorization();
//builder.Services.AddAuthorization(options =>
//{
//    options.AddPolicy("DeleteTask", policy =>
//    policy.RequireClaim("Permission", "Tasks.Delete"));
//    options.AddPolicy("CreateTask", policy =>https://media.insider.in/image/upload/w_800/v1765370046/mqdp7cty2sw4jjfkcjdd.jpg
//    policy.RequireClaim("Permission", "Tasks.Create"));
//    options.AddPolicy("ViewTask", policy =>
//    policy.RequireClaim("permission", "Tasks.View"));
//});
builder.Services.AddSingleton<IAuthorizationHandler, PermissionHandler>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
