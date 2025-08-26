using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SamplePrj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("MasterController is working!");
        }
    }
}
