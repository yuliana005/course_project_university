using Microsoft.AspNetCore.Mvc;
using Npgsql;
using University.Data;
using University.Models.Entities;

namespace University.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProgressController : ControllerBase
{
    private readonly PgConnection _pgConnection;

    public ProgressController(PgConnection pgConnection)
    {
        _pgConnection = pgConnection;
    }

    // ПОЛУЧИТЬ ВСЕ ЗАПИСИ
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = new List<object>();
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        // Исправляет желтое подчеркивание в Rider
        await using var cmd = new NpgsqlCommand("SELECT * FROM public.get_all_progress()", conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new { 
                Id = reader.GetInt32(0), 
                Student = reader.GetString(1), 
                Discipline = reader.GetString(2), 
                Semester = reader.GetInt32(3), 
                Grade = reader.GetString(4) 
            });
        }
        return Ok(result);
    }

    // ДОБАВИТЬ ОЦЕНКУ
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Progress p)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.add_progress(@sid, @did, @sem, @grade)", conn);
        cmd.Parameters.AddWithValue("sid", p.StudentId);
        cmd.Parameters.AddWithValue("did", p.DisciplineId);
        cmd.Parameters.AddWithValue("sem", p.Semester);
        cmd.Parameters.AddWithValue("grade", p.Grade);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Оценка добавлена через БД" });
    }

    // ОБНОВИТЬ ОЦЕНКУ
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Progress p)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.update_progress(@id, @sid, @did, @sem, @grade)", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("sid", p.StudentId);
        cmd.Parameters.AddWithValue("did", p.DisciplineId);
        cmd.Parameters.AddWithValue("sem", p.Semester);
        cmd.Parameters.AddWithValue("grade", p.Grade);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Данные успеваемости обновлены" });
    }

    // УДАЛИТЬ ЗАПИСЬ
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.delete_progress(@id)", conn);
        cmd.Parameters.AddWithValue("id", id);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Запись удалена" });
    }
}