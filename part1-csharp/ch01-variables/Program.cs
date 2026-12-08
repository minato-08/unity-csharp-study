// 採点プログラム。練習問題や演習を解くためにこのファイルを読む必要はありません。
// （第4章以降まで進むと、ここの仕組みもすべて読み取れるようになります）

using System;

int passed = 0;
int total = 0;

if (args.Length == 0)
{
    Console.WriteLine("=== 第1章 練習問題の採点 ===");
    Console.WriteLine();
    RunAllPractice();
    int practicePassed = passed;
    int practiceTotal = total;
    Console.WriteLine();
    Console.WriteLine($"練習問題 小計: {practicePassed} / {practiceTotal}");
    Console.WriteLine();

    Console.WriteLine("=== 第1章 総合演習の採点 ===");
    Console.WriteLine();
    RunAllExercises();
    int exercisePassed = passed - practicePassed;
    int exerciseTotal = total - practiceTotal;
    Console.WriteLine();
    Console.WriteLine($"総合演習 小計: {exercisePassed} / {exerciseTotal}");
    Console.WriteLine();

    Console.WriteLine($"合計: {passed} / {total}");
    if (passed == total)
    {
        Console.WriteLine("全問正解です。README 末尾の「確認クイズ」を解いたら第2章へ進んでください。");
    }
    return;
}

if (args.Length != 1)
{
    PrintUsage();
    return;
}

string target = args[0].ToLowerInvariant();
switch (target)
{
    case "p":
    case "practice":
        Console.WriteLine("=== 第1章 練習問題の採点（全節） ===");
        Console.WriteLine();
        RunAllPractice();
        break;
    case "p1":
        Console.WriteLine("=== 第1章 練習問題（第1節） ===");
        Console.WriteLine();
        RunP1();
        break;
    case "p2":
        Console.WriteLine("=== 第1章 練習問題（第2節） ===");
        Console.WriteLine();
        RunP2();
        break;
    case "p3":
        Console.WriteLine("=== 第1章 練習問題（第3節） ===");
        Console.WriteLine();
        RunP3();
        break;
    case "p4":
        Console.WriteLine("=== 第1章 練習問題（第4節） ===");
        Console.WriteLine();
        RunP4();
        break;
    case "p5":
        Console.WriteLine("=== 第1章 練習問題（第5節） ===");
        Console.WriteLine();
        RunP5();
        break;
    case "p6":
        Console.WriteLine("=== 第1章 練習問題（第6節） ===");
        Console.WriteLine();
        RunP6();
        break;
    case "ex":
    case "exercises":
        Console.WriteLine("=== 第1章 総合演習の採点（全問） ===");
        Console.WriteLine();
        RunAllExercises();
        break;
    case "ex1":
        Console.WriteLine("=== 第1章 演習1 ===");
        Console.WriteLine();
        RunEx1();
        break;
    case "ex2":
        Console.WriteLine("=== 第1章 演習2 ===");
        Console.WriteLine();
        RunEx2();
        break;
    case "ex3":
        Console.WriteLine("=== 第1章 演習3 ===");
        Console.WriteLine();
        RunEx3();
        break;
    case "ex4":
        Console.WriteLine("=== 第1章 演習4 ===");
        Console.WriteLine();
        RunEx4();
        break;
    case "ex5":
        Console.WriteLine("=== 第1章 演習5 ===");
        Console.WriteLine();
        RunEx5();
        break;
    case "ex6":
        Console.WriteLine("=== 第1章 演習6 ===");
        Console.WriteLine();
        RunEx6();
        break;
    case "ex7":
        Console.WriteLine("=== 第1章 演習7 ===");
        Console.WriteLine();
        RunEx7();
        break;
    case "ex8":
        Console.WriteLine("=== 第1章 演習8 ===");
        Console.WriteLine();
        RunEx8();
        break;
    case "ex9":
        Console.WriteLine("=== 第1章 演習9 ===");
        Console.WriteLine();
        RunEx9();
        break;
    default:
        Console.WriteLine($"不明な指定です: {args[0]}");
        Console.WriteLine();
        PrintUsage();
        return;
}

Console.WriteLine();
Console.WriteLine($"結果: {passed} / {total}");
if (passed == total)
{
    Console.WriteLine("この範囲は全問正解です。");
}

void RunAllPractice()
{
    RunP1();
    RunP2();
    RunP3();
    RunP4();
    RunP5();
    RunP6();
}

