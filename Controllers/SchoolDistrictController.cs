using A4SnowDayPredictor_Cutright.Data;
using A4SnowDayPredictor_Cutright.Models;
using Microsoft.AspNetCore.Mvc;

namespace A4SnowDayPredictor_Cutright.Controllers
{
    public class SchoolDistrictController : Controller
    {
        private readonly SchoolDistrictDbContext _context;

        public SchoolDistrictController(SchoolDistrictDbContext context)
        {
            _context = context;
        }
        public IActionResult Index(string? searchTerm, string? city, string? state)
        {
            var schoolDistricts = _context.SchoolDistricts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                schoolDistricts = schoolDistricts.Where(d => d.Name.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                schoolDistricts = schoolDistricts.Where(d => d.City.Contains(city));
            }

            if (!string.IsNullOrWhiteSpace(state))
            {
                schoolDistricts = schoolDistricts.Where(d => d.State.Contains(state));
            }

            ViewData["searchTerm"] = searchTerm;
            ViewData["city"] = city;
            ViewData["state"] = state;

            return View(schoolDistricts.ToList());
        }
        // GET: SchoolDistrict/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: SchoolDistrict/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SchoolDistrict schoolDistrict)
        {
            if (ModelState.IsValid)
            {
                _context.SchoolDistricts.Add(schoolDistrict);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(schoolDistrict);


        }

            [HttpGet]
            public IActionResult Edit(int id)
            {
                // Retrieve the school district the user wants to update
                var retrievedDistrict = _context.SchoolDistricts.Find(id);

                return View(retrievedDistrict);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Edit(int id, [Bind("SchoolDistrictId,Name,City,State,NormalStartTime")] SchoolDistrict updateDistrict)
            {
                if (id != updateDistrict.SchoolDistrictId)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    // Update the school district in the database
                    _context.SchoolDistricts.Update(updateDistrict);
                    _context.SaveChanges();
                }

                // Redirect to the school district list
                return RedirectToAction("Index");
            }
        // GET: SchoolDistrict/Delete
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var retrievedDistrict = _context.SchoolDistricts.Find(id);

            if (retrievedDistrict == null)
            {
                return NotFound();
            }

            return View(retrievedDistrict);
        }

        // POST: SchoolDistrict/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePost(int id)
        {
            var retrievedDistrict = _context.SchoolDistricts.Find(id);

            if (retrievedDistrict == null)
            {
                return NotFound();
            }

            // Remove the school district from the database
            _context.SchoolDistricts.Remove(retrievedDistrict);
            _context.SaveChanges();

            // Redirect to the school district list
            return RedirectToAction("Index");
        }

    }
    }

