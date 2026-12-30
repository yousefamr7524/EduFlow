public class QuizResultDto
{
    public string StudentId { get; set; }
    public string StudentName { get; set; }
    public double Score { get; set; }
    public bool IsSubmitted { get; set; }
    public DateTime SubmittedAt { get; set; }
}