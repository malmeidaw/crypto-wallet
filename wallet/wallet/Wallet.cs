using System.Text;

namespace Wallets;


public class Wallet
{
    public Dictionary<string, decimal> balance;
    Wallet()
    {
        this.balance = new();
    }
    public Wallet(Dictionary<string, decimal> balance)
    {
        this.balance = balance;
    }
    public Wallet(HashSet<string> supportedAssets)
    {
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
    public List<string> WalletAssetsList()
    {
        return new List<string> (balance.Keys);
    }
    public HashSet<string> WalletAssetsSet()
    {
        return new HashSet<string> (balance.Keys);
    }
}