using PruebaMud.Components;
using MudBlazor.Services;
using Microsoft.EntityFrameworkCore;
using PruebaMud.Data;
using PruebaMud.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using PruebaMud.Components.Account;
using Microsoft.AspNetCore.Authorization;
using PruebaMud.Authorization;
using System.Security.Claims;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMudServices();
builder.Services.AddScoped<PedidoService>();
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<RequestService>();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Agregado para la autenticación
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
        options.SignIn.RequireConfirmedAccount = false)   // false para pruebas locales
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<AppDbContext>()
        .AddSignInManager()
        .AddDefaultTokenProviders();
builder.Services.AddScoped<UserAdministrationService>();
builder.Services.AddScoped<RoleAdministrationService>();


//Agregado para las politicas de permisos
builder.Services.AddAuthorization();
builder.Services.AddSingleton<IAuthorizationPolicyProvider,PermissionPolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler,PermissionAuthorizationHandler>();
//Agregado para las politicas de permisos

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());

// Agregado para la autenticación

// Agregado para la llamada a N8N

builder.Services.AddHttpClient<N8nService>();
builder.Services.AddScoped<ResultStore>();
builder.Services.AddHttpClient<N8nService>(c => c.Timeout = TimeSpan.FromSeconds(60));
builder.Services.AddScoped<CalcState>();
// Agregado para la llamada a N8N

//Agreado para la respuesta de N8N, guardar en la base de datos
builder.Services.AddScoped<CalcResultadoService>();

//Agregado para la llamada a la API local

builder.Services.AddHttpClient<LocalApiService>();
builder.Services.AddScoped<AlgoritmoResultState>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

// Añadida para la gestion de roles
 using (var scope = app.Services.CreateScope())
 {
     await IdentitySeeder.SeedRolesAsync(scope.ServiceProvider);
 }

 

app.Run();
