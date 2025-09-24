namespace StudentManagementSystem.API.Models.Domain
{
    public class Student
    {
        public Guid StdId { get; set; }

        public required string Name { get; set; }
        public required string FatherName { get; set; }

        public required int RollNo { get; set; }

        public int Class { get; set; }

        public required string Group { get; set; }
    }
}
