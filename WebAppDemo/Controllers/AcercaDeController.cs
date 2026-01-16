using Microsoft.AspNetCore.Mvc;

namespace WebAppDemo.Controllers
{
	public class AcercaDeController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}

		public IActionResult Curso()
		{
			return View();
		}
	}
}
