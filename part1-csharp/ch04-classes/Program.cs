// 採点プログラム。演習を解くためにこのファイルを読む必要はありません。
// （`() => ...` はラムダ式と呼ばれ第8章で学びます。そこまで進むと全部読めるようになります）
//
// 使い方:
//   dotnet run            … 練習問題と総合演習をすべて採点
//   dotnet run -- p       … 練習問題をすべて採点（practice も可）
//   dotnet run -- p1      … 第1節の練習問題だけ採点（p1〜p9）
//   dotnet run -- ex      … 総合演習をすべて採点（exercises も可）
//   dotnet run -- ex1     … 演習1だけ採点（ex1〜ex9）

using System;
using System.Collections.Generic;

int passed = 0;
int total = 0;

if (args.Length == 0)
{
    Console.WriteLine("=== 第4章 練習問題の採点 ===");
    Console.WriteLine();
    RunAllPractice();
    int practicePassed = passed;
    int practiceTotal = total;

    Console.WriteLine();
    Console.WriteLine($"練習問題 小計: {practicePassed} / {practiceTotal}");
    Console.WriteLine();

    passed = 0;
    total = 0;

    Console.WriteLine("=== 第4章 総合演習の採点 ===");
    Console.WriteLine();
    RunAllExercises();
    int exercisePassed = passed;
    int exerciseTotal = total;

    Console.WriteLine();
    Console.WriteLine($"総合演習 小計: {exercisePassed} / {exerciseTotal}");
    Console.WriteLine($"合計: {practicePassed + exercisePassed} / {practiceTotal + exerciseTotal}");
    if (practicePassed == practiceTotal && exercisePassed == exerciseTotal)
    {
        Console.WriteLine("全問正解です。README 最後の「確認クイズ」に取り組んだら第5章へ進んでください。");
    }
    return;
}

if (args.Length > 1)
{
    PrintUsage();
    return;
}

string target = args[0].ToLowerInvariant();
switch (target)
{
    case "p":
    case "practice":
        Console.WriteLine("=== 第4章 練習問題の採点 ===");
        Console.WriteLine();
        RunAllPractice();
        PrintSummary("練習問題 結果", passed, total);
        break;
    case "p1": RunSingle("練習1（第1節）", RunPractice1); break;
    case "p2": RunSingle("練習2（第2節）", RunPractice2); break;
    case "p3": RunSingle("練習3（第3節）", RunPractice3); break;
    case "p4": RunSingle("練習4（第4節）", RunPractice4); break;
    case "p5": RunSingle("練習5（第5節）", RunPractice5); break;
    case "p6": RunSingle("練習6（第6節）", RunPractice6); break;
    case "p7": RunSingle("練習7（第7節）", RunPractice7); break;
    case "p8": RunSingle("練習8（第8節）", RunPractice8); break;
    case "p9": RunSingle("練習9（第9節）", RunPractice9); break;
    case "ex":
    case "exercises":
        Console.WriteLine("=== 第4章 総合演習の採点 ===");
        Console.WriteLine();
        RunAllExercises();
        PrintSummary("総合演習 結果", passed, total);
        if (passed == total)
        {
            Console.WriteLine("総合演習は全問正解です。README 最後の「確認クイズ」にも取り組んでください。");
        }
        break;
    case "ex1": RunSingle("演習1（★☆☆）", RunExercise1); break;
    case "ex2": RunSingle("演習2（★☆☆）", RunExercise2); break;
    case "ex3": RunSingle("演習3（★☆☆）", RunExercise3); break;
    case "ex4": RunSingle("演習4（★★☆）", RunExercise4); break;
    case "ex5": RunSingle("演習5（★★☆）", RunExercise5); break;
    case "ex6": RunSingle("演習6（★★☆）", RunExercise6); break;
    case "ex7": RunSingle("演習7（★★☆）", RunExercise7); break;
    case "ex8": RunSingle("演習8（★★★）", RunExercise8); break;
    case "ex9": RunSingle("演習9（★★★）", RunExercise9); break;
    default:
        PrintUsage();
        break;
}

// ===== 練習問題のテスト =====

void RunAllPractice()
{
    RunPractice1();
    RunPractice2();
    RunPractice3();
    RunPractice4();
    RunPractice5();
    RunPractice6();
    RunPractice7();
    RunPractice8();
    RunPractice9();
}

