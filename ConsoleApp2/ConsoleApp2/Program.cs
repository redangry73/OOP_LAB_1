using System;
using System.Collections.Generic;

class Item
{
    public string name { get; set; }
    public int price { get; set; }
    public int count { get; set; }

    public Item(string n, int p, int c)
    {
        name = n;
        price = p;
        count = c;
    }

    public override string ToString() => $"{name} - {price}руб ({count}шт)";
}

class Coin
{
    public int val { get; }
    public Coin(int v) { val = v; }
}

class Program
{
    static List<Item> goods = new()
    {
        new Item("вода", 25, 5),
        new Item("сок", 40, 3),
        new Item("шоколад", 55, 4)
    };

    static int balance = 0;
    static Dictionary<int,int> sessionCoins = new();
    static Dictionary<int,int> cashBox = new() { {10,6},{5,6},{2,6},{1,10} };
    static int totalMoney = 0;

    static void Main()
    {
        Console.WriteLine("вендинг :)");
        while (true)
        {
            Console.WriteLine("\n1 - товары  2 - монета  3 - купить  4 - отмена  5 - админ  0 - выход");
            Console.Write("> ");
            var cmd = Console.ReadLine();

            switch (cmd)
            {
                case "0":
                    Console.WriteLine("пока");
                    return;
                case "1":
                    ShowGoods();
                    break;
                case "2":
                    InsertCoin();
                    break;
                case "3":
                    BuyStuff();
                    break;
                case "4":
                    Cancel();
                    break;
                case "5":
                    AdminMenu();
                    break;
                default:
                    Console.WriteLine("чего?");
                    break;
            }
        }
    }

    static void ShowGoods()
    {
        Console.WriteLine("\n--- список ---");
        foreach (var g in goods) Console.WriteLine(g);
        Console.WriteLine($"баланс: {balance}р");
    }

    static void InsertCoin()
    {
        Console.Write("монета (1,2,5,10): ");
        if (!int.TryParse(Console.ReadLine(), out int d)) { Console.WriteLine("не число"); return; }
        if (!cashBox.ContainsKey(d)) { Console.WriteLine("нет такого номинала"); return; }

        var c = new Coin(d);
        balance += c.val;

        if (!sessionCoins.ContainsKey(d)) sessionCoins[d] = 0;
        sessionCoins[d]++;

        Console.WriteLine($"внесли {c.val}р, баланс: {balance}р");
    }

    static void BuyStuff()
    {
        ShowGoods();
        Console.Write("что купить: ");
        string? n = Console.ReadLine();

        var item = goods.Find(x => x.name == n);
        if (item == null) { Console.WriteLine("нет такого"); return; }
        if (item.count <= 0) { Console.WriteLine("закончилось"); return; }
        if (balance < item.price) { Console.WriteLine($"нужно {item.price}р, у вас {balance}р"); return; }

        MoveCoinsToCash();

        balance -= item.price;
        item.count--;
        totalMoney += item.price;
        Console.WriteLine($"вы купили {item.name}! осталось денег: {balance}р");

        if (balance > 0)
        {
            if (TryChange(balance, out var change))
            {
                Console.WriteLine("сдача: " + CoinsToStr(change));
                balance = 0;
            }
            else
            {
                Console.WriteLine("не смог выдать сдачу, отмена");
                item.count++;
                totalMoney -= item.price;
                balance += item.price;
            }
        }
        else Console.WriteLine("без сдачи");

        sessionCoins.Clear();
    }

    static void Cancel()
    {
        if (balance == 0) { Console.WriteLine("возврат не нужен"); return; }
        Console.WriteLine($"вернули {balance}р");
        balance = 0;
        sessionCoins.Clear();
    }

    static void AdminMenu()
    {
        Console.Write("пароль: ");
        if (Console.ReadLine() != "0000") { Console.WriteLine("неверно"); return; }

        Console.WriteLine("1 - добавить товар  2 - пополнить  3 - касса  4 - монеты  5 - инкассация");
        var c = Console.ReadLine();

        switch (c)
        {
            case "1":
                Console.Write("название: ");
                string name = Console.ReadLine() ?? "товар";
                Console.Write("цена: ");
                int price = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("кол-во: ");
                int count = int.Parse(Console.ReadLine() ?? "0");
                goods.Add(new Item(name, price, count));
                Console.WriteLine("добавлено");
                break;
            case "2":
                ShowGoods();
                Console.Write("что пополнить: ");
                string nm = Console.ReadLine() ?? "";
                var it = goods.Find(x => x.name == nm);
                if (it == null) { Console.WriteLine("нет такого"); return; }
                Console.Write("сколько добавить: ");
                int add = int.Parse(Console.ReadLine() ?? "0");
                it.count += Math.Max(0, add);
                Console.WriteLine("ок");
                break;
            case "3":
                Console.WriteLine("касса: " + CoinsToStr(cashBox));
                Console.WriteLine("выручка: " + totalMoney + "р");
                break;
            case "4":
                Console.Write("номинал (1/2/5/10): ");
                int d = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("сколько: ");
                int k = int.Parse(Console.ReadLine() ?? "0");
                if (!cashBox.ContainsKey(d)) cashBox[d] = 0;
                cashBox[d] += Math.Max(0, k);
                Console.WriteLine("ок");
                break;
            case "5":
                Console.WriteLine("собрали: " + totalMoney + "р");
                totalMoney = 0;
                break;
            default:
                Console.WriteLine("неизвестная команда");
                break;
        }
    }

    static void MoveCoinsToCash()
    {
        foreach (var kv in sessionCoins)
        {
            if (!cashBox.ContainsKey(kv.Key)) cashBox[kv.Key] = 0;
            cashBox[kv.Key] += kv.Value;
        }
    }

    static bool TryChange(int amount, out Dictionary<int,int> outCoins)
    {
        outCoins = new();
        var temp = new Dictionary<int,int>(cashBox);
        int[] dnom = {10,5,2,1};
        foreach (int d in dnom)
        {
            while (amount >= d && temp[d] > 0)
            {
                amount -= d;
                temp[d]--;
                if (!outCoins.ContainsKey(d)) outCoins[d] = 0;
                outCoins[d]++;
            }
        }
        if (amount == 0)
        {
            foreach (var kv in outCoins) cashBox[kv.Key] -= kv.Value;
            return true;
        }
        outCoins.Clear();
        return false;
    }

    static string CoinsToStr(Dictionary<int,int> d)
    {
        var s = new List<string>();
        foreach (var kv in d) s.Add(kv.Key + "рx" + kv.Value);
        return s.Count == 0 ? "пусто" : string.Join(", ", s);
    }
}
