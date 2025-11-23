using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Operations;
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
        var operationParser = provider.GetRequiredService<OperationParser>();

        StringBuilder supportedAssetsString = new();
        foreach(var asset in supportedAssets) supportedAssetsString.Append($"{asset} ");

        Console.WriteLine($"Please provide the operation type with the above supported assets:\n{supportedAssetsString.ToString()} ");
        await WalletLoop(wallet, operationParser, _programLogger);
    }
    private static void ConfigureServices(ServiceCollection services, HashSet<string> supportedAssets)
    {
        services.AddLogging(builder =>
        {
            builder.AddConsole().SetMinimumLevel(LogLevel.Information);
        });

        services.AddSingleton<Wallet>(provider => new Wallet(supportedAssets, provider.GetRequiredService<ILogger<Wallet>>()));
        services.AddSingleton<OperationParser>(provider => new OperationParser(supportedAssets, provider.GetRequiredService<ILogger<OperationParser>>()));
        
    }

    private static async Task WalletLoop(Wallet wallet, OperationParser parser, ILogger logger)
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
                    case OperationType.DEPOSIT:
                        wallet.Deposit((operation.coin, operation.value));
                        break;
                    case OperationType.WITHDRAW:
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