void RunPractice1()
{
    PracticeItem potion = null;
    Run(() => { potion = Practice.CreatePotion(); });
    Check("練習1a CreatePotion() の Name", () => potion.Name, "回復薬");
    Check("練習1a CreatePotion() の Price", () => potion.Price, 50);

    PracticeItem sword = new PracticeItem { Name = "鉄の剣", Price = 120 };
    Check("練習1b DoublePrice(120) → Price", () => { Practice.DoublePrice(sword); return sword.Price; }, 240);
}

void RunPractice2()
{
    PracticeSlime a = new PracticeSlime { Hp = 20 };
    PracticeSlime b = new PracticeSlime { Hp = 30 };
    Check("練習2a Hp 20 → TakeHit(8) → Hp", () => { a.TakeHit(8); return a.Hp; }, 12);
    Check("練習2a Hp 12 → TakeHit(30) → Hp（0で止まる）", () => { a.TakeHit(30); return a.Hp; }, 0);
    Check("練習2b Hp 0 → IsAlive()", () => a.IsAlive(), false);
    Check("練習2b Hp 30 → IsAlive()", () => b.IsAlive(), true);
    Check("練習2c 生きている b が a(Hp 10) を攻撃 → a.Hp", () => { a.Hp = 10; b.Attack(a, 7); return a.Hp; }, 3);
    Check("練習2c 倒れている a(Hp 0) が b を攻撃 → b.Hp（変わらない）", () => { a.Hp = 0; a.Attack(b, 10); return b.Hp; }, 30);
}

void RunPractice3()
{
    PracticeHero hero = null;
    Run(() => { hero = Practice.CreateStarterHero("ミナト"); });
    Check("練習3a CreateStarterHero(\"ミナト\") の Name", () => hero.Name, "ミナト");
    Check("練習3a CreateStarterHero(\"ミナト\") の Level", () => hero.Level, 1);
    Check("練習3a CreateStarterHero(\"ミナト\") の IsPoisoned", () => hero.IsPoisoned, false);

    PracticeHero veteran = new PracticeHero { Name = "アレン", Level = 15, IsPoisoned = true };
    Check("練習3b ResetHero 後の Level", () => { Practice.ResetHero(veteran); return veteran.Level; }, 1);
    Check("練習3b ResetHero 後の IsPoisoned", () => veteran.IsPoisoned, false);
    Check("練習3b ResetHero 後の Name（変わらない）", () => veteran.Name, "アレン");
}

void RunPractice4()
{
    PracticeSpell fire = null;
    Run(() => { fire = new PracticeSpell("ファイア", 10, 5); });
    Check("練習4a new PracticeSpell(\"ファイア\", 10, 5) の GetName()", () => fire.GetName(), "ファイア");
    Check("練習4a new PracticeSpell(\"ファイア\", 10, 5) の GetMpCost()", () => fire.GetMpCost(), 10);
    Check("練習4a new PracticeSpell(\"ファイア\", 10, 5) の GetRemainingUses()", () => fire.GetRemainingUses(), 5);
}

void RunPractice5()
{
    PracticeVault vault = new PracticeVault();
    Check("練習5 初期状態の GetGold()", () => vault.GetGold(), 0);
    Check("練習5a Deposit(100) → GetGold()", () => { vault.Deposit(100); return vault.GetGold(); }, 100);
    Check("練習5a Deposit(-50) → GetGold()（無視）", () => { vault.Deposit(-50); return vault.GetGold(); }, 100);
    Check("練習5b TryWithdraw(40) の戻り値", () => vault.TryWithdraw(40), true);
    Check("練習5b TryWithdraw(40) 後の GetGold()", () => vault.GetGold(), 60);
    Check("練習5b TryWithdraw(100) の戻り値（残高不足）", () => vault.TryWithdraw(100), false);
    Check("練習5b TryWithdraw(100) 後の GetGold()（変わらない）", () => vault.GetGold(), 60);
    Check("練習5b TryWithdraw(-10) の戻り値（0以下）", () => vault.TryWithdraw(-10), false);
}

