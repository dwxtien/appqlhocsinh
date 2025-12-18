namespace StudentManagementWPF.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Gender { get; set; } // "Male"/"Female"
        public System.DateTime BirthDate { get; set; }
        public int ClassId { get; set; }
        public string Address { get; set; }

        // Property phụ để hiển thị tên lớp
        public string ClassName { get; set; }
    }
}
