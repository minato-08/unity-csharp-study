// 採点プログラム。演習を解くためにこのファイルを読む必要はありません。
// （第4章〜第8章まで進むと、すべての構文が読めるようになります）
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
    Console.WriteLine("=== 第3章 練習問題の採点 ===");
    Console.WriteLine();
    RunAllPractice();
    int practicePassed = passed;
    int practiceTotal = total;

    Console.WriteLine();
    Console.WriteLine($"練習問題 小計: {practicePassed} / {practiceTotal}");
    Console.WriteLine();

    passed = 0;
    total = 0;

    Console.WriteLine("=== 第3章 総合演習の採点 ===");
    Console.WriteLine();
    RunAllExercises();
    int exercisePassed = passed;
    int exerciseTotal = total;

    Console.WriteLine();
    Console.WriteLine($"総合演習 小計: {exercisePassed} / {exerciseTotal}");
    Console.WriteLine($"合計: {practicePassed + exercisePassed} / {practiceTotal + exerciseTotal}");
    if (practicePassed == practiceTotal && exercisePassed == exerciseTotal)
    {
        Console.WriteLine("全問正解です。README 最後の「確認クイズ」に取り組んだら第4章へ進んでください。");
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
        Console.WriteLine("=== 第3章 練習問題の採点 ===");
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
        Console.WriteLine("=== 第3章 総合演習の採点 ===");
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
    Check("練習1a FirstAndLastSum({ 10, 50, 30 })", () => Practice.FirstAndLastSum(new int[] { 10, 50, 30 }), 40);
    Check("練習1a FirstAndLastSum({ 7 })", () => Practice.FirstAndLastSum(new int[] { 7 }), 14);
    CheckSeq("練習1b MakeInitialHps(30, 50, 20)", () => Practice.MakeInitialHps(30, 50, 20), new int[] { 30, 50, 20 });
}

void RunPractice2()
{
    CheckSeq("練習2a FillHp(3, 50)", () => Practice.FillHp(3, 50), new int[] { 50, 50, 50 });
    CheckSeq("練習2a FillHp(0, 50)", () => Practice.FillHp(0, 50), new int[] { });
    int[] original = { 10, 20, 30 };
    CheckSeq("練習2b ReverseOrder({ 10, 20, 30 })", () => Practice.ReverseOrder(original), new int[] { 30, 20, 10 });
    CheckSeq("練習2b 元の配列が書き換えられていない", () => original, new int[] { 10, 20, 30 });
    CheckSeq("練習2b ReverseOrder({ })", () => Practice.ReverseOrder(new int[] { }), new int[] { });
}

void RunPractice3()
{
    Check("練習3a TotalDamage({ 12, 8, 25 })", () => Practice.TotalDamage(new int[] { 12, 8, 25 }), 45);
    Check("練習3a TotalDamage({ })", () => Practice.TotalDamage(new int[] { }), 0);
    Check("練習3b HasDefeated({ 30, 0, 15 })", () => Practice.HasDefeated(new int[] { 30, 0, 15 }), true);
    Check("練習3b HasDefeated({ 30, -5 })", () => Practice.HasDefeated(new int[] { 30, -5 }), true);
    Check("練習3b HasDefeated({ 30, 10 })", () => Practice.HasDefeated(new int[] { 30, 10 }), false);
    Check("練習3b HasDefeated({ })", () => Practice.HasDefeated(new int[] { }), false);
}

void RunPractice4()
{
    Check("練習4a TurnsToDefeat(100, 30)", () => Practice.TurnsToDefeat(100, 30), 4);
    Check("練習4a TurnsToDefeat(60, 30)", () => Practice.TurnsToDefeat(60, 30), 2);
    Check("練習4a TurnsToDefeat(0, 30)", () => Practice.TurnsToDefeat(0, 30), 0);
    Check("練習4b SumUntilZero({ 10, -5, 20, 0, 100 })", () => Practice.SumUntilZero(new int[] { 10, -5, 20, 0, 100 }), 30);
    Check("練習4b SumUntilZero({ -3, 5, 8 })", () => Practice.SumUntilZero(new int[] { -3, 5, 8 }), 13);
    Check("練習4b SumUntilZero({ 0, 50 })", () => Practice.SumUntilZero(new int[] { 0, 50 }), 0);
}

