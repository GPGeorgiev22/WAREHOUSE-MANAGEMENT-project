using WAschool.Models;

namespace WAschool.Interfaces;

public interface ILessonService
{
    Task<List<Lesson>> GetAllAsync();
    Task<Lesson?> GetByIdAsync(int id);
}

