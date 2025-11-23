using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Operations;

public enum OperationType
{
    DEPOSIT,
    WITHDRAW,
}
public record Operation(OperationType type, string coin, decimal value);
public class OperationParser
{
    private readonly HashSet<string> _supportedAssets;
    private readonly ILogger<OperationParser> _logger;
    public OperationParser(HashSet<string> supportedAssets, ILogger<OperationParser> logger)
    {
        _supportedAssets = supportedAssets;
        _logger = logger;
    }
    public Operation Parse(string input)
    {
        string[] operationAsArray = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (operationAsArray.Length != 3)
        {
            throw new ArgumentException($"Please provide a correct operation, as for example.\nOperation Asset Amount");
        }

        if(!Enum.TryParse<OperationType>(operationAsArray[0], true, out var operationType))
        {
            throw new ArgumentException($"Please provide a valid operation.");
        }

        string coin = operationAsArray[1].ToUpper();
        if (!_supportedAssets.Contains(coin))
        {
            throw new ArgumentException($"Please provide a valid coin.\n{string.Join(", ", _supportedAssets)}");
        }
        if(decimal.TryParse(operationAsArray[2], NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture , out var value))
        {
            if (value <= 0)
            {
                throw new ArgumentException($"Please provide a positive value instead of a negative one.");
            }
        }
        else
        {
            throw new ArgumentException($"Please provide a valid value.");
        }
        return new Operation(operationType, coin, value);
    }
}