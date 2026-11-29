using Microsoft.AspNetCore.Mvc;
using StringAnalyzeProject.Models;
using StringAnalyzeProject.Services;
using System.Diagnostics;

namespace StringAnalyzeProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITextAnalysisService _textAnalysisService;

        public HomeController(ITextAnalysisService textAnalysisService)
        {
            _textAnalysisService = textAnalysisService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string inputText)
        {
            // Analyze text and return partial view
            var analysisResult = await _textAnalysisService.AnalyzeTextAsync(inputText);

            return PartialView("TextAnalysisPartialView", analysisResult);
        }
    }
}
