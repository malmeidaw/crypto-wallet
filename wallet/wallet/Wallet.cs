using System.Text;
using Microsoft.Extensions.Logging;

namespace Models;

[AttributeUsage(AttributeTargets.Method)]
public class OperationAttribute : Attribute {}
public interface IWallet
{
    public void Withdraw((string coin, decimal value) withdrawn);
    public void Deposit((string coin, decimal value) deposit);
}

public class Wallet : IWallet
{
    private Dictionary<string, decimal> balance;
    private readonly ILogger<Wallet> _logger;
    public Wallet(ILogger<Wallet> logger)
    {
        _logger = logger;
        this.balance = new();
    }
    public Wallet(Dictionary<string, decimal> balance, ILogger<Wallet> logger)
    {
        _logger = logger;
        this.balance = new();
        FromDictionary(balance);
    }
    public Wallet(HashSet<string> supportedAssets, ILogger<Wallet> logger)
    {
        _logger = logger;
        this.balance = new();
        foreach(var asset in supportedAssets){
            balance[asset] = 0m;
        }
    }
    public override string ToString()
    {
        StringBuilder ssb = new();
        foreach(var entry in balance)
        {
            ssb.Append($"{entry.Key}: {entry.Value} ");
        }
        return ssb.ToString();
    }
    private void FromDictionary(Dictionary<string, decimal> balance)
    {
        foreach(var asset in balance)
        {
            if (asset.Value >= 0)
            {
                this.balance[asset.Key] = asset.Value;
            }
            else
            {
                _logger.LogWarning($"Tried to initialize wallet with a negative value: {asset.Value}");
            }
        }
    }
    [Operation]
    public void Withdraw((string coin, decimal value) withdrawn)
    {
        if (withdrawn.value <= 0)
        {
            _logger.LogWarning($"Passed value is negative or zero. {withdrawn.value}");
        }
        else if(this.balance.TryGetValue(withdrawn.coin, out var currentValue))
        {
            if (currentValue >= withdrawn.value)
            {
                this.balance[withdrawn.coin] -= withdrawn.value;
            }
            else
            {
                _logger.LogWarning($"Insufficient funds to withdraw {withdrawn.coin}.");
            }
        }
        else
        {
            _logger.LogWarning($"Coin {withdrawn.coin} is not present on wallet.");
        }
    }
    [Operation]
    public void Deposit((string coin, decimal value) deposit)
    {
        if (deposit.value <= 0)
        {
            _logger.LogWarning($"Passed value is negative or zero. {deposit.value}");
        }
        else if (this.balance.ContainsKey(deposit.coin))
        {
            this.balance[deposit.coin] += deposit.value;
        }
        else
        {
            _logger.LogWarning($"Coin {deposit.coin} is not present on wallet.");
        }
    }
}