void RunPractice6()
{
    PracticeStatus status = null;
    Run(() => { status = new PracticeStatus(50); });
    Check("練習6a new PracticeStatus(50) の MaxHp", () => status.MaxHp, 50);
    Check("練習6a new PracticeStatus(50) の Hp", () => status.Hp, 50);
    Check("練習6c 満タン時の IsFullHp", () => status.IsFullHp, true);
    Check("練習6b 満タン時の IsDead", () => status.IsDead, false);
    Check("練習6c TakeDamage(10) 後の IsFullHp", () => { status.TakeDamage(10); return status.IsFullHp; }, false);
    Check("練習6b TakeDamage(50) 後の IsDead", () => { status.TakeDamage(50); return status.IsDead; }, true);

    PracticeAudioVolume audio = new PracticeAudioVolume();
    CheckFloat("練習6d Volume = 0.7f", () => { audio.Volume = 0.7f; return audio.Volume; }, 0.7f);
    CheckFloat("練習6d Volume = -0.5f → 0f", () => { audio.Volume = -0.5f; return audio.Volume; }, 0f);
    CheckFloat("練習6d Volume = 2.0f → 1f", () => { audio.Volume = 2.0f; return audio.Volume; }, 1f);
}

void RunPractice7()
{
    var units = new List<PracticeUnit>
    {
        new PracticeUnit("スライム", 20),
        new PracticeUnit("コウモリ", 10),
        new PracticeUnit("ゴブリン", 40)
    };
    Check("練習7a DamageAllUnits(15) 後の スライム.Hp", () => { Practice.DamageAllUnits(units, 15); return units[0].Hp; }, 5);
    Check("練習7a DamageAllUnits(15) 後の コウモリ.Hp", () => units[1].Hp, 0);
    Check("練習7a DamageAllUnits(15) 後の ゴブリン.Hp", () => units[2].Hp, 25);
    Check("練習7b CountAliveUnits([5, 0, 25])", () => Practice.CountAliveUnits(units), 2);
    Check("練習7b CountAliveUnits([])", () => Practice.CountAliveUnits(new List<PracticeUnit>()), 0);
}

void RunPractice8()
{
    PracticeBattleLog log = new PracticeBattleLog();
    Check("練習8a 初期状態の Count", () => log.Count, 0);
    Check("練習8c 空のとき GetLast()", () => log.GetLast(), "");
    Check("練習8b Add 2回後の Count", () => { log.Add("攻撃した"); log.Add("敵を倒した"); return log.Count; }, 2);
    Check("練習8c GetLast()", () => log.GetLast(), "敵を倒した");
}

void RunPractice9()
{
    Run(() => { PracticeEnemyCounter.TotalSpawned = 99; PracticeEnemyCounter.ResetCount(); });
    Check("練習9b ResetCount() 後の TotalSpawned", () => PracticeEnemyCounter.TotalSpawned, 0);
    PracticeEnemyCounter e1 = null;
    PracticeEnemyCounter e2 = null;
    Run(() =>
    {
        e1 = new PracticeEnemyCounter("スライム");
        e2 = new PracticeEnemyCounter("ゴブリン");
    });
    Check("練習9a 1体目の Name", () => e1.Name, "スライム");
    Check("練習9a 2体生成後の TotalSpawned", () => PracticeEnemyCounter.TotalSpawned, 2);
    Check("練習9c CalcTotalHp(4, 30)", () => PracticeEnemyCounter.CalcTotalHp(4, 30), 120);
}

// ===== 総合演習のテスト =====

void RunAllExercises()
{
    RunExercise1();
    RunExercise2();
    RunExercise3();
    RunExercise4();
    RunExercise5();
    RunExercise6();
    RunExercise7();
    RunExercise8();
    RunExercise9();
}

void RunExercise1()
{
    Wallet w = new Wallet();
    Check("演習1 new Wallet() の Gold は 0", () => w.Gold, 0);
    w.Gold = 100;
    Check("演習1 Gold 100 → Earn(50) → Gold", () => { w.Earn(50); return w.Gold; }, 150);
    Check("演習1 Gold 150 → CanAfford(150)", () => w.CanAfford(150), true);
    Check("演習1 Gold 150 → CanAfford(151)", () => w.CanAfford(151), false);
    Check("演習1 Gold 150 → Pay(30) の戻り値", () => w.Pay(30), true);
    Check("演習1 Pay(30) のあとの Gold", () => w.Gold, 120);
    Check("演習1 Gold 120 → Pay(200) の戻り値", () => w.Pay(200), false);
    Check("演習1 Pay(200) のあとの Gold（変わらない）", () => w.Gold, 120);
}

