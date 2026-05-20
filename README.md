# KaleidoscopeGenerator

KaleidoscopeGenerator is an ASP.NET Core MVC web application that allows users to upload an image, generate a kaleidoscope-style radial mirrored effect, preview the result, and download the processed image as a PNG.

The app uses server-side C# image processing with ImageSharp and provides a clean, responsive UI with image preview and segment customization.

## Features

- Upload JPG, PNG, or WEBP images
- Preview the selected image before generating
- Generate a radial kaleidoscope / mandala-style image effect
- Adjust the number of kaleidoscope segments using a slider
- Preview the generated result
- Download the processed image as a PNG
- Server-side image processing with C#
- Clean responsive UI with a creative dark gradient theme
- Basic upload validation for file type and file size

## Tech Stack

- ASP.NET Core MVC
- C#
- Razor Views
- ImageSharp
- HTML
- CSS
- JavaScript
- Bootstrap

ASP.NET Core MVC is used to structure the application with Controllers, Views, and Models. ImageSharp is used for loading, manipulating, and saving uploaded images.

## Project Structure

```text
KaleidoscopeGenerator/
├── Controllers/
│   └── HomeController.cs
├── Models/
│   └── ErrorViewModel.cs
├── Services/
│   └── KaleidoscopeService.cs
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml
│   │   ├── Result.cshtml
│   │   └── Privacy.cshtml
│   └── Shared/
│       ├── _Layout.cshtml
│       └── _ValidationScriptsPartial.cshtml
├── wwwroot/
│   ├── css/
│   │   └── site.css
│   ├── generated/
│   ├── js/
│   └── lib/
├── Program.cs
├── KaleidoscopeGenerator.csproj
├── .gitignore
└── README.md
