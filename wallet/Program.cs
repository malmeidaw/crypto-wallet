using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Transactions;
using System.Text;

internal class Program
{
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();
        var supportedAssets = new HashSet<string>{"BTC", "ETH", "USD"};
        ConfigureServices(services, supportedAssets);
        
        var provider = services.BuildServiceProvider();
        var _programLogger = provider.GetRequiredService<ILogger<Program>>();
        var wallet = provider.GetRequiredService<Wallet>();
        var transactionParser = provider.GetRequiredService<TransactionParser>();

        string supportedAssetsString = string.Join(" ", supportedAssets);

        Console.WriteLine($"Please provide the operation type with the supported assets below:\n{supportedAssetsString.ToString()} ");
        await WalletLoop(wallet, transactionParser, _programLogger);
    }
    private static void ConfigureServices(ServiceCollection services, HashSet<string> supportedAssets)
    {
        services.AddLogging(builder =>
        {
            builder.AddConsole().SetMinimumLevel(LogLevel.Information);
        });

        services.AddSingleton<Wallet>(provider => new Wallet(supportedAssets, provider.GetRequiredService<ILogger<Wallet>>()));
        services.AddSingleton<TransactionParser>(provider => new TransactionParser(supportedAssets, provider.GetRequiredService<ILogger<TransactionParser>>()));
        
    }

    private static async Task WalletLoop(Wallet wallet, TransactionParser parser, ILogger logger)
    {
        while (true)
        {
            try
            {
                var operationAsString = (await Console.In.ReadLineAsync())?.Trim();
                if(operationAsString is null) continue;
                if(operationAsString.Equals("quit", StringComparison.OrdinalIgnoreCase)) break;

                var operation = parser.Parse(operationAsString);
                switch (operation.type)
                {
                    case TransactionType.DEPOSIT:
                        wallet.Deposit((operation.coin, operation.value));
                        break;
                    case TransactionType.WITHDRAW:
                        wallet.Withdraw((operation.coin, operation.value));
                        break;
                }
                Console.WriteLine(wallet);
                Console.WriteLine();
            }
            catch (ArgumentException ex)
            {
                logger.LogWarning($"{ex.Message}");
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                logger.LogError($"{ex.Message}");
                Console.WriteLine();
            }
        }
    }
}

