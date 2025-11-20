using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Wallets;
using Operations;
using System.Globalization;
using System.Text;

internal class Program
{
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();
        services.AddLogging(builder =>
        {
            builder.AddConsole().SetMinimumLevel(LogLevel.Information);
        });
        services.AddTransient<Wallet>();
        services.AddTransient<Operation>();

        var provider = services.BuildServiceProvider();
        var operationLogger = provider.GetRequiredService<ILogger<Operation>>();
        var _programLogger = provider.GetRequiredService<ILogger<Program>>();

        var supportedAssets = new HashSet<string>{"BTC", "ETH", "USD"};
        var _op = new Operation(operationLogger);
        var _wallet = new Wallet(supportedAssets);
        
        StringBuilder supportedAssetsString = new();
        foreach(var asset in supportedAssets) supportedAssetsString.Append($"{asset} ");

        Console.WriteLine($"Please provide the operations with the above supported assets:\n{supportedAssetsString.ToString()} ");
        while (true)
        {
            try
            {
                var operationAsString = await Console.In.ReadLineAsync();
                if(operationAsString is null) break;
                string[] operationAsArray = operationAsString.Split(' ');
                if (operationAsArray.Length != 3)
                {
                    if(_op.OperationNamesList() != null && _wallet.WalletAssetsList() != null)
                    {
                        _programLogger.LogWarning($"Please provide a correct operation, as for example.\n{_op.OperationNamesList()[0]} {_wallet.WalletAssetsList()[0]} 6.0");
                    }
                    else
                    {
                        _programLogger.LogError($"Wallet doesn't accept any operation");
                        break;
                    }
                    continue;
                }

                string operationRaw = operationAsArray[0];
                string operation = char.ToUpper(operationRaw[0]) + operationRaw.Substring(1).ToLower();

                if(!_op.OperationNamesSet().Contains(operation))
                {
                    _programLogger.LogWarning($"Please provide a valid operation.\n{_op}");
                    continue;
                }
                string coin = operationAsArray[1].ToUpper();
                if (!supportedAssets.Contains(coin))
                {
                    _programLogger.LogWarning($"Please provide a valid coin.\n{supportedAssetsString.ToString()}");
                    continue;
                }
                if(decimal.TryParse(operationAsArray[2], NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture , out var value))
                {
                    if (value < 0)
                    {
                        _programLogger.LogWarning($"Please provide a positive value instead of a negative one.");
                        continue;
                    }
                    if(!_op.CallOperation(operation, _wallet, (coin, value)))
                    {
                        _programLogger.LogWarning($"Please provide one of the valid operations.\n{_op}");
                    }
                }
                else
                {
                    _programLogger.LogWarning($"Please provide a valid value.");
                    continue;
                }
                Console.WriteLine(_wallet);
                Console.WriteLine();
            }
            catch(Exception ex)
            {
                _programLogger.LogError($"{ex}");
                Console.WriteLine();
            }
        }
    }
}

