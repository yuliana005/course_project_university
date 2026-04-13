namespace University.Models.Entities;

public class StudentGroup
{
    public int GroupId { get; set; }          
    public string NameGroup { get; set; } = string.Empty;
    public string Speciality { get; set; } = string.Empty;
    public string CodeSpeciality { get; set; } = string.Empty;
    public int Course { get; set; }
}