void RunExercise2()
{
    Enemy slime = null;
    Enemy boss = null;
    Run(() => { slime = new Enemy("スライム", 30); boss = new Enemy("ボス", 500); });
    Check("演習2 new Enemy(\"スライム\", 30) の Name", () => slime.Name, "スライム");
    Check("演習2 new Enemy(\"スライム\", 30) の MaxHp", () => slime.MaxHp, 30);
    Check("演習2 new Enemy(\"スライム\", 30) の Hp", () => slime.Hp, 30);
    Check("演習2 new Enemy(\"ボス\", 500) の Hp（スライムとは別）", () => boss.Hp, 500);
}

void RunExercise3()
{
    Enemy e = MakeEnemy("スライム", 30, 30);
    Check("演習3 Hp 30 → TakeDamage(10) → Hp", () => { e.TakeDamage(10); return e.Hp; }, 20);
    Check("演習3 Hp 20 → TakeDamage(-5) → Hp（変わらない）", () => { e.TakeDamage(-5); return e.Hp; }, 20);
    Check("演習3 Hp 20 → TakeDamage(0) → Hp（変わらない）", () => { e.TakeDamage(0); return e.Hp; }, 20);
    Check("演習3 Hp 20 → TakeDamage(50) → Hp（0 で止まる）", () => { e.TakeDamage(50); return e.Hp; }, 0);
    Enemy other = MakeEnemy("ゴブリン", 40, 40);
    Check("演習3 別の敵の Hp は変わっていない", () => other.Hp, 40);
}

void RunExercise4()
{
    Check("演習4 Hp 0 → IsDead", () => MakeEnemy("a", 30, 0).IsDead, true);
    Check("演習4 Hp 1 → IsDead", () => MakeEnemy("a", 30, 1).IsDead, false);
    Check("演習4 Hp -3 → IsDead", () => MakeEnemy("a", 30, -3).IsDead, true);
    CheckFloat("演習4 Hp 15 / MaxHp 30 → HpRatio", () => MakeEnemy("a", 30, 15).HpRatio, 0.5f);
    CheckFloat("演習4 Hp 30 / MaxHp 30 → HpRatio", () => MakeEnemy("a", 30, 30).HpRatio, 1f);
    CheckFloat("演習4 Hp 10 / MaxHp 40 → HpRatio", () => MakeEnemy("a", 40, 10).HpRatio, 0.25f);
    CheckFloat("演習4 Hp 0 / MaxHp 30 → HpRatio", () => MakeEnemy("a", 30, 0).HpRatio, 0f);
}

void RunExercise5()
{
    Player p = null;
    Run(() => { p = new Player(100); });
    Check("演習5 new Player(100) の MaxHp", () => p.MaxHp, 100);
    Check("演習5 new Player(100) の Hp", () => p.Hp, 100);
    Check("演習5 Hp 100 → TakeDamage(30) → Heal(20) → Hp", () => { p.TakeDamage(30); p.Heal(20); return p.Hp; }, 90);
    Check("演習5 Hp 90 → Heal(50) → Hp（MaxHp で止まる）", () => { p.Heal(50); return p.Hp; }, 100);
    Check("演習5 Hp 100 → TakeDamage(10) → Heal(-5) → Hp（変わらない）", () => { p.TakeDamage(10); p.Heal(-5); return p.Hp; }, 90);
    Check("演習5 Hp 90 → TakeDamage(200) → Heal(10) → Hp（蘇生しない）", () => { p.TakeDamage(200); p.Heal(10); return p.Hp; }, 0);
}

void RunExercise6()
{
    Check("演習6 [Hp 30, 0, 12] → 2", () => Exercises.WeakestAliveIndex(Party(30, 0, 12)), 2);
    Check("演習6 [Hp 0, 50, 40] → 2（0番目は倒れている）", () => Exercises.WeakestAliveIndex(Party(0, 50, 40)), 2);
    Check("演習6 [Hp 1000, 800, 900] → 1", () => Exercises.WeakestAliveIndex(Party(1000, 800, 900)), 1);
    Check("演習6 [Hp 7, 7] → 0（同じなら小さいインデックス）", () => Exercises.WeakestAliveIndex(Party(7, 7)), 0);
    Check("演習6 [Hp 0] → -1", () => Exercises.WeakestAliveIndex(Party(0)), -1);
    Check("演習6 [] → -1", () => Exercises.WeakestAliveIndex(Party()), -1);
}

