using Microsoft.AspNetCore.Mvc;
using Npgsql;
using University.Data;
using University.Models.Entities;

namespace University.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudyPlansController : ControllerBase
{
    private readonly PgConnection _pgConnection;

    public StudyPlansController(PgConnection pgConnection)
    {
        _pgConnection = pgConnection;
    }

    // ПОЛУЧИТЬ ВЕСЬ ПЛАН
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = new List<object>();
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT * FROM public.get_all_study_plans()", conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new { 
                Id = reader.GetInt32(0), 
                GroupName = reader.GetString(1), 
                DisciplineName = reader.GetString(2), 
                Semester = reader.GetInt32(3) 
            });
        }
        return Ok(result);
    }

    // СОЗДАТЬ
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StudyPlan sp)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.add_study_plan(@gid, @did, @sem)", conn);
        cmd.Parameters.AddWithValue("gid", sp.GroupId);
        cmd.Parameters.AddWithValue("did", sp.DisciplineId);
        cmd.Parameters.AddWithValue("sem", sp.Semester);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Запись в учебный план добавлена" });
    }

    // ОБНОВИТЬ
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] StudyPlan sp)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.update_study_plan(@id, @gid, @did, @sem)", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("gid", sp.GroupId);
        cmd.Parameters.AddWithValue("did", sp.DisciplineId);
        cmd.Parameters.AddWithValue("sem", sp.Semester);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Запись обновлена" });
    }

    // УДАЛИТЬ
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.delete_study_plan(@id)", conn);
        cmd.Parameters.AddWithValue("id", id);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Запись удалена из плана" });
    }
}