void RunPractice5()
{
    Check("練習5a MaxScore({ 120, 450, 300 })", () => Practice.MaxScore(new int[] { 120, 450, 300 }), 450);
    Check("練習5a MaxScore({ -10, -3, -20 })", () => Practice.MaxScore(new int[] { -10, -3, -20 }), -3);
    Check("練習5b FindSlotIndex({ 剣, 盾, 薬 }, \"薬\")", () => Practice.FindSlotIndex(new string[] { "剣", "盾", "薬" }, "薬"), 2);
    Check("練習5b FindSlotIndex({ 剣, 盾, 薬 }, \"弓\")", () => Practice.FindSlotIndex(new string[] { "剣", "盾", "薬" }, "弓"), -1);
}

void RunPractice6()
{
    int[] original = { 10, 25, 40 };
    CheckSeq("練習6a HealAll({ 10, 25, 40 }, 15)", () => Practice.HealAll(original, 15), new int[] { 25, 40, 55 });
    CheckSeq("練習6a 元の配列が書き換えられていない", () => original, new int[] { 10, 25, 40 });
    CheckSeq("練習6a HealAll({ }, 15)", () => Practice.HealAll(new int[] { }, 15), new int[] { });
}

void RunPractice7()
{
    CheckSeq("練習7a CreateLootList(\"薬草\", \"銅貨\")", () => Practice.CreateLootList("薬草", "銅貨"), new List<string> { "薬草", "銅貨" });
    CheckSeq("練習7b CollectHighScores({ 40, 80, 65, 90 }, 70)", () => Practice.CollectHighScores(new int[] { 40, 80, 65, 90 }, 70), new List<int> { 80, 90 });
    CheckSeq("練習7b CollectHighScores({ 10, 20 }, 50)", () => Practice.CollectHighScores(new int[] { 10, 20 }, 50), new List<int>());
}

void RunPractice8()
{
    var prices = new Dictionary<string, int> { { "薬", 50 }, { "剣", 300 } };
    Check("練習8a GetPriceOrZero(prices, \"剣\")", () => Practice.GetPriceOrZero(prices, "剣"), 300);
    Check("練習8a GetPriceOrZero(prices, \"弓\")", () => Practice.GetPriceOrZero(prices, "弓"), 0);

    var stock = new Dictionary<string, int> { { "薬", 2 } };
    Check("練習8b AddStock(stock, \"薬\", 3) → 5", () => { Practice.AddStock(stock, "薬", 3); return stock.ContainsKey("薬") ? stock["薬"] : -1; }, 5);
    Check("練習8b AddStock(stock, \"盾\", 1) → 1", () => { Practice.AddStock(stock, "盾", 1); return stock.ContainsKey("盾") ? stock["盾"] : -1; }, 1);
}

void RunPractice9()
{
    var hps1 = new List<int> { 0, 0, 50, -3, 20 };
    CheckSeq("練習9a RemoveDefeated([0, 0, 50, -3, 20])", () => { Practice.RemoveDefeated(hps1); return hps1; }, new List<int> { 50, 20 });
    var hps2 = new List<int> { 0, -1, 0 };
    CheckSeq("練習9a RemoveDefeated([0, -1, 0])", () => { Practice.RemoveDefeated(hps2); return hps2; }, new List<int>());
    var hps3 = new List<int> { 10, 20 };
    CheckSeq("練習9a RemoveDefeated([10, 20])", () => { Practice.RemoveDefeated(hps3); return hps3; }, new List<int> { 10, 20 });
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
    Check("演習1 CountAlive({ 10, 0, 5, -3 })", () => Exercises.CountAlive(new int[] { 10, 0, 5, -3 }), 2);
    Check("演習1 CountAlive({ 1, 1, 1 })", () => Exercises.CountAlive(new int[] { 1, 1, 1 }), 3);
    Check("演習1 CountAlive({ 0, 0 })", () => Exercises.CountAlive(new int[] { 0, 0 }), 0);
    Check("演習1 CountAlive({ })", () => Exercises.CountAlive(new int[] { }), 0);
}

