using Microsoft.Extensions.Logging;
using Moq;
using Models;
using Xunit;

namespace WalletTests.Models
{
    public class WalletTests
    {
        private readonly Mock<ILogger<Wallet>> _mockLogger;
        private readonly HashSet<string> _supportedAssets;

        public WalletTests()
        {
            _mockLogger = new Mock<ILogger<Wallet>>();
            _supportedAssets = new HashSet<string> { "BTC", "ETH", "USD" };
        }

        [Fact]
        public void Constructor_WithSupportedAssets_InitializesAllBalancesToZero()
        {
            // Act
            var wallet = new Wallet(_supportedAssets, _mockLogger.Object);

            // Assert
            Assert.Equal(0m, GetBalance(wallet, "BTC"));
            Assert.Equal(0m, GetBalance(wallet, "ETH"));
            Assert.Equal(0m, GetBalance(wallet, "USD"));
        }

        [Fact]
        public void Deposit_ValidAmount_IncreasesBalance()
        {
            // Arrange
            var wallet = new Wallet(_supportedAssets, _mockLogger.Object);

            // Act
            wallet.Deposit(("BTC", 1.59m));

            // Assert
            Assert.Equal(1.59m, GetBalance(wallet, "BTC"));
        }

        [Fact]
        public void Withdraw_WithSufficientFunds_DecreasesBalance()
        {
            // Arrange
            var wallet = new Wallet(_supportedAssets, _mockLogger.Object);
            wallet.Deposit(("USD", 47m));

            // Act
            wallet.Withdraw(("USD", 3m));

            // Assert
            Assert.Equal(44m, GetBalance(wallet, "USD"));
        }

        [Fact]
        public void Withdraw_WithInsufficientFunds_BalanceRemainsUnchanged()
        {
            // Arrange
            var wallet = new Wallet(_supportedAssets, _mockLogger.Object);
            wallet.Deposit(("BTC", 1.23m));

            // Act
            wallet.Withdraw(("BTC", 2.46m));

            // Assert
            Assert.Equal(1.23m, GetBalance(wallet, "BTC"));
        }

        private decimal GetBalance(Wallet wallet, string asset)
        {
            var balanceField = typeof(Wallet).GetField("balance", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var balanceDict = (Dictionary<string, decimal>)balanceField.GetValue(wallet);
            
            return balanceDict.ContainsKey(asset) ? balanceDict[asset] : 0m;
        }
    }
}