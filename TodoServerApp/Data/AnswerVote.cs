namespace TodoServerApp.Data;

public class AnswerVote
{
    public int Id { get; set; }

    public int AnswerId { get; set; }

    public Answer? Answer { get; set; }

    public string UserId { get; set; } = "";

    public ApplicationUser? User { get; set; }

    public int Value { get; set; }
}