using StringAnalyzeProject.Models;

namespace StringAnalyzeProject.Services
{
    public interface ITextAnalysisService
    {
        public Task<TextAnalysisModel> AnalyzeTextAsync(string inputText);
    }
}
