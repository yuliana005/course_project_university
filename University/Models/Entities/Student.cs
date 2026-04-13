namespace University.Models.Entities;

public class Student
{
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string GroupName { get; set; } = string.Empty;
}