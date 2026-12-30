using Arete.Constants;

namespace Arete.Models;

public class StudentModel
{
    public int StudentID { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; } = "";
    public bool IsActive { get; set; }
    public string Programme { get; set; } = "";
    public string Semester { get; set; } = "";
    public string Class { get; set; } = "";
}