using System;
using System.Collections.Generic;

// Entiteti
class Blog
{
    public int Id { get; set; }
    public string Name { get; set; }
}

class Post
{
    public int Id { get; set; }
    public string Title { get; set; }
}

// Repository interfejsi
interface IBlogRepository
{
    void Add(Blog blog);
    void Remove(Blog blog);
    IEnumerable<Blog> GetAll();
}

interface IPostRepository
{
    void Add(Post post);
    void Remove(Post post);
}

// Unit of Work interfejs
interface IUnitOfWork : IDisposable
{
    IBlogRepository Blogs { get; }
    IPostRepository Posts { get; }
    void Commit();
}

// Concrete Repositories
class BlogRepository : IBlogRepository
{
    private readonly List<Blog> _blogs = new List<Blog>();
    public void Add(Blog blog) => _blogs.Add(blog);
    public void Remove(Blog blog) => _blogs.Remove(blog);
    public IEnumerable<Blog> GetAll() => _blogs;
}

class PostRepository : IPostRepository
{
    private readonly List<Post> _posts = new List<Post>();
    public void Add(Post post) => _posts.Add(post);
    public void Remove(Post post) => _posts.Remove(post);
}

// Concrete UnitOfWork
class UnitOfWork : IUnitOfWork
{
    public IBlogRepository Blogs { get; private set; }
    public IPostRepository Posts { get; private set; }

    public UnitOfWork()
    {
        Blogs = new BlogRepository();
        Posts = new PostRepository();
    }

    public void Commit()
    {
        // Ovdje bi išao kod za spremanje u bazu, npr. DbContext.SaveChanges()
        Console.WriteLine("All changes have been committed.");
    }

    public void Dispose()
    {
        // Očistiti resurse ako je potrebno
    }
}

// Klijent
class Program
{
    static void Main()
    {
        using (var uow = new UnitOfWork())
        {
            var blog = new Blog { Id = 1, Name = "My Blog" };
            uow.Blogs.Add(blog);

            var post = new Post { Id = 1, Title = "First Post" };
            uow.Posts.Add(post);

            // Commit svih promena odjednom
            uow.Commit();
        }
    }
}