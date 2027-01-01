using Arete.Constants;
using Arete.Data;
using Arete.Models;
using Arete.Services.Interfaces;

namespace Arete.Services.Implementation;

public class StudentService : IStudentService
{
    private const int BaseStudentId = 001;

    //private readonly List<StudentModel> studentList = new List<StudentModel>();
    private readonly List<StudentModel> studentList = StudentSeedData.Create();

    public List<StudentModel> GetStudents() => studentList;

    public void AddStudent(StudentModel student)
    {
        student.StudentID = GetNextStudentId();
        studentList.Add(student);
    }

    public void RemoveStudent(int id) => studentList.RemoveAll(s => s.StudentID == id);

    public void UpdateStudent(int id, StudentModel updatedStudent)
    {
        int index = studentList.FindIndex(s => s.StudentID == id);
        if (index < 0) return;

        updatedStudent.StudentID = id; // keep the original ID
        studentList[index] = updatedStudent;
    }

    public StudentModel? SearchStudent(int id) => studentList.Find(s => s.StudentID == id);

    public int GetNextStudentId() =>
        studentList.Count == 0
            ? BaseStudentId
            : Math.Max(BaseStudentId, studentList.Max(s => s.StudentID) + 1);

    public static string FormatStudentId(int id) => $"STU{id:D3}";
}