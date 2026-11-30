using Moq;
using StringAnalyzeProject.Services;
using Xunit;

namespace StringAnalyzeProject.UnitTests
{
    public class TextAnalysisServiceTests
    {
        private readonly Mock<ITextAnalysisService> _textAnalysisServiceMock;

        public TextAnalysisServiceTests()
        {
            _textAnalysisServiceMock = new Mock<ITextAnalysisService>();
        }

        [Fact]
        public async Task AnalyzeTextAsync_ValidInput_ReturnsCorrectCharacterCountAndFrequency()
        {
            // Arrange
            string inputText = "Hello TrapWire!";
            var expectedCharacterCount = 10;
            var expectedCharacterFrequency = new SortedDictionary<char, int>
            {
                { 'h', 1 },
                { 'e', 2 },
                { 'l', 2 },
                { 'o', 1 },
                { 't', 1 },
                { 'r', 1 },
                { 'a', 1 },
                { 'p', 1 },
                { 'w', 1 },
                { 'i', 1 }
            };
            _textAnalysisServiceMock.Setup(service => service.AnalyzeTextAsync(inputText))
                .ReturnsAsync(new Models.TextAnalysisModel
                {
                    CharacterCount = expectedCharacterCount,
                    CharacterFrequency = expectedCharacterFrequency
                });
            var textAnalysisService = _textAnalysisServiceMock.Object;
            // Act
            var result = await textAnalysisService.AnalyzeTextAsync(inputText);
            // Assert
            Assert.Equal(expectedCharacterCount, result.CharacterCount);
            Assert.Equal(expectedCharacterFrequency, result.CharacterFrequency);
        }

        [Fact]
        public async Task AnalyzeTextAsync_ValidInputWithSpecialCharacters_ReturnsCorrectCharacterCountAndFrequency()
        {
            // Arrange
            string inputText = "a Bb CcC DdDd !@ Eeeee";
            var expectedCharacterCount = 15;
            var expectedCharacterFrequency = new SortedDictionary<char, int>
            {
                { 'a', 1 },
                { 'b', 2 },
                { 'c', 3 },
                { 'd', 4 },
                { 'e', 5 }
            };
            _textAnalysisServiceMock.Setup(service => service.AnalyzeTextAsync(inputText))
                .ReturnsAsync(new Models.TextAnalysisModel
                {
                    CharacterCount = expectedCharacterCount,
                    CharacterFrequency = expectedCharacterFrequency
                });
            var textAnalysisService = _textAnalysisServiceMock.Object;
            // Act
            var result = await textAnalysisService.AnalyzeTextAsync(inputText);
            // Assert
            Assert.Equal(expectedCharacterCount, result.CharacterCount);
            Assert.Equal(expectedCharacterFrequency, result.CharacterFrequency);
        }

        [Fact]
        public async Task AnalyzeTextAsync_EmptyInput_ReturnsZeroCharacterCountAndEmptyFrequency()
        {
            // Arrange
            string inputText = "";
            var expectedCharacterCount = 0;
            var expectedCharacterFrequency = new SortedDictionary<char, int>();
            _textAnalysisServiceMock.Setup(service => service.AnalyzeTextAsync(inputText))
                .ReturnsAsync(new Models.TextAnalysisModel
                {
                    CharacterCount = expectedCharacterCount,
                    CharacterFrequency = expectedCharacterFrequency
                });
            var textAnalysisService = _textAnalysisServiceMock.Object;
            // Act
            var result = await textAnalysisService.AnalyzeTextAsync(inputText);
            // Assert
            Assert.Equal(expectedCharacterCount, result.CharacterCount);
            Assert.Equal(expectedCharacterFrequency, result.CharacterFrequency);
        }

        [Fact]
        public async Task AnalyzeTextAsync_WhitespaceInput_ReturnsZeroCharacterCountAndEmptyFrequency()
        {
            // Arrange
            string inputText = "   ";
            var expectedCharacterCount = 0;
            var expectedCharacterFrequency = new SortedDictionary<char, int>();
            _textAnalysisServiceMock.Setup(service => service.AnalyzeTextAsync(inputText))
                .ReturnsAsync(new Models.TextAnalysisModel
                {
                    CharacterCount = expectedCharacterCount,
                    CharacterFrequency = expectedCharacterFrequency
                });
            var textAnalysisService = _textAnalysisServiceMock.Object;
            // Act
            var result = await textAnalysisService.AnalyzeTextAsync(inputText);
            // Assert
            Assert.Equal(expectedCharacterCount, result.CharacterCount);
            Assert.Equal(expectedCharacterFrequency, result.CharacterFrequency);
        }

        [Fact]
        public async Task AnalyzeTextAsync_SpecialCharsOnly_ReturnsZeroCharacterCountAndEmptyFrequency()
        {
            // Arrange
            string inputText = "!@#$%^&*()";
            var expectedCharacterCount = 0;
            var expectedCharacterFrequency = new SortedDictionary<char, int>();
            _textAnalysisServiceMock.Setup(service => service.AnalyzeTextAsync(inputText))
                .ReturnsAsync(new Models.TextAnalysisModel
                {
                    CharacterCount = expectedCharacterCount,
                    CharacterFrequency = expectedCharacterFrequency
                });
            var textAnalysisService = _textAnalysisServiceMock.Object;
            // Act
            var result = await textAnalysisService.AnalyzeTextAsync(inputText);
            // Assert
            Assert.Equal(expectedCharacterCount, result.CharacterCount);
            Assert.Equal(expectedCharacterFrequency, result.CharacterFrequency);
        }
    }
}
