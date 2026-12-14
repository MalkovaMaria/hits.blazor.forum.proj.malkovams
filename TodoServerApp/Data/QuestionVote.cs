namespace TodoServerApp.Data;

public class QuestionVote
{
    public int Id { get; set; }

    public int QuestionId { get; set; }

    public Question? Question { get; set; }

    public string UserId { get; set; } = "";

    public ApplicationUser? User { get; set; }

    public int Value { get; set; }
}