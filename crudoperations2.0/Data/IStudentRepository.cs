using crudoperations2._0.Models;

namespace crudoperations2._0.Data
{
    public interface IStudentRepository
    {
        Task<IReadOnlyList<StudentModel>> GetAllAsync(string? searchTerm = null, CancellationToken cancellationToken = default);
        Task<StudentModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<int> CreateAsync(StudentModel student, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(StudentModel student, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
