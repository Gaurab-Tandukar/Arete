namespace Arete.Models
{
    public class StudentFilterCriteria
    {
        public HashSet<string> SelectedProgrammes { get; } = new();
        public HashSet<string> SelectedSemesters { get; } = new();
        public bool? IsActive { get; set; }   // null = everyone

        public int Count =>
            SelectedProgrammes.Count + SelectedSemesters.Count + (IsActive is null ? 0 : 1);

        public bool Matches(StudentModel s) =>
            (SelectedProgrammes.Count == 0 || SelectedProgrammes.Contains(s.Programme)) &&
            (SelectedSemesters.Count == 0 || SelectedSemesters.Contains(s.Semester)) &&
            (IsActive is null || s.IsActive == IsActive);

        public void Clear()
        {
            SelectedProgrammes.Clear();
            SelectedSemesters.Clear();
            IsActive = null;
        }
    }
}