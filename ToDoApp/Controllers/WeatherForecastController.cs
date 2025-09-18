using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ToDoApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ToDoController : ControllerBase
    {
        private static List<string> tasks = new List<string>();

        [HttpGet]
        public IEnumerable<string> Get() => tasks;

        [HttpPost]
        public IActionResult AddTask([FromBody] string task)
        {
            tasks.Add(task);
            return Ok("Task added!");
        }


    }
}
