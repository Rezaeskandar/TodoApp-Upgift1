using TodoApp.Data;

namespace TodoApp.Services
{
    /// <summary>
    /// Interface (kontrakt) som definierar vilka metoder vår todo-service måste ha.
    /// Ett interface är som en "mall" eller "checklista" - det säger VAD som ska göras,
    /// men inte HUR det ska göras (det bestäms i implementationen).
    /// 
    /// Varför använda interface?
    /// - Gör koden lättare att testa (vi kan mocka/simulera servicen)
    /// - Gör det lätt att byta implementation senare om vi vill
    /// - Dependency Injection (DI) i ASP.NET Core fungerar bättre med interfaces
    /// </summary>
    public interface ITodoService
    {
        /// <summary>
        /// Hämtar alla todos från databasen.
        /// Task = Metoden är asynkron (körs i bakgrunden).
        /// List = Returnerar en lista av todos.
        /// </summary>
        /// <returns>En lista med alla todos, sorterade (ej klara först, sedan klara)</returns>
        Task<List<Todo>> GetAllTodosAsync();

        /// <summary>
        /// Hämtar en specifik todo baserat på dess ID.
        /// </summary>
        /// <param name="id">ID:t för todo:n vi vill hämta</param>
        /// <returns>Todo-objektet om det finns, annars null</returns>
        Task<Todo?> GetTodoByIdAsync(int id);

        /// <summary>
        /// Skapar en ny todo-uppgift.
        /// </summary>
        /// <param name="title">Titeln för den nya uppgiften</param>
        /// <returns>Den skapade todo:n med ID från databasen</returns>
        /// <exception cref="ArgumentException">Kastas om title är tom eller för lång</exception>
        Task<Todo> CreateTodoAsync(string title);

        /// <summary>
        /// Ändrar status på en todo (från ej klar → klar, eller tvärtom).
        /// </summary>
        /// <param name="id">ID:t för todo:n som ska ändras</param>
        /// <returns>true om det lyckades, false om todo:n inte hittades</returns>
        Task<bool> ToggleTodoAsync(int id);

        /// <summary>
        /// Tar bort en todo från databasen.
        /// </summary>
        /// <param name="id">ID:t för todo:n som ska tas bort</param>
        /// <returns>true om det lyckades, false om todo:n inte hittades</returns>
        Task<bool> DeleteTodoAsync(int id);
    }
}