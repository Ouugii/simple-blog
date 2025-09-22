using Microsoft.AspNetCore.Mvc;
using dotnetAPIBlog.Models;
using dotnetAPIBlog.Services;
using MongoDB.Bson;

namespace dotnetAPIBlog.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BlogController : ControllerBase
    {
        private readonly BlogService _blogService;
        private readonly IWebHostEnvironment _env;

        public BlogController(BlogService blogService, IWebHostEnvironment env)
        {
            _blogService = blogService;
            _env = env;
        }

        // GET api/blog
        [HttpGet]
        public async Task<ActionResult<List<Blog>>> Get()
        {
            try
            {
                var blogs = await _blogService.GetAsync();
                return Ok(blogs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // GET api/blog/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
               
                if (!ObjectId.TryParse(id, out _))
                {
                    return BadRequest(new { error = "Id không hợp lệ (phải là ObjectId 24 ký tự hex)" });
                }

                var blog = await _blogService.GetAsync(id);
                if (blog == null) return NotFound();

                return Ok(blog);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // POST api/blog
        [HttpPost]
        //basic post
        //public IActionResult Create([FromBody] Blog blog)
        //{
        //    try
        //    {
        //        if (blog == null || string.IsNullOrEmpty(blog.Title))
        //        {
        //            return BadRequest(new { error = "Blog không hợp lệ" });
        //        }

        //        _blogService.Create(blog);
        //        return Ok(blog);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { error = ex.Message });
        //    }
        //}
        public async Task<IActionResult> CreateBlog([FromForm] string title, [FromForm] string content, [FromForm] string author, IFormFile? image)
        {
            string? imagePath = null;

            if (image != null && image.Length > 0)
            {
                // Tạo thư mục data/images nếu chưa có
                var uploadsDir = Path.Combine(_env.ContentRootPath, "data", "images");
                if (!Directory.Exists(uploadsDir))
                {
                    Directory.CreateDirectory(uploadsDir);
                }

                // Tạo tên file duy nhất
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                var filePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                // Lưu đường dẫn tương đối
                imagePath = $"/data/images/{fileName}";
            }

            var blog = new Blog
            {
                Title = title,
                Content = content,
                Author = author,
                ImageUrl = imagePath
            };

            await _blogService.CreateAsync(blog);

            return Ok(blog);
        }
        // PUT api/blog/{id}
        //[HttpPut("{id}")]
        //public async Task<IActionResult>  Update(string id, [FromBody] Blog blogIn)
        //{
        //    try
        //    {
        //        if (!ObjectId.TryParse(id, out _))
        //        {
        //            return BadRequest(new { error = "Id không hợp lệ" });
        //        }

        //        var blog = await _blogService.GetAsync(id);
        //        if (blog == null) return NotFound();

        //        _blogService.UpdateAsync(id, blogIn);
        //        return Ok(blogIn);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { error = ex.Message });
        //    }
        //}

        // PUT api/blog/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            string id,
            [FromForm] string title,
            [FromForm] string content,
            [FromForm] string author,
            IFormFile? image)
        {
            try
            {
                if (!ObjectId.TryParse(id, out _))
                {
                    return BadRequest(new { error = "Id không hợp lệ" });
                }

                var existingBlog = await _blogService.GetAsync(id);
                if (existingBlog == null) return NotFound();

                string? imagePath = existingBlog.ImageUrl;

                // replace image
                if (image != null && image.Length > 0)
                {
                    var uploadsDir = Path.Combine(_env.ContentRootPath, "data", "images");
                    if (!Directory.Exists(uploadsDir))
                    {
                        Directory.CreateDirectory(uploadsDir);
                    }

                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                    var filePath = Path.Combine(uploadsDir, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    imagePath = $"/data/images/{fileName}";
                }

                // create new blog
                var updatedBlog = new Blog
                {
                    Id = id,
                    Title = title,
                    Content = content,
                    Author = author,
                    ImageUrl = imagePath
                };

                await _blogService.UpdateAsync(id, updatedBlog);

                return Ok(updatedBlog);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // DELETE api/blog/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult>  Delete(string id)
        {
            try
            {
                if (!ObjectId.TryParse(id, out _))
                {
                    return BadRequest(new { error = "Id không hợp lệ" });
                }

                var blog = await _blogService.GetAsync(id);
                if (blog == null) return NotFound();

                await _blogService.RemoveAsync(id);
                return Ok(new { message = "Xóa thành công" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
