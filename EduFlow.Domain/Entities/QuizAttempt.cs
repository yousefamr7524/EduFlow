using EduFlow.Domain.Common;
using EduFlow.Domain.Entities;
using System.ComponentModel.DataAnnotations;

public class QuizAttempt : AuditableEntity
{
    public int QuizId { get; set; }
    public Quiz Quiz { get; set; }

    public string StudentId { get; set; }
    public ApplicationUser Student { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public bool IsSubmitted { get; set; }

    public double Score { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; }

    public ICollection<StudentAnswer> Answers { get; set; }
}