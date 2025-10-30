using DonationWebPortalFresh.Data;
using DonationWebPortalFresh.Models;
using Microsoft.AspNetCore.Mvc;


namespace DonationWebPortalFresh.Controllers
{
    public class DonorsController : Controller
    {
        private readonly DonationDbContext _context;

        public DonorsController(DonationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var donors = _context.Donors.ToList();
            return View(donors);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Donor donor)
        {
            if (ModelState.IsValid)
            {
                _context.Donors.Add(donor);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(donor);
        }
    }
}