void RunExercise2()
{
    Check("演習2 MaxDamage({ 12, 45, 7 })", () => Exercises.MaxDamage(new int[] { 12, 45, 7 }), 45);
    Check("演習2 MaxDamage({ 99, 3 })", () => Exercises.MaxDamage(new int[] { 99, 3 }), 99);
    Check("演習2 MaxDamage({ 3, 8, 20 })", () => Exercises.MaxDamage(new int[] { 3, 8, 20 }), 20);
    Check("演習2 MaxDamage({ -5, -2 })", () => Exercises.MaxDamage(new int[] { -5, -2 }), -2);
}

void RunExercise3()
{
    string[] bag = { "剣", "盾", "薬", "盾" };
    Check("演習3 IndexOf({ 剣, 盾, 薬, 盾 }, \"剣\")", () => Exercises.IndexOf(bag, "剣"), 0);
    Check("演習3 IndexOf({ 剣, 盾, 薬, 盾 }, \"盾\")", () => Exercises.IndexOf(bag, "盾"), 1);
    Check("演習3 IndexOf({ 剣, 盾, 薬, 盾 }, \"薬\")", () => Exercises.IndexOf(bag, "薬"), 2);
    Check("演習3 IndexOf({ 剣, 盾, 薬, 盾 }, \"弓\")", () => Exercises.IndexOf(bag, "弓"), -1);
}

void RunExercise4()
{
    int[] party = { 50, 10, 30 };
    CheckSeq("演習4 DamageAll({ 50, 10, 30 }, 20)", () => Exercises.DamageAll(party, 20), new int[] { 30, 0, 10 });
    CheckSeq("演習4 元の配列が書き換えられていない", () => party, new int[] { 50, 10, 30 });
    CheckSeq("演習4 DamageAll({ 50, 10 }, -5)（0以下のダメージは無視）", () => Exercises.DamageAll(new int[] { 50, 10 }, -5), new int[] { 50, 10 });
    CheckSeq("演習4 DamageAll({ 5 }, 100)", () => Exercises.DamageAll(new int[] { 5 }, 100), new int[] { 0 });
    CheckSeq("演習4 DamageAll({ }, 10)", () => Exercises.DamageAll(new int[] { }, 10), new int[] { });
}

void RunExercise5()
{
    var original = new List<int> { 30, 0, 15, -5, 8 };
    CheckSeq("演習5 AliveOnly([30, 0, 15, -5, 8])", () => Exercises.AliveOnly(original), new List<int> { 30, 15, 8 });
    CheckSeq("演習5 元の List が書き換えられていない", () => original, new List<int> { 30, 0, 15, -5, 8 });
    CheckSeq("演習5 AliveOnly([0, 0])", () => Exercises.AliveOnly(new List<int> { 0, 0 }), new List<int>());
    CheckSeq("演習5 AliveOnly([1, 2])", () => Exercises.AliveOnly(new List<int> { 1, 2 }), new List<int> { 1, 2 });
}

void RunExercise6()
{
    CheckSeq(
        "演習6 FormatEnemyStatus({ スライム, ゴブリン, ドラゴン }, { 0, 15, 80 })",
        () => Exercises.FormatEnemyStatus(new string[] { "スライム", "ゴブリン", "ドラゴン" }, new int[] { 0, 15, 80 }),
        new List<string> { "スライム: 戦闘不能", "ゴブリン: ピンチ(15)", "ドラゴン: 元気(80)" });
    CheckSeq(
        "演習6 境界値 { -2, 1, 20, 21 }",
        () => Exercises.FormatEnemyStatus(new string[] { "A", "B", "C", "D" }, new int[] { -2, 1, 20, 21 }),
        new List<string> { "A: 戦闘不能", "B: ピンチ(1)", "C: ピンチ(20)", "D: 元気(21)" });
    CheckSeq(
        "演習6 空配列",
        () => Exercises.FormatEnemyStatus(new string[] { }, new int[] { }),
        new List<string>());
}

