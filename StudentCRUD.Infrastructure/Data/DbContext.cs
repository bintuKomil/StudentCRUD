using StudentCRUD.Domain.Models;

namespace StudentCRUD.Infrastructure.Data;

public class DbContext
{
    public static List<Student> Students { get; set; } = new();
}
