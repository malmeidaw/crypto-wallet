using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Transactions;

public enum TransactionType
{
    DEPOSIT,
    WITHDRAW,
}
public record Transaction(TransactionType type, string coin, decimal value);
public class TransactionParser
{
    private readonly HashSet<string> _supportedAssets;
    private readonly ILogger<TransactionParser> _logger;
    public TransactionParser(HashSet<string> supportedAssets, ILogger<TransactionParser> logger)
    {
        _supportedAssets = supportedAssets;
        _logger = logger;
    }
    public Transaction Parse(string input)
    {
        string[] transactionsArray = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (transactionsArray.Length != 3)
        {
            throw new ArgumentException($"Please provide a correct operation, as for example.\nDeposit USD 77.7");
        }

        if(!Enum.TryParse<TransactionType>(transactionsArray[0], true, out var transactionType))
        {
            throw new ArgumentException($"Please provide a valid operation.");
        }

        string coin = transactionsArray[1].ToUpper();
        if (!_supportedAssets.Contains(coin))
        {
            throw new ArgumentException($"Please provide a valid coin.\n{string.Join(", ", _supportedAssets)}");
        }
        if(decimal.TryParse(transactionsArray[2], NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture , out var value))
        {
            if (value <= 0)
            {
                throw new ArgumentException($"Please provide a value greater than zero.");
            }
        }
        else
        {
            throw new ArgumentException($"Please provide a valid value.");
        }
        return new Transaction(transactionType, coin, value);
    }
}