using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Backend.Models
{
    public interface IIdentifiable
    {
        string? Id { get; set; }
    }

    public class Workspace : IIdentifiable
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public required string Nombre { get; set; }
        public string? Descripcion { get; set; }
    }

    public class Project : IIdentifiable
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public required string Nombre { get; set; }
        
        // Tipo: Microservicio Back, Microservicio Front, Monolito, Base de Datos, etc.
        public required string Tipo { get; set; } 
        
        [BsonRepresentation(BsonType.ObjectId)]
        public required string WorkspaceId { get; set; }
        
        public string? Descripcion { get; set; }
    }

    public class Developer : IIdentifiable
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public required string Nombre { get; set; }
        public required string Email { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CurrentTicketId { get; set; } // ID del ticket que está desarrollando actualmente (puede ser nulo)
    }

    public class FunctionalAnalyst : IIdentifiable
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public required string Nombre { get; set; }
        public required string Email { get; set; }
    }

    public class Ticket : IIdentifiable
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public required string Titulo { get; set; }
        public string? Descripcion { get; set; }
        
        // Tipo: Feature, Bug, Tarea DDBB, Ejecucion SQL, etc.
        public required string Tipo { get; set; } 
        
        // Prioridad: Baja, Media, Alta, Critica
        public required string Prioridad { get; set; } 
        
        // Estado: Backlog, ToDo, InProgress, InReview, Done
        public required string Estado { get; set; } 

        [BsonRepresentation(BsonType.ObjectId)]
        public required string WorkspaceId { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public required string ProjectId { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? DeveloperId { get; set; } // Nullable

        [BsonRepresentation(BsonType.ObjectId)]
        public string? AnalystId { get; set; } // Nullable

        public string? NotasSql { get; set; } // Notas de ejecución SQL o base de datos
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