void RunExercise7()
{
    Inventory bag = new Inventory();
    Check("演習7 空のとき CountOf(\"薬\")", () => bag.CountOf("薬"), 0);
    Check("演習7 Add(\"薬\", 3) → CountOf(\"薬\")", () => { bag.Add("薬", 3); return bag.CountOf("薬"); }, 3);
    Check("演習7 Add(\"薬\", 2) → CountOf(\"薬\")", () => { bag.Add("薬", 2); return bag.CountOf("薬"); }, 5);
    Check("演習7 Add(\"薬\", -2) → CountOf(\"薬\")（0以下は無視）", () => { bag.Add("薬", -2); return bag.CountOf("薬"); }, 5);
    Check("演習7 Add(\"剣\", 1) → CountOf(\"剣\")", () => { bag.Add("剣", 1); return bag.CountOf("剣"); }, 1);
    Check("演習7 Use(\"剣\") の戻り値", () => bag.Use("剣"), true);
    Check("演習7 Use(\"剣\") のあとの CountOf(\"剣\")", () => bag.CountOf("剣"), 0);
    Check("演習7 剣 0 個で Use(\"剣\") の戻り値", () => bag.Use("剣"), false);
    Check("演習7 剣 0 個で Use(\"剣\") のあとの CountOf(\"剣\")（マイナスにならない）", () => bag.CountOf("剣"), 0);
    Check("演習7 持っていない Use(\"弓\") の戻り値", () => bag.Use("弓"), false);
    Check("演習7 薬の個数は変わっていない", () => bag.CountOf("薬"), 5);
}

void RunExercise8()
{
    Cooldown dash = null;
    Run(() => { dash = new Cooldown(2f); });
    Check("演習8 new Cooldown(2f) → IsReady", () => dash.IsReady, true);
    Check("演習8 TryUse()（1回目）", () => dash.TryUse(), true);
    Check("演習8 使った直後の IsReady", () => dash.IsReady, false);
    Check("演習8 TryUse()（クールダウン中）", () => dash.TryUse(), false);
    Check("演習8 Tick(1.5f) → IsReady", () => { dash.Tick(1.5f); return dash.IsReady; }, false);
    Check("演習8 さらに Tick(0.5f) → IsReady", () => { dash.Tick(0.5f); return dash.IsReady; }, true);
    Check("演習8 TryUse()（2回目）", () => dash.TryUse(), true);
    Check("演習8 Tick(5f)（長く待った）→ IsReady", () => { dash.Tick(5f); return dash.IsReady; }, true);
    Check("演習8 TryUse()（3回目）→ 直後の IsReady", () => { dash.TryUse(); return dash.IsReady; }, false);

    Cooldown a = null;
    Cooldown b = null;
    Run(() => { a = new Cooldown(1f); b = new Cooldown(1f); });
    Check("演習8 a を使っても、別のオブジェクト b は使える", () => { a.TryUse(); return b.IsReady; }, true);

    Cooldown fire = null;
    Run(() => { fire = new Cooldown(0.5f); });
    Check("演習8 使う前に Tick(1f) しても IsReady", () => { fire.Tick(1f); return fire.IsReady; }, true);
    Check("演習8 Cooldown(0.5f): TryUse → Tick(0.25f) → IsReady", () => { fire.TryUse(); fire.Tick(0.25f); return fire.IsReady; }, false);
    Check("演習8 さらに Tick(0.25f) → IsReady", () => { fire.Tick(0.25f); return fire.IsReady; }, true);
}

