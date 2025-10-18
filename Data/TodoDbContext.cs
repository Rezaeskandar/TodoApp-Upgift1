using Microsoft.EntityFrameworkCore;

namespace TodoApp.Data
{
    /// <summary>
    /// TodoDbContext är "bryggan" mellan vår applikation och SQLite-databasen.
    /// Den hanterar all kommunikation med databasen - läsa, skriva, uppdatera, ta bort.
    /// </summary>
    public class TodoDbContext : DbContext
    {
        /// <summary>
        /// DbSet representerar en tabell i databasen.
        /// Todos = tabellen som innehåller alla todo-uppgifter.
        /// Vi kan använda denna för att hämta, lägga till, uppdatera eller ta bort todos.
        /// </summary>
        public DbSet<Todo> Todos { get; set; }

        /// <summary>
        /// Konstruktor som tar emot konfiguration för hur databasen ska anslutas.
        /// options innehåller information som vilken databas (SQLite) och var filen ligger.
        /// </summary>
        /// <param name="options">Konfiguration för databas-anslutningen</param>
        public TodoDbContext(DbContextOptions<TodoDbContext> options)
            : base(options) // Skickar vidare options till basklassen DbContext
        {
        }

        /// <summary>
        /// OnModelCreating anropas när databasen skapas.
        /// Här definierar vi regler och struktur för våra databastabeller.
        /// </summary>
        /// <param name="modelBuilder">Används för att konfigurera databasmodellen</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Konfigurera Todo-tabellen
            modelBuilder.Entity<Todo>(entity =>
            {
                // Definiera Id som primärnyckel (unikt ID för varje rad)
                entity.HasKey(e => e.Id);

                // Title måste finnas (NOT NULL) och max 200 tecken
                entity.Property(e => e.Title)
                    .IsRequired()           // Får inte vara null
                    .HasMaxLength(200);     // Max 200 tecken

                // IsCompleted måste finnas
                entity.Property(e => e.IsCompleted)
                    .IsRequired();

                // CreatedAt måste finnas
                entity.Property(e => e.CreatedAt)
                    .IsRequired();

                // Skapa ett index på IsCompleted-kolumnen
                // Index gör sökningar snabbare när vi vill hitta alla "ej klara" eller "klara" todos
                entity.HasIndex(e => e.IsCompleted);

                // Skapa ett index på CreatedAt-kolumnen
                // Gör det snabbare att sortera todos efter datum
                entity.HasIndex(e => e.CreatedAt);
            });
        }
    }
}