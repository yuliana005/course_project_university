using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Data;
using University.Data;

namespace University.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly PgConnection _pgConnection;

    public ReportsController(PgConnection pgConnection)
    {
        _pgConnection = pgConnection;
    }

    // 1. Экзаменационная ведомость
    [HttpGet("exam-sheet")]
    public async Task<IActionResult> GetExamSheet(string groupName, string disciplineName, int semester)
    {
        var result = new List<object>();
        try 
        {
            await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
            await conn.OpenAsync();

            await using var cmd = new NpgsqlCommand("SELECT * FROM public.get_exam_sheet(@g, @d, @s)", conn);
            cmd.Parameters.AddWithValue("g", groupName);
            cmd.Parameters.AddWithValue("d", disciplineName);
            cmd.Parameters.AddWithValue("s", semester);

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(new { 
                    FullName = reader.GetString(0), 
                    Grade = reader.IsDBNull(1) ? "нет оценки" : reader.GetString(1) 
                });
            }
            return Ok(result);
        }
        catch (PostgresException ex)
        {
            return BadRequest(new { error = ex.MessageText });
        }
    }

    // 2. Учебный план для специальности
    [HttpGet("study-plan")]
    public async Task<IActionResult> GetStudyPlan(string specialityCode, int semester)
    {
        var result = new List<object>();
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT * FROM get_study_plan(@code, @sem)", conn);
        cmd.Parameters.AddWithValue("code", specialityCode);
        cmd.Parameters.AddWithValue("sem", semester);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new { 
                Discipline = reader.GetString(0), 
                ControlType = reader.GetString(1) 
            });
        }
        return Ok(result);
    }

    // 3. Список отличников
    [HttpGet("excellent-students")]
    public async Task<IActionResult> GetHonors()
    {
        var result = new List<object>();
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT * FROM get_excellent_students()", conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new { 
                Id = reader.GetInt32(0), 
                FullName = reader.GetString(1), 
                GroupName = reader.GetString(2) 
            });
        }
        return Ok(result);
    }

    // 4. Список должников
    [HttpGet("students-with-debts")]
    public async Task<IActionResult> GetDebtors()
    {
        var result = new List<object>();
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT * FROM get_students_with_debts()", conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new { 
                Id = reader.GetInt32(0), 
                FullName = reader.GetString(1), 
                GroupName = reader.GetString(2) 
            });
        }
        return Ok(result);
    }

    // 5. Студенты с одной четверкой 
    [HttpGet("one-four-students")]
    public async Task<IActionResult> GetAlmostHonors()
    {
        var result = new List<object>();
        await using var conn = (NpgsqlConnection)_pgConnection.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT * FROM get_students_with_one_four()", conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new { 
                Id = reader.GetInt32(0), 
                FullName = reader.GetString(1), 
                GroupName = reader.GetString(2) 
            });
        }
        return Ok(result);
    }
}