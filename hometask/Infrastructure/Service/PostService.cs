using Domain.Modelse;

namespace Infrastructure.Service;

public class PostService
{
    private List<Post> posts = [];

    public List<Post> GetCources()
    {
        return posts;
    }
    public void AddCource(Post post)
    {
        posts.Add(post);
    }
    public void Update(Post post)
    {
        foreach (var item in posts)
        {
            if (item.Id == post.Id)
            {
                item.Title = post.Title;
                item.Description = post.Description;
                item.VoitAmount = post.VoitAmount;
                item.CreatedAt = post.CreatedAt;
                return;

            }
        }

    }
    public void Delete(int id)
    {
        foreach (var item in posts)
        {
            if (item.Id == id)
            {
                posts.Remove(item);
                return;
            }
        }
    }


}


