using Microsoft.EntityFrameworkCore;
using WAschool.Data;
using WAschool.Interfaces;
using WAschool.Models;

namespace WAschool.Services;

public class LessonService(ApplicationDbContext dbContext) : ILessonService
{
    public async Task<List<Lesson>> GetAllAsync()
    {
        return await dbContext.Lessons
            .AsNoTracking()
            .OrderBy(l => l.Title)
            .ToListAsync();
    }

    public async Task<Lesson?> GetByIdAsync(int id)
    {
        return await dbContext.Lessons
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id);
    }
}

