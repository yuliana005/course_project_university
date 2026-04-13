using Microsoft.AspNetCore.Mvc;
using Npgsql;
using University.Data;
using University.Models.Entities;

namespace University.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly PgConnection _pgConnection;

    public StudentsController(PgConnection pgConnection)
    {
        _pgConnection = pgConnection;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = new List<object>();
        using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        // Вызываем твою функцию
        using var cmd = new NpgsqlCommand("SELECT * FROM public.get_all_students()", conn);
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new { 
                Id = reader.GetInt32(0),
                FullName = reader.GetString(2), // Пропускаем group_id (индекс 1)
                Address = reader.IsDBNull(3) ? "" : reader.GetString(3),
                Phone = reader.IsDBNull(4) ? "" : reader.GetString(4),
                GroupName = reader.GetString(6) // Имя группы — это 7-я колонка
            });
        }
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT * FROM public.get_student_by_id(@id)", conn);
        cmd.Parameters.AddWithValue("id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return Ok(new {
                Id = reader.GetInt32(0),
                GroupId = reader.GetInt32(1),
                FullName = reader.GetString(2),
                Address = reader.IsDBNull(3) ? null : reader.GetString(3),
                Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                BirthDate = reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5)
            });
        }
        return NotFound(new { message = "Студент не найден" });
    }
    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Student s)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.add_student(@gid, @name, @addr, @tel, @birth)", conn);
        cmd.Parameters.AddWithValue("gid", s.GroupId);
        cmd.Parameters.AddWithValue("name", s.FullName);
        cmd.Parameters.AddWithValue("addr", (object?)s.Address ?? DBNull.Value);
        cmd.Parameters.AddWithValue("tel", (object?)s.Telephone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("birth", (object?)s.BirthDate ?? DBNull.Value);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Добавлено" });
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Student s)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.update_student(@id, @gid, @name, @addr, @tel, @birth)", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("gid", s.GroupId);
        cmd.Parameters.AddWithValue("name", s.FullName);
        cmd.Parameters.AddWithValue("addr", (object?)s.Address ?? DBNull.Value);
        cmd.Parameters.AddWithValue("tel", (object?)s.Telephone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("birth", (object?)s.BirthDate ?? DBNull.Value);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Данные студента обновлены" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.delete_student(@id)", conn);
        cmd.Parameters.AddWithValue("id", id);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Удалено" });
    }
}