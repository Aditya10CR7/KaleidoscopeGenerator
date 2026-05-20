using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KaleidoscopeGenerator.Models;
using KaleidoscopeGenerator.Services;

namespace KaleidoscopeGenerator.Controllers;

public class HomeController : Controller
{
    private readonly KaleidoscopeService _kaleidoscopeService;

    public HomeController(KaleidoscopeService kaleidoscopeService)
    {
        _kaleidoscopeService = kaleidoscopeService;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel 
        { 
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier 
        });
    }

    [HttpPost]
    public async Task<IActionResult> UploadImage(IFormFile imageFile, int segments = 12)
    {
        const long maxFileSize = 5 * 1024 * 1024; // 5 MB
        

        if (imageFile == null || imageFile.Length == 0)
        {
            ModelState.AddModelError("imageFile", "Please upload a valid image file.");
            return View("Index");
        }

        if (imageFile.Length > maxFileSize)
        {
            ModelState.AddModelError("imageFile", "File size must be 5 MB or smaller.");
            return View("Index");
        }

        var allowedContentTypes = new[]
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        if (!allowedContentTypes.Contains(imageFile.ContentType.ToLowerInvariant()))
        {
            ModelState.AddModelError("imageFile", "Only JPG, PNG, and WEBP images are allowed.");
            return View("Index");
        }

        try
        {
            segments = Math.Clamp(segments, 6, 24);

            await using var stream = imageFile.OpenReadStream();

            byte[] processedImage = _kaleidoscopeService.GenerateKaleidoscopeEffect(stream, segments);

            string fileName = $"{Guid.NewGuid():N}.png";

            string generatedFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "generated"
            );

            Directory.CreateDirectory(generatedFolder);

            string filePath = Path.Combine(generatedFolder, fileName);

            await System.IO.File.WriteAllBytesAsync(filePath, processedImage);

            return RedirectToAction("Result", new { fileName });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("imageFile", "An error occurred while processing the image: " + ex.Message);
            return View("Index");
        }
    }

    public IActionResult Result(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return RedirectToAction("Index");
        }

        string filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "generated",
            fileName
        );

        if (!System.IO.File.Exists(filePath))
        {
            return RedirectToAction("Index");
        }

        ViewBag.ImageUrl = Url.Content($"~/generated/{fileName}");
        ViewBag.FileName = fileName;

        return View();
    }

    public IActionResult Download(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return RedirectToAction("Index");
        }

        string filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "generated",
            fileName
        );

        if (!System.IO.File.Exists(filePath))
        {
            return RedirectToAction("Index");
        }

        byte[] imageBytes = System.IO.File.ReadAllBytes(filePath);

        return File(imageBytes, "image/png", "kaleidoscope.png");
    }
}