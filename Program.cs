using System.Collections.Concurrent;
using System.Text;

namespace StockTrader
{
    public class Program
    {
        private static readonly StockTracker tracker = new();
        private static readonly Random rand = new();
        private static readonly string[] stocks = ["MSFT", "AAPL", "TSLA"];
        private static readonly string[] accounts = ["A1", "A2"];

        public static void Main()
        {
            // Seed with some stocks and accounts
            tracker.OnNewStockPurchase("A1", "MSFT", 5);
            tracker.OnNewStockPurchase("A1", "TSLA", 2);
            tracker.OnNewStockPurchase("A2", "AAPL", 10);

            // Launch multiple threads in parallel
            for (int i = 0; i < 10; i++) Task.Run(UpdatePrices);
            for (int i = 0; i < 10; i++) Task.Run(PurchaseStocks);

            Console.ReadLine(); // keep app running
        }

        private static void UpdatePrices()
        {
            while (true)
            {
                string code = stocks[rand.Next(stocks.Length)];
                decimal price = Math.Round((decimal)(rand.NextDouble() * 1000), 2);

                tracker.OnPriceUpdate(code, price);

                Thread.Sleep(300);
            }
        }

        private static void PurchaseStocks()
        {
            while (true)
            {
                string account = accounts[rand.Next(accounts.Length)];
                string code = stocks[rand.Next(stocks.Length)];
                int volume = rand.Next(1, 5);

                tracker.OnNewStockPurchase(account, code, volume);

                Thread.Sleep(500);
            }
        }
    }

    public class StockTracker
    {
        private ConcurrentDictionary<string, decimal> _stocks = new(); // code, price
        private ConcurrentDictionary<string, Account> _accounts = new(); // code, account

        public void OnPriceUpdate(string code, decimal price)
        {
            _stocks[code] = price;

            foreach (var account in _accounts.Values)
            {
                if (account.Holdings.ContainsKey(code))
                {
                    PrintHoldings(account);
                }
            }
        }

        public void OnNewStockPurchase(string accountId, string code, int volume)
        {
            var account = _accounts.GetOrAdd(accountId, id => new Account(id));
            account.Holdings.AddOrUpdate(code, volume, (_, old) => old + volume);
            PrintHoldings(account);
        }

        private void PrintHoldings(Account account)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Account {account.Id} Holdings:");

            foreach (var kvp in account.Holdings)
            {
                decimal price = _stocks.TryGetValue(kvp.Key, out var p) ? p : 0;
                sb.AppendLine($"  {kvp.Key}: {kvp.Value} @ {price}");
            }

            Console.WriteLine($"Thread Id: {Thread.CurrentThread.ManagedThreadId}");
            Console.WriteLine(sb.ToString());
        }
    }

    public class Account
    {
        public string Id { get; }
        public ConcurrentDictionary<string, int> Holdings { get; } = new();

        public Account(string id) => Id = id;
    }
}