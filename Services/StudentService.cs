using Arete.Constants;
using Arete.Models;

namespace Arete.Services;

public class StudentService
{
    private const int BaseStudentId = 001;

    //private readonly List<StudentModel> studentList = new List<StudentModel>();

    private readonly List<StudentModel> studentList = new List<StudentModel>
    {
        new() { StudentID = 001, FirstName = "Aarav", LastName = "Shrestha", Email = "aarav.shrestha@example.com", PhoneNumber = "9800000001", DateOfBirth = new DateTime(2004, 2, 15), Address = "Baneshwor, Kathmandu", IsActive = true, Programme = Programmes.All[0], Semester = Semesters.All[0], Class = Classes.All[0] },
        new() { StudentID = 002, FirstName = "Sita", LastName = "Gurung", Email = "sita.gurung@example.com", PhoneNumber = "9800000002", DateOfBirth = new DateTime(2004, 4, 3), Address = "Lakeside, Pokhara", IsActive = true, Programme = Programmes.All[1], Semester = Semesters.All[1], Class = Classes.All[1] },
        new() { StudentID = 003, FirstName = "Bibek", LastName = "Thapa", Email = "bibek.thapa@example.com", PhoneNumber = "9800000003", DateOfBirth = new DateTime(2003, 11, 21), Address = "Jawalakhel, Lalitpur", IsActive = true, Programme = Programmes.All[2], Semester = Semesters.All[2], Class = Classes.All[2] },
        new() { StudentID = 004, FirstName = "Anjali", LastName = "Maharjan", Email = "anjali.maharjan@example.com", PhoneNumber = "9800000004", DateOfBirth = new DateTime(2004, 7, 9), Address = "Kirtipur, Kathmandu", IsActive = false, Programme = Programmes.All[3], Semester = Semesters.All[3], Class = Classes.All[3] },
        new() { StudentID = 005, FirstName = "Prakash", LastName = "Adhikari", Email = "prakash.adhikari@example.com", PhoneNumber = "9800000005", DateOfBirth = new DateTime(2003, 8, 30), Address = "Bharatpur, Chitwan", IsActive = true, Programme = Programmes.All[0], Semester = Semesters.All[4], Class = Classes.All[4] },
        new() { StudentID = 006, FirstName = "Srijana", LastName = "Tamang", Email = "srijana.tamang@example.com", PhoneNumber = "9800000006", DateOfBirth = new DateTime(2004, 12, 12), Address = "Boudha, Kathmandu", IsActive = true, Programme = Programmes.All[1], Semester = Semesters.All[5], Class = Classes.All[5] },
        new() { StudentID = 007, FirstName = "Rohan", LastName = "Karki", Email = "rohan.karki@example.com", PhoneNumber = "9800000007", DateOfBirth = new DateTime(2005, 1, 25), Address = "Dharan, Sunsari", IsActive = true, Programme = Programmes.All[2], Semester = Semesters.All[0], Class = Classes.All[6] },
        new() { StudentID = 008, FirstName = "Pratiksha", LastName = "Rai", Email = "pratiksha.rai@example.com", PhoneNumber = "9800000008", DateOfBirth = new DateTime(2004, 5, 17), Address = "Itahari, Sunsari", IsActive = false, Programme = Programmes.All[3], Semester = Semesters.All[1], Class = Classes.All[7] },
        new() { StudentID = 009, FirstName = "Sandesh", LastName = "Poudel", Email = "sandesh.poudel@example.com", PhoneNumber = "9800000009", DateOfBirth = new DateTime(2003, 9, 6), Address = "Butwal, Rupandehi", IsActive = true, Programme = Programmes.All[0], Semester = Semesters.All[2], Class = Classes.All[8] },
        new() { StudentID = 0010, FirstName = "Manisha", LastName = "Bajracharya", Email = "manisha.bajracharya@example.com", PhoneNumber = "9800000010", DateOfBirth = new DateTime(2004, 10, 28), Address = "Suryabinayak, Bhaktapur", IsActive = true, Programme = Programmes.All[1], Semester = Semesters.All[3], Class = Classes.All[9] }
    };

    public List<StudentModel> GetStudents() => studentList;

    public void AddStudent(StudentModel student) => studentList.Add(student);

    public void RemoveStudent(int id) => studentList.RemoveAll(s => s.StudentID == id);

    public void UpdateStudent(int id, StudentModel updatedStudent)
    {
        int index = studentList.FindIndex(s => s.StudentID == id);
        if (index >= 0) studentList[index] = updatedStudent;
    }

    public StudentModel? SearchStudent(int id) => studentList.Find(s => s.StudentID == id);

    public int GetNextStudentId() =>
        studentList.Count == 0
            ? BaseStudentId
            : Math.Max(BaseStudentId, studentList.Max(s => s.StudentID) + 1);

    public static string FormatStudentId(int id) => $"STU{id}";
}