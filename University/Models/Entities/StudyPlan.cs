namespace University.Models.Entities;

public class StudyPlan
{
    public int PlanId { get; set; }           
    public int GroupId { get; set; }           
    public int DisciplineId { get; set; }      
    public int Course { get; set; }            
    public int Semester { get; set; }          
    public string ControlType { get; set; } = string.Empty;
    
    public string GroupName { get; set; } = string.Empty;
    public string DisciplineName { get; set; } = string.Empty;
}