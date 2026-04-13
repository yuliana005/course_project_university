namespace University.decktop.Models
{
    public class Student
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public string FullName { get; set; } = "";
        public string Address { get; set; } = "";
        public string Phone { get; set; } = "";
        public DateTime BirthDate { get; set; }
        public string GroupName { get; set; } = "";
    }
}