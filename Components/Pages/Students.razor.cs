using Arete.Components.Students;
using Arete.Models;
using Arete.Services.Implementation;
using Arete.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Arete.Components.Pages;

public partial class Students
{
    [Inject] private IStudentService Service { get; set; } = default!;

    private readonly (string Key, string Label)[] columns =
    {
        ("student", "STUDENT"),
        ("id", "STUDENT ID"),
        ("programme", "PROGRAMME"),
        ("semester", "SEMESTER")
    };

    private readonly StudentFilterCriteria filters = new();
    private bool isFilterOpen;
    private AddStudentModal? addModal;
    private List<StudentModel> students = new();
    private StudentModel? selectedStudent;
    private StudentModel editForm = new();
    private string editError = "";
    private string editStatus = "";
    private string searchQuery = "";

    private string? openSortColumn;
    private string activeSortColumn = "student";

    private readonly Dictionary<string, string> sortDirections = new()
    {
        ["student"] = "asc",
        ["id"] = "asc",
        ["programme"] = "asc",
        ["semester"] = "asc"
    };

    private int displayPage = 1;

    // Search, then filter, then sort
    private List<StudentModel> FilteredStudents
    {
        get
        {
            var term = searchQuery.Trim();

            bool Has(string value) => value.Contains(term, StringComparison.OrdinalIgnoreCase);

            var matches = students.Where(s =>
                filters.Matches(s) &&
                (Has($"{s.FirstName} {s.LastName}") ||
                 Has(StudentService.FormatStudentId(s.StudentID)) ||
                 Has(s.Programme)));

            Func<StudentModel, object> key = activeSortColumn switch
            {
                "id" => s => s.StudentID,
                "programme" => s => s.Programme,
                "semester" => s => s.Semester,
                _ => s => $"{s.FirstName} {s.LastName}"
            };

            return (sortDirections[activeSortColumn] == "desc"
                    ? matches.OrderByDescending(key)
                    : matches.OrderBy(key))
                .ToList();
        }
    }

    protected override void OnInitialized()
    {
        RefreshStudents();
        var first = FilteredStudents.FirstOrDefault();
        if (first is not null)
        {
            SelectStudent(first);
        }
    }

    private void ToggleFilterMenu()
    {
        isFilterOpen = !isFilterOpen;
        openSortColumn = null;
    }

    private void ResetPage() => displayPage = 1;

    private void RefreshStudents()
    {
        students = Service.GetStudents().ToList();
    }

    private void SelectStudent(StudentModel student)
    {
        selectedStudent = student;
        editForm = CloneStudent(student);
        editError = "";
        editStatus = "";
    }

    private void ToggleActive(StudentModel student)
    {
        var updated = CloneStudent(student);
        updated.IsActive = !student.IsActive;
        Service.UpdateStudent(student.StudentID, updated);
        RefreshStudents();

        if (selectedStudent?.StudentID == student.StudentID)
        {
            selectedStudent = updated;
            editForm.IsActive = updated.IsActive;
        }
    }

    private void SaveEdit()
    {
        if (selectedStudent is null) return;

        editError = "";
        editStatus = "";

        if (string.IsNullOrWhiteSpace(editForm.FirstName) ||
            string.IsNullOrWhiteSpace(editForm.LastName) ||
            string.IsNullOrWhiteSpace(editForm.Email) ||
            string.IsNullOrWhiteSpace(editForm.Programme) ||
            string.IsNullOrWhiteSpace(editForm.Semester))
        {
            editError = "First name, last name, email, programme and semester are required.";
            return;
        }

        var updated = new StudentModel
        {
            StudentID = selectedStudent.StudentID,
            FirstName = editForm.FirstName.Trim(),
            LastName = editForm.LastName.Trim(),
            Email = editForm.Email.Trim(),
            PhoneNumber = editForm.PhoneNumber.Trim(),
            DateOfBirth = selectedStudent.DateOfBirth,
            Address = selectedStudent.Address,
            IsActive = editForm.IsActive,
            Programme = editForm.Programme,
            Semester = editForm.Semester,
            Class = editForm.Class
        };

        Service.UpdateStudent(selectedStudent.StudentID, updated);
        RefreshStudents();
        selectedStudent = updated;
        editForm = CloneStudent(updated);
        editStatus = "Changes saved.";
    }

    private void CancelEdit()
    {
        if (selectedStudent is null) return;
        editForm = CloneStudent(selectedStudent);
        editError = "";
        editStatus = "";
    }

    private void DeleteSelected()
    {
        if (selectedStudent is null) return;

        // Pick the neighbour from the list as it is shown on screen
        int previousIndex = FilteredStudents.FindIndex(s => s.StudentID == selectedStudent.StudentID);
        Service.RemoveStudent(selectedStudent.StudentID);
        RefreshStudents();

        var remaining = FilteredStudents;
        if (remaining.Count == 0)
        {
            selectedStudent = null;
            editForm = new();
            editError = "";
            editStatus = "";
            return;
        }

        SelectStudent(remaining[Math.Clamp(previousIndex, 0, remaining.Count - 1)]);
    }

    private async Task OpenAddModal()
    {
        CloseSortMenu();
        if (addModal is not null)
        {
            await addModal.OpenAsync();
        }
    }

    private void RegisterStudent(StudentModel created)
    {
        Service.AddStudent(created);
        RefreshStudents();
        SelectStudent(created);
    }

    private void ToggleSortMenu(string column)
    {
        isFilterOpen = false;
        openSortColumn = openSortColumn == column ? null : column;
    }

    private void CloseSortMenu()
    {
        openSortColumn = null;
        isFilterOpen = false;
    }

    private void SelectSortDirection(string column, string direction)
    {
        activeSortColumn = column;
        sortDirections[column] = direction;
        openSortColumn = null;
        displayPage = 1;
    }

    private bool IsColumnActive(string column) =>
        openSortColumn == column || activeSortColumn == column;

    private string GetColumnDirection(string column) =>
        sortDirections.TryGetValue(column, out var dir) ? dir : "asc";

    private void HandlePageKeyDown(KeyboardEventArgs e)
    {
        if (e.Key == "Escape") CloseSortMenu();
    }

    private static StudentModel CloneStudent(StudentModel s) => new()
    {
        StudentID = s.StudentID,
        FirstName = s.FirstName,
        LastName = s.LastName,
        Email = s.Email,
        PhoneNumber = s.PhoneNumber,
        DateOfBirth = s.DateOfBirth,
        Address = s.Address,
        IsActive = s.IsActive,
        Programme = s.Programme,
        Semester = s.Semester,
        Class = s.Class
    };
}