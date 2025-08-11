using Microsoft.AspNetCore.Mvc;
using RepositoryPatternEx.Models;
using System.Linq;

namespace RepositoryPatternEx.Controllers
{
	public class HomeController : Controller
	{
		ProductRepo repo;
		public HomeController()
		{
			this.repo = new ProductRepo();
		}

		public IActionResult Index()
		{
			var res = this.repo.GetProducts();
			return View(res.ToList());
		}

		[HttpGet]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Create(Product rec)
		{
			if (ModelState.IsValid)
			{
				this.repo.AddProduct(rec);
				return RedirectToAction("Index");
			}

			return View(rec);
		}
	}
}
