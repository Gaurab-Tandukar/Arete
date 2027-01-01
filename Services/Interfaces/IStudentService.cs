using Arete.Models;

namespace Arete.Services.Interfaces
{
    public interface IStudentService
    {
        int GetNextStudentId();

        List<StudentModel> GetStudents();

        void AddStudent(StudentModel student);

        void RemoveStudent(int id);

        void UpdateStudent(int id, StudentModel updatedStudent);

        StudentModel? SearchStudent(int id);
    }
}