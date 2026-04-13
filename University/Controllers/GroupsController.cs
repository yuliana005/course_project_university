using Microsoft.AspNetCore.Mvc;
using Npgsql;
using University.Data;
using University.Models.Entities;

namespace University.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupsController : ControllerBase
{
    private readonly PgConnection _pgConnection;

    public GroupsController(PgConnection pgConnection)
    {
        _pgConnection = pgConnection;
    }

    // ПОЛУЧИТЬ ВСЕ ГРУППЫ
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = new List<object>();
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT * FROM public.get_all_groups()", conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new { Id = reader.GetInt32(0), Name = reader.GetString(1) });
        }
        return Ok(result);
    }

    // ПОИСК ГРУППЫ ПО ID (вернули по запросу)
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        // Вызов функции поиска по ID
        await using var cmd = new NpgsqlCommand("SELECT * FROM public.get_group_by_id(@id)", conn);
        cmd.Parameters.AddWithValue("id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return Ok(new { 
                Id = reader.GetInt32(0), 
                Name = reader.GetString(1) 
            });
        }
        return NotFound(new { message = "Группа с таким ID не найдена" });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StudentGroup g)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.add_group(@name)", conn);
        cmd.Parameters.AddWithValue("name", g.NameGroup);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Группа создана" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] StudentGroup g)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.update_group(@id, @name)", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("name", g.NameGroup);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Группа обновлена" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT public.delete_group(@id)", conn);
        cmd.Parameters.AddWithValue("id", id);

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { message = "Группа удалена" });
    }
}