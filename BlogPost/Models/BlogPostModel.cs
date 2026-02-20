using System.Data.SqlClient;
namespace BlogPost.Models
{
    public class BlogPostM
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<Comment> Comments { get; set; } = new();
    }

    public class Comment
    {
        public int Id { get; set; }
        public int BlogPostId { get; set; }
        public string Name { get; set; }
        public string Text { get; set; }
        public DateTime CreatedDate { get; set; }
    }


    public class BlogPostModel
    {
        private string _conn;
        public BlogPostModel(string conn)
        {
            _conn = conn;
        }

        public BlogPostM GetPostById(int id)
        {
            using SqlConnection conn = new SqlConnection(_conn);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = "SELECT * FROM BlogPosts WHERE ID = @ID";
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            if(!reader.Read())
            {
                return null;
            }

            return new BlogPostM
            {
                Id = (int)reader["ID"],
                Title = (string)reader["Title"],
                Text = (string)reader["Text"],
                CreatedDate = (DateTime)reader["CreatedDate"],
                Comments = GetCommentsForBlogPost((int)reader["ID"])
            };
        }

        public List<Comment> GetCommentsForBlogPost(int blogPostId)
        {
            using SqlConnection conn = new SqlConnection(_conn);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = "SELECT * FROM Comments WHERE BlogPostId = @BlogPostId ";
            cmd.Parameters.AddWithValue("@BlogPostId", blogPostId);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            List<Comment> comments = new List<Comment>();

            while(reader.Read())
            {
                comments.Add(new Comment
                {
                    Id = (int)reader["Id"],
                    Name = (string)reader["Name"],
                    Text = (string)reader["Text"],
                    CreatedDate = (DateTime)reader["CreatedDate"]
                });
            }
            return comments;
        }

        public List<BlogPostM> GetAllBlogPosts()
        {
            using SqlConnection conn = new SqlConnection(_conn);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = "SELECT * FROM BlogPosts ORDER BY CreatedDate DESC";

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            List<BlogPostM> posts = new();

            while (reader.Read())
            {
                int postId = (int)reader["Id"];

                posts.Add(new BlogPostM
                {
                    Id = postId,
                    Title = (string)reader["Title"],
                    Text = (string)reader["Text"],
                    CreatedDate = (DateTime)reader["CreatedDate"],
                    Comments = GetCommentsForBlogPost(postId)
                });
            }

            return posts;
        }


        public int AddBlogPost(BlogPostM post)
        {
            using SqlConnection conn = new SqlConnection(_conn);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"
        INSERT INTO BlogPosts (Title, Text, CreatedDate)
        VALUES (@Title, @Text, @Date);

        SELECT SCOPE_IDENTITY();
    ";

            cmd.Parameters.AddWithValue("@Title", post.Title);
            cmd.Parameters.AddWithValue("@Text", post.Text);
            cmd.Parameters.AddWithValue("@Date", DateTime.Now);
            conn.Open();

            return (int)(decimal)cmd.ExecuteScalar();
        }

        public void AddComment(Comment comment)
        {
            using SqlConnection conn = new SqlConnection(_conn);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"
        INSERT INTO Comments (BlogPostId, Name, Text, CreatedDate)
        VALUES (@BlogPostId, @Name, @Text, @Date)";

            cmd.Parameters.AddWithValue("@BlogPostId", comment.BlogPostId);
            cmd.Parameters.AddWithValue("@Name", comment.Name);
            cmd.Parameters.AddWithValue("@Text", comment.Text);
            cmd.Parameters.AddWithValue("@Date", DateTime.Now);

            conn.Open();

            cmd.ExecuteNonQuery();
        }


        public List<BlogPostM> GetBlogPostsPaged(int page, int pageSize)
        {
            using SqlConnection conn = new SqlConnection(_conn);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"
        SELECT *
        FROM BlogPosts
        ORDER BY CreatedDate DESC
        OFFSET @Skip ROWS
        FETCH NEXT @Take ROWS ONLY
    ";

            cmd.Parameters.AddWithValue("@Skip", page * pageSize);
            cmd.Parameters.AddWithValue("@Take", pageSize);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            List<BlogPostM> posts = new();

            while (reader.Read())
            {
                posts.Add(new BlogPostM
                {
                    Id = (int)reader["Id"],
                    Title = (string)reader["Title"],
                    Text = (string)reader["Text"],
                    CreatedDate = (DateTime)reader["CreatedDate"]
                });
            }
            return posts;
        }


        public (bool HasNewer, bool HasOlder) GetPageNavigationInfo(int page, int pageSize)
        {
            using SqlConnection conn = new SqlConnection(_conn);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"
        SELECT COUNT(*) 
        FROM BlogPosts
    ";

            conn.Open();
            int totalPosts = (int)cmd.ExecuteScalar();

            bool hasNewer = page > 0;
            bool hasOlder = ((page + 1) * pageSize) < totalPosts;

            return (hasNewer, hasOlder);
        }

    }



    public class BlogPostViewModel
    {
        public BlogPostM BlogPost {  get; set; }
        public List <BlogPostM> PostList { get; set; }

        public string CommenterName { get; set; }

        public int Page { get; set; }

        public bool HasOlder { get; set; }
        public bool HasNewer { get; set; }
    }

}