void RunP1()
{
    Check("練習1-1 UpdateScore(100, 50)", () => Practice.UpdateScore(100, 50), 150);
    Check("練習1-1 UpdateScore(0, 25)", () => Practice.UpdateScore(0, 25), 25);
    Check("練習1-2 UpdateHp(100, 20, 35)", () => Practice.UpdateHp(100, 20, 35), 85);
    Check("練習1-2 UpdateHp(50, 0, 10)", () => Practice.UpdateHp(50, 0, 10), 40);
}

void RunP2()
{
    CheckFloat("練習2-1 DefaultMoveSpeed()", () => Practice.DefaultMoveSpeed(), 4.5f);
    CheckFloat("練習2-2 DashSpeed(4.0f)", () => Practice.DashSpeed(4.0f), 6.0f);
    CheckFloat("練習2-2 DashSpeed(3.0f)", () => Practice.DashSpeed(3.0f), 4.5f);
}

void RunP3()
{
    CheckFloat("練習3-1 HitRate(3, 4)", () => Practice.HitRate(3, 4), 0.75f);
    CheckFloat("練習3-1 HitRate(1, 2)", () => Practice.HitRate(1, 2), 0.5f);
    CheckFloat("練習3-1 HitRate(2, 3)", () => Practice.HitRate(2, 3), 2f / 3f);
    Check("練習3-2 NextAnimFrame(0, 4)", () => Practice.NextAnimFrame(0, 4), 1);
    Check("練習3-2 NextAnimFrame(3, 4)", () => Practice.NextAnimFrame(3, 4), 0);
    Check("練習3-2 NextAnimFrame(1, 2)", () => Practice.NextAnimFrame(1, 2), 0);
}

void RunP4()
{
    Check("練習4-1 FormatNameTag(\"Minato\", 3)", () => Practice.FormatNameTag("Minato", 3), "Minato Lv.3");
    Check("練習4-1 FormatNameTag(\"Slime\", 12)", () => Practice.FormatNameTag("Slime", 12), "Slime Lv.12");
    Check("練習4-2 FormatScore(150)", () => Practice.FormatScore(150), "SCORE: 000150");
    Check("練習4-2 FormatScore(0)", () => Practice.FormatScore(0), "SCORE: 000000");
    Check("練習4-2 FormatScore(1234567)", () => Practice.FormatScore(1234567), "SCORE: 1234567");
}

void RunP5()
{
    Check("練習5-1 IsAlive(10)", () => Practice.IsAlive(10), true);
    Check("練習5-1 IsAlive(0)", () => Practice.IsAlive(0), false);
    Check("練習5-1 IsAlive(-5)", () => Practice.IsAlive(-5), false);
    Check("練習5-2 CanAfford(500, 300)", () => Practice.CanAfford(500, 300), true);
    Check("練習5-2 CanAfford(300, 300)", () => Practice.CanAfford(300, 300), true);
    Check("練習5-2 CanAfford(299, 300)", () => Practice.CanAfford(299, 300), false);
}

void RunP6()
{
    Check("練習6-1 TakeDamage(100, 30)", () => Practice.TakeDamage(100, 30), 70);
    Check("練習6-1 TakeDamage(5, 5)", () => Practice.TakeDamage(5, 5), 0);
    Check("練習6-2 TakeTwoHits(100, 20, 15)", () => Practice.TakeTwoHits(100, 20, 15), 65);
    Check("練習6-2 TakeTwoHits(50, 10, 40)", () => Practice.TakeTwoHits(50, 10, 40), 0);
}

void RunAllExercises()
{
    RunEx1();
    RunEx2();
    RunEx3();
    RunEx4();
    RunEx5();
    RunEx6();
    RunEx7();
    RunEx8();
    RunEx9();
}

void RunEx1()
{
    Check("演習1 AddScore(100, 50)", () => Exercises.AddScore(100, 50), 150);
    Check("演習1 AddScore(0, 0)", () => Exercises.AddScore(0, 0), 0);
    Check("演習1 AddScore(250, 75)", () => Exercises.AddScore(250, 75), 325);
}

void RunEx2()
{
    Check("演習2 CalcDamage(30, 12)", () => Exercises.CalcDamage(30, 12), 18);
    Check("演習2 CalcDamage(10, 10)", () => Exercises.CalcDamage(10, 10), 0);
    Check("演習2 CalcDamage(25, 5)", () => Exercises.CalcDamage(25, 5), 20);
}

void RunEx3()
{
    CheckFloat("演習3 MoveX(0f, 5f, 0.5f)", () => Exercises.MoveX(0f, 5f, 0.5f), 2.5f);
    CheckFloat("演習3 MoveX(10f, -2f, 0.25f)", () => Exercises.MoveX(10f, -2f, 0.25f), 9.5f);
    CheckFloat("演習3 MoveX(3f, 0f, 1.0f)", () => Exercises.MoveX(3f, 0f, 1.0f), 3.0f);
}

