namespace CollegeApi.Models;

public sealed class GradeCreate
{
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    public int Value { get; set; }
}
