using StringAnalyzeProject.Models;

namespace StringAnalyzeProject.Services
{
    public class TextAnalysisService : ITextAnalysisService
    {
        public async Task<TextAnalysisModel> AnalyzeTextAsync(string inputText)
        {
            List<char> characters = inputText != null ? inputText.ToLower().ToList() : new List<char>();

            Dictionary<char, int>? characterFrequency = characters
                .Where(char.IsLetter)
                .GroupBy(c => c)
                .ToDictionary(g => g.Key, g => g.Count());

            var sortedFrequency = new SortedDictionary<char, int>(characterFrequency);

            var analysisResult = new TextAnalysisModel
            {
                CharacterCount = characterFrequency.Values.Sum(),
                CharacterFrequency = sortedFrequency
            };

            return analysisResult;
        }
    }
}