void RunEx4()
{
    Check("演習4 IsDefeated(30, 30)", () => Exercises.IsDefeated(30, 30), true);
    Check("演習4 IsDefeated(30, 50)", () => Exercises.IsDefeated(30, 50), true);
    Check("演習4 IsDefeated(30, 10)", () => Exercises.IsDefeated(30, 10), false);
    Check("演習4 IsDefeated(1, 0)", () => Exercises.IsDefeated(1, 0), false);
}

void RunEx5()
{
    CheckFloat("演習5 HpRatio(50, 100)", () => Exercises.HpRatio(50, 100), 0.5f);
    CheckFloat("演習5 HpRatio(1, 3)", () => Exercises.HpRatio(1, 3), 1f / 3f);
    CheckFloat("演習5 HpRatio(100, 100)", () => Exercises.HpRatio(100, 100), 1.0f);
    CheckFloat("演習5 HpRatio(0, 100)", () => Exercises.HpRatio(0, 100), 0.0f);
}

void RunEx6()
{
    Check("演習6 Minutes(125)", () => Exercises.Minutes(125), 2);
    Check("演習6 Minutes(59)", () => Exercises.Minutes(59), 0);
    Check("演習6 Seconds(125)", () => Exercises.Seconds(125), 5);
    Check("演習6 Seconds(60)", () => Exercises.Seconds(60), 0);
}

void RunEx7()
{
    Check("演習7 TimerText(125)", () => Exercises.TimerText(125), "02:05");
    Check("演習7 TimerText(5)", () => Exercises.TimerText(5), "00:05");
    Check("演習7 TimerText(600)", () => Exercises.TimerText(600), "10:00");
    Check("演習7 TimerText(0)", () => Exercises.TimerText(0), "00:00");
}

void RunEx8()
{
    Check("演習8 CanBuyBulk(1000, 150, 6)", () => Exercises.CanBuyBulk(1000, 150, 6), true);
    Check("演習8 CanBuyBulk(900, 150, 6)", () => Exercises.CanBuyBulk(900, 150, 6), true);
    Check("演習8 CanBuyBulk(800, 150, 6)", () => Exercises.CanBuyBulk(800, 150, 6), false);
    Check("演習8 GoldAfterBulkBuy(1000, 150, 6)", () => Exercises.GoldAfterBulkBuy(1000, 150, 6), 100);
    Check("演習8 GoldAfterBulkBuy(900, 150, 6)", () => Exercises.GoldAfterBulkBuy(900, 150, 6), 0);
}

void RunEx9()
{
    Check("演習9 HudStatus(\"Minato\", 50, 100, 125)", () => Exercises.HudStatus("Minato", 50, 100, 125), "Minato HP:50/100 (50.0%) [02:05]");
    Check("演習9 HudStatus(\"Hero\", 1, 3, 5)", () => Exercises.HudStatus("Hero", 1, 3, 5), "Hero HP:1/3 (33.3%) [00:05]");
    Check("演習9 HudStatus(\"Boss\", 100, 100, 600)", () => Exercises.HudStatus("Boss", 100, 100, 600), "Boss HP:100/100 (100.0%) [10:00]");
}

void PrintUsage()
{
    Console.WriteLine("使い方:");
    Console.WriteLine("  dotnet run              練習問題と総合演習をすべて採点");
    Console.WriteLine("  dotnet run -- p         練習問題をすべて採点（practice も可）");
    Console.WriteLine("  dotnet run -- p1        第1節の練習問題だけを採点（p1〜p6）");
    Console.WriteLine("  dotnet run -- ex        総合演習をすべて採点（exercises も可）");
    Console.WriteLine("  dotnet run -- ex1       演習1だけを採点（ex1〜ex9）");
}

void Check<T>(string label, Func<T> run, T expected)
{
    total++;
    try
    {
        T actual = run();
        bool ok = Equals(actual, expected);
        Print(label, ok, Show(actual), Show(expected));
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ {label}  → 例外が発生しました: {ex.GetType().Name}: {ex.Message}");
    }
}

void CheckFloat(string label, Func<float> run, float expected)
{
    total++;
    try
    {
        float actual = run();
        bool ok = !float.IsNaN(actual) && !float.IsInfinity(actual) && Math.Abs(actual - expected) < 0.0001f;
        Print(label, ok, actual.ToString(), expected.ToString());
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ {label}  → 例外が発生しました: {ex.GetType().Name}: {ex.Message}");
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
    return value?.ToString() ?? "null";
}
