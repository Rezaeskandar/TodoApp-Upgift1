using Microsoft.EntityFrameworkCore;
using TodoApp.Data;

namespace TodoApp.Services
{
    /// <summary>
    /// TodoService är implementationen av ITodoService.
    /// Detta är där den faktiska logiken för att hantera todos finns.
    /// Denna klass kommunicerar med databasen via TodoDbContext.
    /// </summary>
    public class TodoService : ITodoService
    {
        // _context är vår koppling till databasen
        private readonly TodoDbContext _context;

        // _logger används för att logga meddelanden (fel, varningar, info)
        private readonly ILogger<TodoService> _logger;

        /// <summary>
        /// Konstruktor - anropas när en ny TodoService skapas.
        /// Dependency Injection (DI) skickar automatiskt in context och logger.
        /// </summary>
        /// <param name="context">Databas-context för att prata med SQLite</param>
        /// <param name="logger">Logger för att skriva loggmeddelanden</param>
        public TodoService(TodoDbContext context, ILogger<TodoService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Hämtar alla todos från databasen, sorterade så att ej klara kommer först.
        /// </summary>
        public async Task<List<Todo>> GetAllTodosAsync()
        {
            try
            {
                // Hämta alla todos från databasen
                // OrderBy = Sortera först efter IsCompleted (false kommer före true)
                // ThenByDescending = Sedan sortera efter CreatedAt (nyaste först)
                // ToListAsync = Kör frågan och returnera som en lista (asynkront)
                return await _context.Todos
                    .OrderBy(t => t.IsCompleted)           // Ej klara först
                    .ThenByDescending(t => t.CreatedAt)    // Nyaste först
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Om något går fel, logga felet
                _logger.LogError(ex, "Fel vid hämtning av todos");

                // Kasta ett nytt exception med ett användarvänligt meddelande
                throw new ApplicationException("Kunde inte hämta todos", ex);
            }
        }

        /// <summary>
        /// Hämtar en specifik todo baserat på ID.
        /// </summary>
        public async Task<Todo?> GetTodoByIdAsync(int id)
        {
            try
            {
                // FindAsync söker efter en entity baserat på primärnyckeln (Id)
                // Returnerar todo om den finns, annars null
                return await _context.Todos.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fel vid hämtning av todo med id {Id}", id);
                throw new ApplicationException($"Kunde inte hämta todo med id {id}", ex);
            }
        }

        /// <summary>
        /// Skapar en ny todo-uppgift.
        /// </summary>
        public async Task<Todo> CreateTodoAsync(string title)
        {
            // Validering 1: Kolla att title inte är tom eller bara whitespace
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Titel kan inte vara tom", nameof(title));

            // Validering 2: Kolla att title inte är för lång
            if (title.Length > 200)
                throw new ArgumentException("Titel kan inte vara längre än 200 tecken", nameof(title));

            try
            {
                // Skapa ett nytt Todo-objekt
                var todo = new Todo
                {
                    Title = title.Trim(),           // Trim() tar bort mellanslag i början/slutet
                    IsCompleted = false,            // Nya todos är alltid ej klara
                    CreatedAt = DateTime.Now        // Sätt nuvarande tid
                };

                // Lägg till todo:n i context (ännu inte sparat i databasen)
                _context.Todos.Add(todo);

                // SaveChangesAsync sparar alla ändringar till databasen
                // Detta är när Id får sitt värde från databasen
                await _context.SaveChangesAsync();

                // Logga att vi lyckades skapa todo:n
                _logger.LogInformation("Skapade ny todo med id {Id}", todo.Id);

                return todo;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fel vid skapande av todo");
                throw new ApplicationException("Kunde inte skapa todo", ex);
            }
        }

        /// <summary>
        /// Ändrar status på en todo (klar ↔ ej klar).
        /// </summary>
        public async Task<bool> ToggleTodoAsync(int id)
        {
            try
            {
                // Försök hitta todo:n
                var todo = await _context.Todos.FindAsync(id);

                // Om todo:n inte finns, returnera false
                if (todo == null)
                {
                    _logger.LogWarning("Todo med id {Id} hittades inte", id);
                    return false;
                }

                // Byt status (true → false eller false → true)
                todo.IsCompleted = !todo.IsCompleted;

                // Om todo:n markerades som klar, sätt CompletedAt till nu
                // Om den markerades som ej klar, ta bort CompletedAt
                todo.CompletedAt = todo.IsCompleted ? DateTime.Now : null;

                // Spara ändringarna till databasen
                await _context.SaveChangesAsync();

                _logger.LogInformation("Ändrade status för todo {Id} till {Status}", id, todo.IsCompleted);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fel vid ändring av todo status för id {Id}", id);
                throw new ApplicationException($"Kunde inte ändra status för todo med id {id}", ex);
            }
        }

        /// <summary>
        /// Tar bort en todo från databasen.
        /// </summary>
        public async Task<bool> DeleteTodoAsync(int id)
        {
            try
            {
                // Försök hitta todo:n
                var todo = await _context.Todos.FindAsync(id);

                // Om todo:n inte finns, returnera false
                if (todo == null)
                {
                    _logger.LogWarning("Todo med id {Id} hittades inte för borttagning", id);
                    return false;
                }

                // Ta bort todo:n från context
                _context.Todos.Remove(todo);

                // Spara ändringen (todo:n tas nu bort från databasen)
                await _context.SaveChangesAsync();

                _logger.LogInformation("Tog bort todo med id {Id}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fel vid borttagning av todo med id {Id}", id);
                throw new ApplicationException($"Kunde inte ta bort todo med id {id}", ex);
            }
        }
    }
}