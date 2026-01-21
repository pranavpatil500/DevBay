using Assignment.Models;
using DemoMVC.DAL;
using Microsoft.AspNetCore.Mvc;

namespace DemoMVC.Controllers
{
    //public class ProductController : Controller
    //{
    //    private readonly ProductDAL _dal;

    //    public ProductController(IConfiguration configuration)
    //    {
    //        _dal = new ProductDAL(configuration);
    //    }

    //    public IActionResult Index()
    //    {
    //        return View();
    //    }

    //    public JsonResult GetProducts()
    //    {
    //        return Json(_dal.GetAll());
    //    }

    //    [HttpPost]
    //    public JsonResult Insert(Product p)
    //    {
    //        _dal.Insert(p);
    //        return Json("Inserted");
    //    }

    //    [HttpPost]
    //    public JsonResult Update(Product p)
    //    {
    //        _dal.Update(p);
    //        return Json("Updated");
    //    }

    //    [HttpPost]
    //    public JsonResult Delete(int id)
    //    {
    //        _dal.Delete(id);
    //        return Json("Deleted");
    //    }
    //    [HttpGet]
    //    public JsonResult GetProductById(int id)
    //    {
    //        var product = _dal.GetById(id);
    //        return Json(product);
    //    }

    //}


        [ApiController]
        [Route("api/product")]
        public class ProductController : ControllerBase
        {
            private readonly ProductDAL _dal;

            public ProductController(IConfiguration configuration)
            {
                _dal = new ProductDAL(configuration);
            }

            [HttpGet]
            public IActionResult GetProducts()
            {
                return Ok(_dal.GetAll());
            }

            [HttpGet("{id}")]
            public IActionResult GetProductById(int id)
            {
                var product = _dal.GetById(id);
                return Ok(product);
            }
            [HttpPost]
            public IActionResult Insert(Product p)
            {
                _dal.Insert(p);
                return Ok("Inserted");
            }

            [HttpPut]
            public IActionResult Update(Product p)
            {
                _dal.Update(p);
                return Ok("Updated");
            }

            [HttpDelete("{id}")]
            public IActionResult Delete(int id)
            {
                _dal.Delete(id);
                return Ok("Deleted");
            }
        
    }

}
