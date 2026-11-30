namespace StringAnalyzeProject.Models
{
    public class TextAnalysisModel
    {
        public int CharacterCount { get; set; }
        public SortedDictionary<char, int>?   CharacterFrequency { get; set; }
    }
}
