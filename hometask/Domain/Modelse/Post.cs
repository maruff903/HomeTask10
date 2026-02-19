namespace Domain.Modelse;

public class Post
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int VoitAmount { get; set; }
    public DateTime CreatedAt{get;set;}
}
