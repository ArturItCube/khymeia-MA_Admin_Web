// File: Khymeia.Admin/Program.cs
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;
using Khymeia.Admin.Components; // Ensure this using matches your App component location

var builder = WebApplication.CreateBuilder(args);

// --- START Authentication Configuration (TEMPORARILY DISABLED/PLACEHOLDERS) ---
/* // UNCOMMENT WHEN ENTRA ID DETAILS ARE AVAILABLE
builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"));

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = options.DefaultPolicy;
});
*/
// --- END Authentication Configuration ---

// *** INIZIO CODICE DA VERIFICARE/DECOMMENTARE ***
// Aggiungi SEMPRE i servizi per Razor Pages (necessari per _Host.cshtml e Identity UI)
builder.Services.AddRazorPages();
// .AddMicrosoftIdentityUI(); // Lascia commentato se non configuri Entra ID ora

// Aggiungi SEMPRE i servizi per i Controller MVC (spesso usati da Identity UI)
builder.Services.AddControllersWithViews();
// .AddMicrosoftIdentityUI(); // Lascia commentato se non configuri Entra ID ora
// *** FINE CODICE DA VERIFICARE/DECOMMENTARE ***


builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient("KhymeiaApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:7221");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

/* // UNCOMMENT WHEN ENTRA ID DETAILS ARE AVAILABLE
app.UseAuthentication();
*/
app.UseAuthorization();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Mappa i controller (necessario per Identity UI quando abilitata)
app.MapControllers(); // Lascia questo decommentato

app.Run();