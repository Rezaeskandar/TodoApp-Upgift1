using System.ComponentModel.DataAnnotations;

namespace TodoApp.Data
{
    /// <summary>
    /// Representerar en enskild todo-uppgift i systemet.
    /// Denna klass används både som databasmodell och som affärsobjekt.
    /// </summary>
    public class Todo
    {
        /// <summary>
        /// Primärnyckel - Unikt ID för varje todo.
        /// Genereras automatiskt av databasen när en ny todo skapas.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Titeln/beskrivningen av todo-uppgiften.
        /// [Required] = Måste alltid ha ett värde, får inte vara null.
        /// [MaxLength(200)] = Kan max vara 200 tecken lång.
        /// </summary>
        [Required(ErrorMessage = "Titel är obligatorisk")]
        [MaxLength(200, ErrorMessage = "Titel kan inte vara längre än 200 tecken")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Anger om uppgiften är slutförd eller inte.
        /// true = klar, false = inte klar.
        /// Standard är false (inte klar) när en ny todo skapas.
        /// </summary>
        public bool IsCompleted { get; set; }

        /// <summary>
        /// Tidpunkt när todo-uppgiften skapades.
        /// [Required] = Måste alltid ha ett värde.
        /// Sätts automatiskt till nuvarande tid när objektet skapas.
        /// </summary>
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Tidpunkt när uppgiften markerades som klar.
        /// null = uppgiften är inte klar ännu.
        /// Får ett värde när användaren markerar uppgiften som slutförd.
        /// </summary>
        public DateTime? CompletedAt { get; set; }
    }
}