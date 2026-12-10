using System.ComponentModel.DataAnnotations;

namespace To_do.Models;

public class Task
{
    public Guid Id { get; set; } =  Guid.NewGuid();
    
    [Required]
    [MinLength(1,  ErrorMessage = "Title must be at least 1 character long")]
    [MaxLength(100, ErrorMessage = "Task description cannot exceed 100 characters")]
    public string Title { get; set; }
    
    [Required]
    [MinLength(1,  ErrorMessage = "Description must be at least 1 character long")]
    [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    
    public string Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; } =  DateTime.UtcNow;
}