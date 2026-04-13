using Microsoft.AspNetCore.Mvc;
using Npgsql;
using University.Data;
using University.Models.Entities;

namespace University.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DisciplinesController : ControllerBase
{
    private readonly PgConnection _pgConnection;

    public DisciplinesController(PgConnection pgConnection)
    {
        _pgConnection = pgConnection;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = new List<object>();
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT * FROM public.get_all_disciplines()", conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new { Id = reader.GetInt32(0), Name = reader.GetString(1) });
        }
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Discipline d)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.add_discipline(@name)", conn);
        cmd.Parameters.AddWithValue("name", d.NameDiscipline);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Добавлено" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Discipline d)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.update_discipline(@id, @name)", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("name", d.NameDiscipline);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Обновлено" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.delete_discipline(@id)", conn);
        cmd.Parameters.AddWithValue("id", id);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Удалено" });
    }
}