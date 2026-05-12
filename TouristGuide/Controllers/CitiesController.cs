using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;
using TouristGuide.Models;

namespace TouristGuide.Controllers
{
    public class CitiesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CitiesController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: /Cities или /Cities/Index?searchString=...
        public async Task<IActionResult> Index(string? searchString)
        {
            ViewData["CurrentFilter"] = searchString;

            var cities = _context.Cities.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                cities = cities.Where(c => c.Name.Contains(searchString));
            }

            return View(await cities.ToListAsync());
        }

        // GET: /Cities/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var city = await _context.Cities
                .Include(c => c.Attractions)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (city == null)
                return NotFound();

            return View(city);
        }

        // GET: /Cities/Create
        public IActionResult Create()
        {
            return View(new City());
        }

        // POST: /Cities/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(City city, IFormFile? photo, IFormFile? coatOfArms)
        {
            ValidateImage(photo, "photo");
            ValidateImage(coatOfArms, "coatOfArms");

            if (!ModelState.IsValid)
                return View(city);

            city.PhotoPath = await SaveImageAsync(photo, "cities", "uploads") ?? string.Empty;
            city.CoatOfArmsPath = await SaveImageAsync(coatOfArms, "cities", "uploads") ?? string.Empty;

            _context.Cities.Add(city);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = city.Id });
        }

        // GET: /Cities/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var city = await _context.Cities.FindAsync(id);

            if (city == null)
                return NotFound();

            return View(city);
        }

        // POST: /Cities/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, City city, IFormFile? photo, IFormFile? coatOfArms, bool removePhoto = false, bool removeCoatOfArms = false)
        {
            if (id != city.Id)
                return NotFound();

            ValidateImage(photo, "photo");
            ValidateImage(coatOfArms, "coatOfArms");

            if (!ModelState.IsValid)
                return View(city);

            var existingCity = await _context.Cities.FindAsync(id);

            if (existingCity == null)
                return NotFound();

            existingCity.Name = city.Name;
            existingCity.Region = city.Region;
            existingCity.Population = city.Population;
            existingCity.History = city.History;

            var uploadedPhotoPath = await SaveImageAsync(photo, "cities", "uploads");
            var uploadedCoatOfArmsPath = await SaveImageAsync(coatOfArms, "cities", "uploads");

            if (uploadedPhotoPath != null)
            {
                DeleteLocalUpload(existingCity.PhotoPath, "/images/cities/uploads/");
                existingCity.PhotoPath = uploadedPhotoPath;
            }
            else if (removePhoto)
            {
                DeleteLocalUpload(existingCity.PhotoPath, "/images/cities/uploads/");
                existingCity.PhotoPath = string.Empty;
            }

            if (uploadedCoatOfArmsPath != null)
            {
                DeleteLocalUpload(existingCity.CoatOfArmsPath, "/images/cities/uploads/");
                existingCity.CoatOfArmsPath = uploadedCoatOfArmsPath;
            }
            else if (removeCoatOfArms)
            {
                DeleteLocalUpload(existingCity.CoatOfArmsPath, "/images/cities/uploads/");
                existingCity.CoatOfArmsPath = string.Empty;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = existingCity.Id });
        }

        // GET: /Cities/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var city = await _context.Cities
                .Include(c => c.Attractions)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (city == null)
                return NotFound();

            return View(city);
        }

        // POST: /Cities/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var city = await _context.Cities
                .Include(c => c.Attractions)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (city == null)
                return NotFound();

            foreach (var attraction in city.Attractions)
            {
                DeleteLocalUpload(attraction.PhotoPath, "/images/attractions/uploads/");
            }

            DeleteLocalUpload(city.PhotoPath, "/images/cities/uploads/");
            DeleteLocalUpload(city.CoatOfArmsPath, "/images/cities/uploads/");

            _context.Cities.Remove(city);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task<string?> SaveImageAsync(IFormFile? image, params string[] folders)
        {
            if (image == null || image.Length == 0)
                return null;

            var uploadsPath = Path.Combine(new[] { _environment.WebRootPath, "images" }.Concat(folders).ToArray());
            Directory.CreateDirectory(uploadsPath);

            var extension = Path.GetExtension(image.FileName);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadsPath, fileName);

            await using var stream = System.IO.File.Create(filePath);
            await image.CopyToAsync(stream);

            return $"/images/{string.Join('/', folders)}/{fileName}";
        }

        private void ValidateImage(IFormFile? image, string fieldName)
        {
            if (image != null && image.Length > 0 && !image.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(fieldName, "Загрузите файл изображения.");
            }
        }

        private void DeleteLocalUpload(string? imagePath, string uploadsPrefix)
        {
            if (string.IsNullOrWhiteSpace(imagePath) || !imagePath.StartsWith(uploadsPrefix, StringComparison.OrdinalIgnoreCase))
                return;

            var relativePath = imagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var filePath = Path.Combine(_environment.WebRootPath, relativePath);

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}
