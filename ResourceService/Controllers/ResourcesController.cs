using Microsoft.AspNetCore.Mvc;

namespace ResourceService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResourcesController : ControllerBase
    {
        private static List<Resource> resources = new List<Resource>();

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(resources);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var res = resources.FirstOrDefault(r => r.Id == id);
            if (res == null) return NotFound("Resource not found");

            return Ok(res);
        }

        [HttpPost]
        public IActionResult Create(Resource resource)
        {
            resources.Add(resource);
            return Ok(resource);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Resource updated)
        {
            var res = resources.FirstOrDefault(r => r.Id == id);
            if (res == null) return NotFound("Resource not found");

            res.Name = updated.Name;
            res.Type = updated.Type;
            res.Description = updated.Description;
            res.Price = updated.Price;
            res.Capacity = updated.Capacity;
            res.IsAvailable = updated.IsAvailable;

            return Ok(res);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var res = resources.FirstOrDefault(r => r.Id == id);
            if (res == null) return NotFound("Resource not found");

            resources.Remove(res);
            return Ok("Deleted successfully");
        }
    }

    public class Resource
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public bool IsAvailable { get; set; }
    }
}