void RunExercise9()
{
    Shop shop = null;
    Run(() => { shop = new Shop(); });
    Check("演習9 初期状態の TotalSales", () => shop.TotalSales, 0);
    Check("演習9 未登録商品の StockOf(\"回復薬\")", () => shop.StockOf("回復薬"), 0);
    Check("演習9 RegisterItem(\"回復薬\", 50, 2) 後の StockOf", () => { shop.RegisterItem("回復薬", 50, 2); return shop.StockOf("回復薬"); }, 2);

    Wallet buyer = new Wallet { Gold = 120 };
    Check("演習9 1回目の TryBuy(\"回復薬\", buyer)", () => shop.TryBuy("回復薬", buyer), true);
    Check("演習9 1回目購入後の buyer.Gold", () => buyer.Gold, 70);
    Check("演習9 1回目購入後の StockOf(\"回復薬\")", () => shop.StockOf("回復薬"), 1);
    Check("演習9 1回目購入後の TotalSales", () => shop.TotalSales, 50);

    Check("演習9 2回目の TryBuy(\"回復薬\", buyer)", () => shop.TryBuy("回復薬", buyer), true);
    Check("演習9 3回目の TryBuy(\"回復薬\", buyer)（在庫切れ）", () => shop.TryBuy("回復薬", buyer), false);
    Check("演習9 在庫切れ購入失敗後の buyer.Gold（減らない）", () => buyer.Gold, 20);
    Check("演習9 在庫切れ購入失敗後の TotalSales（増えない）", () => shop.TotalSales, 100);

    Check("演習9 鉄の剣(300G)を残高 20G で TryBuy → false", () => { shop.RegisterItem("鉄の剣", 300, 1); return shop.TryBuy("鉄の剣", buyer); }, false);
    Check("演習9 残高不足失敗後の鉄の剣の在庫（減らない）", () => shop.StockOf("鉄の剣"), 1);
    Check("演習9 未登録商品の TryBuy(\"謎の石\", buyer)", () => shop.TryBuy("謎の石", buyer), false);

    Shop otherShop = null;
    Run(() => { otherShop = new Shop(); });
    Check("演習9 別の Shop の TotalSales は独立している", () => otherShop.TotalSales, 0);
}

// ===== 採点用の共通関数 =====

void RunSingle(string title, Action test)
{
    Console.WriteLine($"=== 第4章 {title} の採点 ===");
    Console.WriteLine();
    test();
    PrintSummary($"{title} 結果", passed, total);
}

void PrintSummary(string label, int okCount, int allCount)
{
    Console.WriteLine();
    Console.WriteLine($"{label}: {okCount} / {allCount}");
}

void PrintUsage()
{
    Console.WriteLine("使い方:");
    Console.WriteLine("  dotnet run            練習問題と総合演習をすべて採点します");
    Console.WriteLine("  dotnet run -- p       練習問題をすべて採点します（practice も可）");
    Console.WriteLine("  dotnet run -- p1      指定した節の練習問題だけ採点します（p1〜p9）");
    Console.WriteLine("  dotnet run -- ex      総合演習をすべて採点します（exercises も可）");
    Console.WriteLine("  dotnet run -- ex1     指定した総合演習だけ採点します（ex1〜ex9）");
}

Enemy MakeEnemy(string name, int maxHp, int hp)
{
    Enemy e = new Enemy(name, maxHp);
    e.Name = name;
    e.MaxHp = maxHp;
    e.Hp = hp;
    return e;
}

List<Enemy> Party(params int[] hps)
{
    List<Enemy> list = new List<Enemy>();
    for (int i = 0; i < hps.Length; i++)
    {
        list.Add(MakeEnemy($"敵{i}", 1000, hps[i]));
    }
    return list;
}

void Run(Action action)
{
    try
    {
        action();
    }
    catch (Exception)
    {
        // 例外は続く Check で ❌ として報告される
    }
}

void Check<T>(string label, Func<T> getActual, T expected)
{
    total++;
    try
    {
        T actual = getActual();
        Print(label, Equals(actual, expected), Show(actual), Show(expected));
    }
    catch (Exception ex)
    {
        Print(label, false, $"エラー {ex.GetType().Name}", Show(expected));
    }
}

void CheckFloat(string label, Func<float> getActual, float expected)
{
    total++;
    try
    {
        float actual = getActual();
        Print(label, Math.Abs(actual - expected) < 0.0001f, $"{actual}f", $"{expected}f");
    }
    catch (Exception ex)
    {
        Print(label, false, $"エラー {ex.GetType().Name}", $"{expected}f");
    }
}

void Print(string label, bool ok, string actual, string expected)
{
    if (ok)
    {
        passed++;
        Console.WriteLine($"✅ {label}");
    }
    else
    {
        Console.WriteLine($"❌ {label}  → あなたの答え: {actual} / 正解: {expected}");
    }
}

string Show<T>(T value)
{
    if (value is string s) return $"\"{s}\"";
    if (value is bool b) return b ? "true" : "false";
    return value?.ToString() ?? "null";
}
