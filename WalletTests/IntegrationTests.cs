using Microsoft.Extensions.Logging;
using Moq;
using Models;
using Transactions;
using Xunit;

namespace WalletTests.Integration
{
    public class IntegrationTests
    {
        private readonly Mock<ILogger<Wallet>> _mockWalletLogger;
        private readonly Mock<ILogger<TransactionParser>> _mockParserLogger;
        private readonly HashSet<string> _supportedAssets;

        public IntegrationTests()
        {
            _mockWalletLogger = new Mock<ILogger<Wallet>>();
            _mockParserLogger = new Mock<ILogger<TransactionParser>>();
            _supportedAssets = new HashSet<string> { "BTC", "ETH", "USD" };
        }

        [Fact]
        public void EndToEnd_ProcessTransactionList_CorrectFinalBalance()
        {
            // Arrange
            var wallet = new Wallet(_supportedAssets, _mockWalletLogger.Object);
            var parser = new TransactionParser(_supportedAssets, _mockParserLogger.Object);
            
            var transactions = new[]
            {
                "DEPOSIT BTC 1.5",
                "DEPOSIT USD 1000",
                "WITHDRAW USD 300",
                "WITHDRAW BTC 2.0",
                "DEPOSIT ETH 5.0",
                "WITHDRAW BTC 0.5"
            };

            // Act
            foreach (var transactionInput in transactions)
            {
                var transaction = parser.Parse(transactionInput);
                ProcessTransaction(wallet, transaction);
            }

            // Assert
            Assert.Equal(1.0m, GetBalance(wallet, "BTC"));
            Assert.Equal(5.0m, GetBalance(wallet, "ETH"));
            Assert.Equal(700m, GetBalance(wallet, "USD"));
        }

        private void ProcessTransaction(Wallet wallet, Transaction transaction)
        {
            switch (transaction.type)
            {
                case TransactionType.DEPOSIT:
                    wallet.Deposit((transaction.coin, transaction.value));
                    break;
                case TransactionType.WITHDRAW:
                    wallet.Withdraw((transaction.coin, transaction.value));
                    break;
            }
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