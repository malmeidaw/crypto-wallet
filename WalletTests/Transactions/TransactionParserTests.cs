using Microsoft.Extensions.Logging;
using Moq;
using Transactions;
using Xunit;

namespace WalletTests.Transactions
{
    public class TransactionParserTests
    {
        private readonly Mock<ILogger<TransactionParser>> _mockLogger;
        private readonly HashSet<string> _supportedAssets;

        public TransactionParserTests()
        {
            _mockLogger = new Mock<ILogger<TransactionParser>>();
            _supportedAssets = new HashSet<string> { "BTC", "ETH", "USD" };
        }

        [Theory]
        [InlineData("DEPOSIT BTC 1.58", TransactionType.DEPOSIT, "BTC", 1.58)]
        [InlineData("WITHDRAW ETH 4.32", TransactionType.WITHDRAW, "ETH", 4.32)]
        [InlineData("deposit usd 100.57", TransactionType.DEPOSIT, "USD", 100.57)]
        public void Parse_ValidInput_ReturnsCorrectTransaction(string input, TransactionType expectedType, string expectedAsset, decimal expectedAmount)
        {
            // Arrange
            var parser = new TransactionParser(_supportedAssets, _mockLogger.Object);

            // Act
            var transaction = parser.Parse(input);

            // Assert
            Assert.Equal(expectedType, transaction.type);
            Assert.Equal(expectedAsset, transaction.coin);
            Assert.Equal(expectedAmount, transaction.value);
        }

        [Theory]
        [InlineData("")]
        [InlineData("DEPOSIT")]
        [InlineData("DEPOSIT BTC")]
        [InlineData("DEPOSIT BTC 1.45 somethinElse")]
        public void Parse_InvalidNumberOfParts_ThrowsArgumentException(string input)
        {
            // Arrange
            var parser = new TransactionParser(_supportedAssets, _mockLogger.Object);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => parser.Parse(input));
        }
    }
}