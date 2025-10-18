# 📝 TodoApp – Enkel Todo-applikation

En minimalistisk och lättanvänd todo-applikation byggd med **Blazor Web App** och **SQLite**.  
Perfekt för privatpersoner och studenter som behöver hålla koll på sina uppgifter.

---

## ✨ Funktioner

- ➕ **Skapa uppgifter** – Lägg till nya todos snabbt och enkelt  
- ✅ **Markera som klar** – Håll koll på vad som är gjort  
- 🗑️ **Ta bort uppgifter** – Rensa bort det du inte behöver längre  
- 💾 **Lokal lagring** – All data sparas lokalt på din dator med SQLite  
- 📱 **Responsiv design** – Fungerar på desktop, surfplatta och mobil  
- ⚡ **Realtidsuppdateringar** – Använder Blazor Server för snabb interaktivitet

---

## 🖼️ Skärmdumpar

┌─────────────────────────────────────┐
│ 📝 Mina Uppgifter │
├─────────────────────────────────────┤
│ [Lägg till en ny uppgift...] [➕] │
├─────────────────────────────────────┤
│ ☐ Handla mat │
│ ☑ Studera till tentan │
│ ☐ Träna på gymmet │
└─────────────────────────────────────┘
⏳ 2 kvar • ✅ 1 klar • 📊 3 totalt


---

## 🏗️ Teknisk Stack

### Frontend
- **Blazor Web App** – Modernt ramverk från Microsoft  
- **Render Mode:** Server (Interactive)  
- **CSS:** Egen styling med responsiv design  

### Backend
- **ASP.NET Core 8.0** – Webbserver och API  
- **Entity Framework Core 8.0** – ORM för databashantering  
- **SQLite** – Lätt och lokal databas  

---

## 🧱 Arkitektur
┌─────────────────────────────────────┐
│ Blazor Components (UI) │
│ (TodoList.razor) │
└──────────────┬──────────────────────┘
│
┌──────────────▼──────────────────────┐
│ Service Layer │
│ (ITodoService / TodoService) │
└──────────────┬──────────────────────┘
│
┌──────────────▼──────────────────────┐
│ Data Access Layer │
│ (TodoDbContext / EF Core) │
└──────────────┬──────────────────────┘
│
┌──────────────▼──────────────────────┐
│ SQLite Database │
│ (todos.db) │
└─────────────────────────────────────┘



---

## 📋 Systemkrav

### Utveckling
- Visual Studio 2022 (v17.8+) **eller** Visual Studio Code  
- .NET 8.0 SDK eller senare  
- Windows 10/11, macOS eller Linux  

### Körning (slutanvändare)
- .NET 8.0 Runtime (installeras automatiskt om den saknas)  
- Webbläsare: Chrome, Firefox, Edge eller Safari  

---

## 🚀 Kom igång

### 1. Klona repositoryt
```bash
git clone https://github.com/dittanvändarnamn/TodoApp.git
cd TodoApp


2. Öppna projektet

Med Visual Studio:

Dubbelklicka på TodoApp.sln

Vänta tills alla dependencies laddats

Med Visual Studio Code:

code .

3. Återställ NuGet-paket
dotnet restore

4. Kör applikationen

I Visual Studio:

Tryck på F5 eller klicka på den gröna "Play"-knappen

I terminalen:

dotnet run


Öppna sedan webbläsaren och gå till:
➡️ https://localhost:5001

(eller den port som visas i terminalen)

5. Navigera till Todo-sidan

Klicka på "Mina Uppgifter" i menyn eller gå direkt till /todos

📦 Dependencies (NuGet-paket)
Paket	Version	Syfte
Microsoft.EntityFrameworkCore.Sqlite	8.0.0+	SQLite-databassupport
Microsoft.EntityFrameworkCore.Design	8.0.0+	Design-time verktyg för EF Core

Dessa installeras automatiskt vid dotnet restore.

📁 Projektstruktur
TodoApp/
├── Components/                # Blazor-komponenter
│   ├── Layout/                # Layout-komponenter (NavMenu, MainLayout)
│   ├── Pages/                 # Sid-komponenter
│   │   └── TodoList.razor     # Huvudsidan för todos
│   └── App.razor              # Root-komponenten
│
├── Data/                      # Datamodeller och DbContext
│   ├── Todo.cs                # Todo-entitet
│   └── TodoDbContext.cs       # EF Core DbContext
│
├── Services/                  # Business logic
│   ├── ITodoService.cs        # Service interface
│   └── TodoService.cs         # Service implementation
│
├── wwwroot/                   # Statiska filer
│   ├── bootstrap/
│   │   ├── app.css
│   │   ├── bootstrap.min.css
│   │   └── todos.css          # Custom todo-styling
│
├── Program.cs                 # Applikationens startpunkt
├── appsettings.json           # Konfiguration
└── TodoApp.csproj             # Projektfil

💾 Databasplats

SQLite-databasen skapas automatiskt vid första körningen och sparas på:

OS	Sökväg
Windows	C:\Users\<användarnamn>\AppData\Local\TodoApp\todos.db
macOS	~/Library/Application Support/TodoApp/todos.db
Linux	~/.local/share/TodoApp/todos.db
🔧 Konfiguration
Ändra databasplats
var dbPath = Path.Combine("DIN_ÖNSKADE_SÖKVÄG", "todos.db");

Ändra port
{
  "Kestrel": {
    "Endpoints": {
      "Http": { "Url": "http://localhost:5000" }
    }
  }
}

🧪 Testning
Manuella tester

Starta applikationen

Navigera till /todos

Testa följande scenarier:

Lägg till en uppgift (via knapp eller Enter)

Markera som klar

Ta bort en uppgift

Testa tom text (ska ge fel)

Testa text >200 tecken (ska ge fel)

Unit tests (framtida utveckling)
dotnet new xunit -n TodoApp.Tests
dotnet add TodoApp.Tests reference TodoApp

🐛 Felsökning
Problem: Applikationen startar inte

Lösning:

Kontrollera att .NET 8.0 SDK är installerat:

dotnet --version


Kör:

dotnet restore


Kontrollera att porten inte används av något annat program.

Problem: Databasfel

Lösning:

Ta bort todos.db och starta om appen

Kontrollera skrivbehörighet

Kolla loggarna i Visual Studio

Problem: CSS fungerar inte

Lösning:

Kontrollera att todos.css finns i wwwroot/bootstrap/

Verifiera att länken finns i App.razor

Gör en hård uppdatering (Ctrl+F5)

Problem: Ändringar visas inte

Lösning:

Stoppa appen (Shift+F5)

Bygg om (Ctrl+Shift+B)

Starta igen (F5)
