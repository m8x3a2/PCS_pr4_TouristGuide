using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;
using TouristGuide.Models;

namespace TouristGuide.Controllers
{
    public class AttractionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AttractionsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: /Attractions/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var attraction = await _context.Attractions
                .Include(a => a.City)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (attraction == null)
                return NotFound();

            return View(attraction);
        }

        // GET: /Attractions/Create?cityId=5
        public async Task<IActionResult> Create(int? cityId)
        {
            await LoadCitiesAsync(cityId);

            return View(new Attraction
            {
                CityId = cityId ?? 0
            });
        }

        // POST: /Attractions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Attraction attraction, IFormFile? photo)
        {
            ValidatePhoto(photo);

            if (!await _context.Cities.AnyAsync(c => c.Id == attraction.CityId))
            {
                ModelState.AddModelError(nameof(Attraction.CityId), "Выберите город.");
            }

            if (!ModelState.IsValid)
            {
                await LoadCitiesAsync(attraction.CityId);
                return View(attraction);
            }

            attraction.PhotoPath = await SavePhotoAsync(photo) ?? string.Empty;

            _context.Attractions.Add(attraction);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = attraction.Id });
        }

        // GET: /Attractions/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var attraction = await _context.Attractions.FindAsync(id);

            if (attraction == null)
                return NotFound();

            await LoadCitiesAsync(attraction.CityId);

            return View(attraction);
        }

        // POST: /Attractions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Attraction attraction, IFormFile? photo, bool removePhoto = false)
        {
            if (id != attraction.Id)
                return NotFound();

            ValidatePhoto(photo);

            if (!await _context.Cities.AnyAsync(c => c.Id == attraction.CityId))
            {
                ModelState.AddModelError(nameof(Attraction.CityId), "Выберите город.");
            }

            if (!ModelState.IsValid)
            {
                await LoadCitiesAsync(attraction.CityId);
                return View(attraction);
            }

            var existingAttraction = await _context.Attractions.FindAsync(id);

            if (existingAttraction == null)
                return NotFound();

            existingAttraction.Name = attraction.Name;
            existingAttraction.Description = attraction.Description;
            existingAttraction.History = attraction.History;
            existingAttraction.WorkingHours = attraction.WorkingHours;
            existingAttraction.TicketPrice = attraction.TicketPrice;
            existingAttraction.CityId = attraction.CityId;

            var uploadedPhotoPath = await SavePhotoAsync(photo);

            if (uploadedPhotoPath != null)
            {
                DeleteLocalPhoto(existingAttraction.PhotoPath);
                existingAttraction.PhotoPath = uploadedPhotoPath;
            }
            else if (removePhoto)
            {
                DeleteLocalPhoto(existingAttraction.PhotoPath);
                existingAttraction.PhotoPath = string.Empty;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = existingAttraction.Id });
        }

        // GET: /Attractions/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var attraction = await _context.Attractions
                .Include(a => a.City)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (attraction == null)
                return NotFound();

            return View(attraction);
        }

        // POST: /Attractions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var attraction = await _context.Attractions.FindAsync(id);

            if (attraction == null)
                return NotFound();

            var cityId = attraction.CityId;
            DeleteLocalPhoto(attraction.PhotoPath);
            _context.Attractions.Remove(attraction);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Cities", new { id = cityId });
        }

        private async Task LoadCitiesAsync(int? selectedCityId = null)
        {
            var cities = await _context.Cities
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.CityId = new SelectList(cities, "Id", "Name", selectedCityId);
        }

        private async Task<string?> SavePhotoAsync(IFormFile? photo)
        {
            if (photo == null || photo.Length == 0)
                return null;

            var uploadsPath = Path.Combine(_environment.WebRootPath, "images", "attractions", "uploads");
            Directory.CreateDirectory(uploadsPath);

            var extension = Path.GetExtension(photo.FileName);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadsPath, fileName);

            await using var stream = System.IO.File.Create(filePath);
            await photo.CopyToAsync(stream);

            return $"/images/attractions/uploads/{fileName}";
        }

        private void ValidatePhoto(IFormFile? photo)
        {
            if (photo != null && photo.Length > 0 && !photo.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("photo", "Загрузите файл изображения.");
            }
        }

        private void DeleteLocalPhoto(string? photoPath)
        {
            const string uploadsPrefix = "/images/attractions/uploads/";

            if (string.IsNullOrWhiteSpace(photoPath) || !photoPath.StartsWith(uploadsPrefix, StringComparison.OrdinalIgnoreCase))
                return;

            var fileName = Path.GetFileName(photoPath);
            var filePath = Path.Combine(_environment.WebRootPath, "images", "attractions", "uploads", fileName);

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}
