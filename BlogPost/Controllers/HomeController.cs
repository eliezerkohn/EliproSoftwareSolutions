using BlogPost.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BlogPost.Controllers
{
    public class HomeController : Controller
    {
        private string _connectionString = @"Data Source=.\sqlexpress;Initial Catalog=MyBlogPostDB; Integrated Security=true;";

        public IActionResult Blog(int page = 0)
        {
            int pageSize = 3;

            BlogPostModel bpm = new BlogPostModel(_connectionString);

            List<BlogPostM> posts = bpm.GetBlogPostsPaged(page, pageSize);

            var nav = bpm.GetPageNavigationInfo(page, pageSize);

            BlogPostViewModel vm = new BlogPostViewModel
            {
                PostList = posts,
                Page = page,
                HasOlder = nav.HasOlder,
                HasNewer = nav.HasNewer
            };

            return View(vm);
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Post(int id)
        {
            BlogPostModel bpm = new BlogPostModel(_connectionString);

            var post = bpm.GetPostById(id);

            if (post == null)
            {
                return NotFound();
            }

            var cookies = Request.Cookies["CommenterName"];

            var vm = new BlogPostViewModel();

            vm.BlogPost = post;

            if (cookies != null)
            {
                vm.CommenterName = cookies;
            }

            
            return View(vm);
        }

        public IActionResult NewPost()
        {
            return View(); // Use Views/Blog/NewPost.cshtml
        }


        [HttpPost]
        public IActionResult NewPost(BlogPostM post)
        {
            BlogPostModel bpm = new BlogPostModel(_connectionString);

            int newPostId = bpm.AddBlogPost(post);

            return Redirect($"/home/Post?id={newPostId}");
        }
        [HttpPost]
        public IActionResult Comment(Comment comment)
        {
            BlogPostModel bpm = new BlogPostModel(_connectionString);

            bpm.AddComment(comment);

            string cn = comment.Name;

            Response.Cookies.Append("CommenterName", cn);

            return Redirect($"/home/Post?id={comment.BlogPostId}");
        }
        public ActionResult About(int id)
        {
            return View();
        }

        public ActionResult Contact(int id)
        {
            return View();
        }
    }
}
