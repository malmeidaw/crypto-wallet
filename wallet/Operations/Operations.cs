using Microsoft.Extensions.Logging;
using Wallets;
using System.Reflection;
using System.Security.Permissions;

namespace Operations;

[AttributeUsage(AttributeTargets.Method)]
public class OperationAttribute : Attribute {}
public interface IOperation
{
    public void Withdraw(Wallet wallet, (string coin, decimal value) withdrawn);
    public void Deposit(Wallet wallet, (string coin, decimal value) deposit);
}

public class Operation : IOperation
{
    private readonly ILogger<IOperation> _logger;
    public Operation(ILogger<Operation> logger)
    {
        _logger = logger;
    }
    public bool CallOperation(string operationName, params object[] args)
    {
        var method = this.GetType()
                    .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase )
                    .FirstOrDefault(m => 
                        m.Name.Equals(operationName, StringComparison.OrdinalIgnoreCase) && 
                        m.GetCustomAttribute<OperationAttribute>() != null);

        if(method == null) return false;
        else
        {
            method.Invoke(this, args);
            return true;
        }
    }
    [Operation]
    public void Withdraw(Wallet wallet, (string coin, decimal value) withdrawn)
    {
        try
        {
            if (withdrawn.value < 0)
            {
                _logger.LogWarning($"Passed value is negative. {withdrawn.value}");
                return;
            }
            else if(wallet.balance.TryGetValue(withdrawn.coin, out var currentValue))
            {
                if (currentValue >= withdrawn.value)
                {
                    wallet.balance[withdrawn.coin] -= withdrawn.value;
                }
                else
                {
                    _logger.LogInformation($"Insufficient funds to withdraw {withdrawn.coin}");
                }
            }
            else
            {
                _logger.LogWarning($"Coin {withdrawn.coin} is not present on wallet.");
            }
        }
        catch(Exception ex)
        {
            _logger.LogError($"{ex}");
        }
    }
    [Operation]
    public void Deposit(Wallet wallet, (string coin, decimal value) deposit)
    {
        try
        {
            if (deposit.value < 0)
            {
                _logger.LogWarning($"Passed value is negative. {deposit.value}");
                return;
            }
            else if (wallet.balance.ContainsKey(deposit.coin))
            {
                wallet.balance[deposit.coin] += deposit.value;
            }
            else
            {
                _logger.LogWarning($"Coin {deposit.coin} is not present on wallet.");
            }
        }
        catch(Exception ex)
        {
            _logger.LogError($"{ex}");
        }
    }

    private IEnumerable<string> OperationNames()
    {
        var operationNames = this.GetType().
                                GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                                .Where(m => m.GetCustomAttribute<OperationAttribute>() != null).
                                Select(m => m.Name);
        return operationNames;
    }
    public override string ToString()
    {
        var operationNames = OperationNames();
        return string.Join(" ", operationNames);
    }

    public List<string> OperationNamesList()
    {
        return OperationNames().ToList();
    }

    public HashSet<string> OperationNamesSet()
    {
        return new HashSet<string>(OperationNamesList());
    }
}