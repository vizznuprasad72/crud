using System.Data;
using crudoperations2._0.Models;
using Microsoft.Data.SqlClient;

namespace crudoperations2._0.Data
{
    public sealed class StudentRepository(string connectionString) : IStudentRepository
    {
        private const string BaseSelectSql = """
            SELECT [Id], [Name], [Age], [Department], [Class]
            FROM dbo.Students
            """;

        public async Task<IReadOnlyList<StudentModel>> GetAllAsync(
            string? searchTerm = null,
            CancellationToken cancellationToken = default)
        {
            var students = new List<StudentModel>();

            await using var connection = new SqlConnection(connectionString);
            await using var command = connection.CreateCommand();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                command.CommandText = $"""
                    {BaseSelectSql}
                    WHERE [Name] LIKE @Pattern ESCAPE '\'
                       OR [Department] LIKE @Pattern ESCAPE '\'
                       OR [Class] LIKE @Pattern ESCAPE '\'
                    ORDER BY [Id] DESC;
                    """;

                var escaped = EscapeLikePattern(searchTerm.Trim());
                command.Parameters.Add("@Pattern", SqlDbType.NVarChar, 205).Value = $"%{escaped}%";
            }
            else
            {
                command.CommandText = $"""
                    {BaseSelectSql}
                    ORDER BY [Id] DESC;
                    """;
            }

            await connection.OpenAsync(cancellationToken);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var idOrdinal = reader.GetOrdinal("Id");
            var nameOrdinal = reader.GetOrdinal("Name");
            var ageOrdinal = reader.GetOrdinal("Age");
            var departmentOrdinal = reader.GetOrdinal("Department");
            var classOrdinal = reader.GetOrdinal("Class");

            while (await reader.ReadAsync(cancellationToken))
            {
                students.Add(MapStudent(reader, idOrdinal, nameOrdinal, ageOrdinal, departmentOrdinal, classOrdinal));
            }

            return students;
        }

        public async Task<StudentModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            await using var connection = new SqlConnection(connectionString);
            await using var command = connection.CreateCommand();
            command.CommandText = $"""
                {BaseSelectSql}
                WHERE [Id] = @Id;
                """;
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await connection.OpenAsync(cancellationToken);
            await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return MapStudent(
                reader,
                reader.GetOrdinal("Id"),
                reader.GetOrdinal("Name"),
                reader.GetOrdinal("Age"),
                reader.GetOrdinal("Department"),
                reader.GetOrdinal("Class"));
        }

        public async Task<int> CreateAsync(StudentModel student, CancellationToken cancellationToken = default)
        {
            await using var connection = new SqlConnection(connectionString);
            await using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO dbo.Students ([Name], [Age], [Department], [Class])
                OUTPUT INSERTED.[Id]
                VALUES (@Name, @Age, @Department, @Class);
                """;

            AddStudentParameters(command, student);

            await connection.OpenAsync(cancellationToken);
            var id = await command.ExecuteScalarAsync(cancellationToken);
            return Convert.ToInt32(id);
        }

        public async Task<bool> UpdateAsync(StudentModel student, CancellationToken cancellationToken = default)
        {
            await using var connection = new SqlConnection(connectionString);
            await using var command = connection.CreateCommand();
            command.CommandText = """
                UPDATE dbo.Students
                SET [Name] = @Name,
                    [Age] = @Age,
                    [Department] = @Department,
                    [Class] = @Class
                WHERE [Id] = @Id;
                """;

            command.Parameters.Add("@Id", SqlDbType.Int).Value = student.Id;
            AddStudentParameters(command, student);

            await connection.OpenAsync(cancellationToken);
            var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            await using var connection = new SqlConnection(connectionString);
            await using var command = connection.CreateCommand();
            command.CommandText = """
                DELETE FROM dbo.Students
                WHERE [Id] = @Id;
                """;
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await connection.OpenAsync(cancellationToken);
            var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
            return rowsAffected > 0;
        }

        private static void AddStudentParameters(SqlCommand command, StudentModel student)
        {
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = student.Name.Trim();
            command.Parameters.Add("@Age", SqlDbType.Int).Value = student.Age ?? 0;
            command.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = student.Department.Trim();
            command.Parameters.Add("@Class", SqlDbType.NVarChar, 100).Value = student.Class.Trim();
        }

        private static StudentModel MapStudent(
            SqlDataReader reader,
            int idOrdinal,
            int nameOrdinal,
            int ageOrdinal,
            int departmentOrdinal,
            int classOrdinal)
        {
            return new StudentModel
            {
                Id = reader.GetInt32(idOrdinal),
                Name = reader.GetString(nameOrdinal),
                Age = reader.GetInt32(ageOrdinal),
                Department = reader.GetString(departmentOrdinal),
                Class = reader.GetString(classOrdinal)
            };
        }

        private static string EscapeLikePattern(string input)
        {
            return input
                .Replace(@"\", @"\\")
                .Replace("%", @"\%")
                .Replace("_", @"\_")
                .Replace("[", @"\[");
        }
    }
}
