using System;

namespace lesson_24;

public class Post
{
    public int Id { get; set; }
    public string? Tittle { get; set; }
    public string? Description { get; set; }
    public DateTime Created { get; set; }
    public int CategoryId { get; set; }
    static List<Post> posts = [];
    private int v1;
    private string v2;
    private string v3;
    private DateTime now;
    private int v4;

    public Post(int v1, string v2, string v3, DateTime now, int v4)
    {
        this.v1 = v1;
        this.v2 = v2;
        this.v3 = v3;
        this.now = now;
        this.v4 = v4;
    }

    public static void CreatePost(Post post)
    {
        posts.Add(post);
    }
    public static List<Post> GetPost()
    {
        return posts;
    }
    public static Post GetPostById(int Id)
    {
        var a = posts.Find(n => n.Id == Id);
        return a;
    }
    public static Post GetPostByName(string Name)
    {
        var a = posts.Find(m => m.Tittle == Name);
        return a;
    }
    public static List<Post> GetPostsByDate(DateTime date)
    {
        var a = posts.FindAll(n => n.Created == date);
        return a;
    }
    public static List<Post> GetPostsByCategoryId(int Id)
    {
        var a = posts.FindAll(n => n.Id == Id);
        return a;
    }
    public static void DeletePost(int Id)
    {
        var a = posts.Find(n => n.Id == Id);
        posts.Remove(a);
    }
}
