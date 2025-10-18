using Microsoft.EntityFrameworkCore;
using TodoApp.Components;
using TodoApp.Data;
using TodoApp.Services;

// builder skapar och konfigurerar vår applikation
var builder = WebApplication.CreateBuilder(args);

// ====================
// LÄGG TILL SERVICES
// ====================
// Services är komponenter som vår app behöver för att fungera

// Lägg till Razor Components (Blazor komponenter)
builder.Services.AddRazorComponents()
    // Lägg till interaktivitet med Server render mode
    .AddInteractiveServerComponents();

// ====================
// KONFIGURERA SQLITE DATABAS
// ====================

// Bestäm var databasfilen ska ligga
// LocalApplicationData = en mapp som är specifik för applikationen och användaren
// På Windows: C:\Users\[användarnamn]\AppData\Local\TodoApp\todos.db
// På Mac: ~/Library/Application Support/TodoApp/todos.db
// På Linux: ~/.local/share/TodoApp/todos.db
var dbPath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "TodoApp",           // Vår app-mapp
    "todos.db"          // Databasfilen
);

// Skapa mappen om den inte redan finns
// GetDirectoryName hämtar katalog-delen av sökvägen
// Directory.CreateDirectory skapar mappen (gör inget om den redan finns)
Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

// Registrera TodoDbContext med Dependency Injection
// AddDbContext säger åt DI-systemet: "När någon behöver TodoDbContext, skapa en med dessa inställningar"
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));  // Anslut till SQLite med vår databas-sökväg

// ====================
// REGISTRERA VÅRA EGNA SERVICES
// ====================

// Registrera TodoService med Dependency Injection
// AddScoped = Skapa en ny instance per circuit (per användarsession i Blazor Server)
// När någon frågar efter ITodoService, ge dem en TodoService
builder.Services.AddScoped<ITodoService, TodoService>();

// ====================
// KONFIGURERA LOGGING
// ====================

// Ta bort alla standard logging providers
builder.Logging.ClearProviders();

// Lägg till Console logging (loggar till Output-fönstret i Visual Studio)
builder.Logging.AddConsole();

// Lägg till Debug logging (loggar till Debug-fönstret)
builder.Logging.AddDebug();

// Bygg applikationen med alla konfigurerade services
var app = builder.Build();

// ====================
// SKAPA/UPPDATERA DATABAS
// ====================

// Skapa ett scope för att få tillgång till services
// using() = Förstör scope:t automatiskt när vi är klara
using (var scope = app.Services.CreateScope())
{
    // Hämta TodoDbContext från DI-systemet
    var db = scope.ServiceProvider.GetRequiredService<TodoDbContext>();

    // EnsureCreated skapar databasen om den inte finns
    // Om databasen redan finns, gör den ingenting
    // Detta är enklare än Migrations för en liten app som denna
    db.Database.EnsureCreated();
}

// ====================
// KONFIGURERA HTTP REQUEST PIPELINE
// ====================
// Pipeline = kedja av komponenter som hanterar varje HTTP-request

// Om vi INTE är i development-läge (dvs vi kör i produktion)
if (!app.Environment.IsDevelopment())
{
    // Använd en error handler-sida
    app.UseExceptionHandler("/Error");

    // Använd HSTS (HTTP Strict Transport Security) för säkerhet
    app.UseHsts();
}

// Omdirigera HTTP till HTTPS (säkerhet)
app.UseHttpsRedirection();

// Tillåt statiska filer (CSS, JS, bilder från wwwroot)
app.UseStaticFiles();

// Aktivera anti-forgery middleware (skydd mot CSRF-attacker)
app.UseAntiforgery();

// Mappa Razor Components och aktivera interaktivitet
app.MapRazorComponents<App>()
    // Lägg till Server interaktivity för komponenter
    .AddInteractiveServerRenderMode();

// Starta applikationen och lyssna på requests
// Öppnar en webbläsare automatiskt och visar vår app
app.Run();