using AlfaChemMVC.Data;
using AlfaChemMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace AlfaChemMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Featured categories on the home page (same 6 as the live site)
            var featured = new[]
            {
                "AAS Standard Solutions", "Allyl Halides", "Acid Halides",
                "Acrylic Monomer", "Carbohydrates", "Conductivity Standards"
            };
            var model = SiteData.Categories.Where(c => featured.Contains(c.Name)).ToList();
            ViewBag.TotalCategories = SiteData.Categories.Count;
            return View(model);
        }

        public IActionResult About() => View();

        public IActionResult Products(string? q, string? group)
        {
            var list = SiteData.Categories.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(q))
                list = list.Where(c => c.Name.Contains(q, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(group))
                list = list.Where(c => c.Group.Equals(group, StringComparison.OrdinalIgnoreCase));

            ViewBag.Query = q;
            ViewBag.Group = group;
            ViewBag.Groups = SiteData.Categories.Select(c => c.Group).Distinct().OrderBy(g => g).ToList();
            ViewBag.Total = SiteData.Categories.Count;
            return View(list.OrderBy(c => c.Name).ToList());
        }

        [Route("Home/ProductDetails/{slug}")]
        public IActionResult ProductDetails(string slug)
        {
            var cat = SiteData.FindBySlug(slug);
            if (cat == null) return NotFound();

            // previous / next category for quick browsing
            var idx = SiteData.Categories.IndexOf(cat);
            ViewBag.Prev = idx > 0 ? SiteData.Categories[idx - 1] : null;
            ViewBag.Next = idx < SiteData.Categories.Count - 1 ? SiteData.Categories[idx + 1] : null;
            return View(cat);
        }

        [HttpGet]
        public IActionResult Contact() => View(new ContactMessage());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactMessage model)
        {
            if (!ModelState.IsValid) return View(model);

            // No database: just show a success message
            TempData["Sent"] = $"Thank you {model.Name}, we received your message and will reply to {model.Email} shortly.";
            return RedirectToAction(nameof(Contact));
        }

        public IActionResult Error() => View();
    }
}