void RunExercise7()
{
    var prices = new Dictionary<string, int> { { "薬", 50 }, { "剣", 300 } };
    Check("演習7 TotalPrice({ 薬, 薬, 剣 })", () => Exercises.TotalPrice(prices, new string[] { "薬", "薬", "剣" }), 400);
    Check("演習7 TotalPrice({ 薬, 謎の石 })", () => Exercises.TotalPrice(prices, new string[] { "薬", "謎の石" }), 50);
    Check("演習7 TotalPrice({ 謎の石 })", () => Exercises.TotalPrice(prices, new string[] { "謎の石" }), 0);
    Check("演習7 TotalPrice({ })", () => Exercises.TotalPrice(prices, new string[] { }), 0);
}

void RunExercise8()
{
    Check("演習8 LongestCombo({ T, T, F, T, T, T, F })", () => Exercises.LongestCombo(new bool[] { true, true, false, true, true, true, false }), 3);
    Check("演習8 LongestCombo({ T, T, T, F, T })", () => Exercises.LongestCombo(new bool[] { true, true, true, false, true }), 3);
    Check("演習8 LongestCombo({ F, T, T })", () => Exercises.LongestCombo(new bool[] { false, true, true }), 2);
    Check("演習8 LongestCombo({ F, F })", () => Exercises.LongestCombo(new bool[] { false, false }), 0);
    Check("演習8 LongestCombo({ })", () => Exercises.LongestCombo(new bool[] { }), 0);
}

void RunExercise9()
{
    Check("演習9 NearestAlive({ 5, 2, 8 }, { 10, 0, 3 })", () => Exercises.NearestAlive(new float[] { 5f, 2f, 8f }, new int[] { 10, 0, 3 }), 0);
    Check("演習9 NearestAlive({ 5, 2, 8 }, { 10, 4, 3 })", () => Exercises.NearestAlive(new float[] { 5f, 2f, 8f }, new int[] { 10, 4, 3 }), 1);
    Check("演習9 NearestAlive({ 9, 4, 1 }, { 0, 1, 1 })", () => Exercises.NearestAlive(new float[] { 9f, 4f, 1f }, new int[] { 0, 1, 1 }), 2);
    Check("演習9 NearestAlive({ 3, 3 }, { 1, 1 })", () => Exercises.NearestAlive(new float[] { 3f, 3f }, new int[] { 1, 1 }), 0);
    Check("演習9 NearestAlive({ 5 }, { 0 })", () => Exercises.NearestAlive(new float[] { 5f }, new int[] { 0 }), -1);
    Check("演習9 NearestAlive({ }, { })", () => Exercises.NearestAlive(new float[] { }, new int[] { }), -1);
}

// ===== 採点用の共通関数 =====

void RunSingle(string title, Action test)
{
    Console.WriteLine($"=== 第3章 {title} の採点 ===");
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

void CheckSeq<T>(string label, Func<IList<T>> getActual, IList<T> expected)
{
    total++;
    try
    {
        IList<T> actual = getActual();
        bool ok = actual != null && actual.Count == expected.Count;
        if (ok)
        {
            for (int i = 0; i < expected.Count; i++)
            {
                if (!Equals(actual[i], expected[i]))
                {
                    ok = false;
                    break;
                }
            }
        }
        Print(label, ok, ShowSeq(actual), ShowSeq(expected));
    }
    catch (Exception ex)
    {
        Print(label, false, $"エラー {ex.GetType().Name}", ShowSeq(expected));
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

string ShowSeq<T>(IList<T> values)
{
    if (values == null) return "null";
    var items = new List<string>();
    foreach (T v in values)
    {
        items.Add(Show(v));
    }
    return "{ " + string.Join(", ", items) + " }";
}
