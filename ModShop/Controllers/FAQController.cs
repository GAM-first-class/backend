using Microsoft.AspNetCore.Mvc;
using ModShop.IServices;
using ModShop.Services;

namespace ModShop.Controllers
{
    [ApiController]
    [Route("FAQService")]
    internal sealed class FAQController : ControllerBase
    {
        private readonly IFAQService fAQService;

        public FAQController(IFAQService fAQService)
        {
            this.fAQService = fAQService; 
        }

        [HttpPost]
        [Route("Create")]
        public IActionResult Create(string question, string answer, bool isactive)
        {
            var category = fAQService.Create(question, answer, isactive);
            return Ok(category);
        }
        [HttpPut]
        [Route("Update")]
        public IActionResult Update(Guid id,string question, string answer, bool isactive)
        {
            fAQService.Update(id, question, answer, isactive);
            return Ok(true);
        }

        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid id)
        {
            fAQService.Delete(id);
            return Ok(true);
        }
        [HttpGet]
        [Route("Get")]
        public IActionResult Get(Guid id)
        {
            var read = fAQService.Get(id);
            return Ok(read);
        }
        [HttpGet]
        [Route("GetAll")]
        public IActionResult GetAll()
        {
            var readall = fAQService.GetAll();
            return Ok(readall);
        }
    }
}
