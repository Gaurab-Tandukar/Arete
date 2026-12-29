using Arete.Models;

namespace Arete.Services;

public class StudentService
{
    private const int BaseStudentId = 2026001;

    private readonly List<StudentModel> studentList = new List<StudentModel>();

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