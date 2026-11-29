namespace StringAnalyzeProject.Models
{
    public class TextAnalysisModel
    {
        public int CharacterCount { get; set; }
        public Dictionary<char, int>? CharacterFrequency { get; set; }
    }
}
