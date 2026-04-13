namespace University.Models.Entities;

public class Progress
{
    public int StudentId { get; set; }         
    public int DisciplineId { get; set; }      
    public string? Grade { get; set; }        
    public string ControlType { get; set; } = string.Empty;  
    public string? Status { get; set; }       
    public int Semester { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string DisciplineName { get; set; } = string.Empty;
}