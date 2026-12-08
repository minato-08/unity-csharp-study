// 採点プログラム。練習問題や演習を解くためにこのファイルを読む必要はありません。
// （第4章以降まで進むと、ここの仕組みもすべて読み取れるようになります）

using System;

int passed = 0;
int total = 0;

if (args.Length == 0)
{
    Console.WriteLine("=== 第2章 練習問題の採点 ===");
    Console.WriteLine();
    RunAllPractice();
    int practicePassed = passed;
    int practiceTotal = total;
    Console.WriteLine();
    Console.WriteLine($"練習問題 小計: {practicePassed} / {practiceTotal}");
    Console.WriteLine();

    Console.WriteLine("=== 第2章 総合演習の採点 ===");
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
        Console.WriteLine("全問正解です。README 末尾の「確認クイズ」を解いたら第3章へ進んでください。");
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
        Console.WriteLine("=== 第2章 練習問題の採点（全節） ===");
        Console.WriteLine();
        RunAllPractice();
        break;
    case "p1":
        Console.WriteLine("=== 第2章 練習問題（第1節） ===");
        Console.WriteLine();
        RunP1();
        break;
    case "p2":
        Console.WriteLine("=== 第2章 練習問題（第2節） ===");
        Console.WriteLine();
        RunP2();
        break;
    case "p3":
        Console.WriteLine("=== 第2章 練習問題（第3節） ===");
        Console.WriteLine();
        RunP3();
        break;
    case "p4":
        Console.WriteLine("=== 第2章 練習問題（第4節） ===");
        Console.WriteLine();
        RunP4();
        break;
    case "p5":
        Console.WriteLine("=== 第2章 練習問題（第5節） ===");
        Console.WriteLine();
        RunP5();
        break;
    case "p6":
        Console.WriteLine("=== 第2章 練習問題（第6節） ===");
        Console.WriteLine();
        RunP6();
        break;
    case "p7":
        Console.WriteLine("=== 第2章 練習問題（第7節） ===");
        Console.WriteLine();
        RunP7();
        break;
    case "p8":
        Console.WriteLine("=== 第2章 練習問題（第8節） ===");
        Console.WriteLine();
        RunP8();
        break;
    case "ex":
    case "exercises":
        Console.WriteLine("=== 第2章 総合演習の採点（全問） ===");
        Console.WriteLine();
        RunAllExercises();
        break;
    case "ex1":
        Console.WriteLine("=== 第2章 演習1 ===");
        Console.WriteLine();
        RunEx1();
        break;
    case "ex2":
        Console.WriteLine("=== 第2章 演習2 ===");
        Console.WriteLine();
        RunEx2();
        break;
    case "ex3":
        Console.WriteLine("=== 第2章 演習3 ===");
        Console.WriteLine();
        RunEx3();
        break;
    case "ex4":
        Console.WriteLine("=== 第2章 演習4 ===");
        Console.WriteLine();
        RunEx4();
        break;
    case "ex5":
        Console.WriteLine("=== 第2章 演習5 ===");
        Console.WriteLine();
        RunEx5();
        break;
    case "ex6":
        Console.WriteLine("=== 第2章 演習6 ===");
        Console.WriteLine();
        RunEx6();
        break;
    case "ex7":
        Console.WriteLine("=== 第2章 演習7 ===");
        Console.WriteLine();
        RunEx7();
        break;
    case "ex8":
        Console.WriteLine("=== 第2章 演習8 ===");
        Console.WriteLine();
        RunEx8();
        break;
    case "ex9":
        Console.WriteLine("=== 第2章 演習9 ===");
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
    RunP7();
    RunP8();
}

void RunP1()
{
    Check("練習1-1 MinOneDamage(30, 12)", () => Practice.MinOneDamage(30, 12), 18);
    Check("練習1-1 MinOneDamage(10, 50)", () => Practice.MinOneDamage(10, 50), 1);
    Check("練習1-1 MinOneDamage(10, 10)", () => Practice.MinOneDamage(10, 10), 1);
    Check("練習1-2 FloorHpToZero(-15)", () => Practice.FloorHpToZero(-15), 0);
    Check("練習1-2 FloorHpToZero(0)", () => Practice.FloorHpToZero(0), 0);
    Check("練習1-2 FloorHpToZero(42)", () => Practice.FloorHpToZero(42), 42);
}

void RunP2()
{
    Check("練習2-1 EnemyReaction(1)", () => Practice.EnemyReaction(1), "攻撃");
    Check("練習2-1 EnemyReaction(3)", () => Practice.EnemyReaction(3), "追いかける");
    Check("練習2-1 EnemyReaction(5)", () => Practice.EnemyReaction(5), "追いかける");
    Check("練習2-1 EnemyReaction(6)", () => Practice.EnemyReaction(6), "うろうろする");
    Check("練習2-2 ClampHp(-20, 100)", () => Practice.ClampHp(-20, 100), 0);
    Check("練習2-2 ClampHp(130, 100)", () => Practice.ClampHp(130, 100), 100);
    Check("練習2-2 ClampHp(70, 100)", () => Practice.ClampHp(70, 100), 70);
}

void RunP3()
{
    Check("練習3-1 CanBuy(500, 300, false)", () => Practice.CanBuy(500, 300, false), true);
    Check("練習3-1 CanBuy(300, 300, false)", () => Practice.CanBuy(300, 300, false), true);
    Check("練習3-1 CanBuy(500, 300, true)", () => Practice.CanBuy(500, 300, true), false);
    Check("練習3-1 CanBuy(100, 300, false)", () => Practice.CanBuy(100, 300, false), false);
    Check("練習3-2 IsLowAverageHp(25, 3)", () => Practice.IsLowAverageHp(25, 3), true);
    Check("練習3-2 IsLowAverageHp(30, 3)", () => Practice.IsLowAverageHp(30, 3), false);
    Check("練習3-2 IsLowAverageHp(0, 0)", () => Practice.IsLowAverageHp(0, 0), false);
}

void RunP4()
{
    Check("練習4-1 DashSpeed(true)", () => Practice.DashSpeed(true), 10);
    Check("練習4-1 DashSpeed(false)", () => Practice.DashSpeed(false), 5);
    Check("練習4-2 PauseLabel(true)", () => Practice.PauseLabel(true), "状態: ポーズ中");
    Check("練習4-2 PauseLabel(false)", () => Practice.PauseLabel(false), "状態: プレイ中");
}

void RunP5()
{
    Check("練習5-1 ItemName(1)", () => Practice.ItemName(1), "ポーション");
    Check("練習5-1 ItemName(2)", () => Practice.ItemName(2), "エーテル");
    Check("練習5-1 ItemName(3)", () => Practice.ItemName(3), "エリクサー");
    Check("練習5-1 ItemName(9)", () => Practice.ItemName(9), "？？？");
    Check("練習5-2 StageTheme(1)", () => Practice.StageTheme(1), "前半のテーマ");
    Check("練習5-2 StageTheme(2)", () => Practice.StageTheme(2), "前半のテーマ");
    Check("練習5-2 StageTheme(3)", () => Practice.StageTheme(3), "ボスのテーマ");
    Check("練習5-2 StageTheme(9)", () => Practice.StageTheme(9), "通常のテーマ");
}

void RunP6()
{
    Check("練習6-1 StageBgm(1)", () => Practice.StageBgm(1), "草原のテーマ");
    Check("練習6-1 StageBgm(2)", () => Practice.StageBgm(2), "洞窟のテーマ");
    Check("練習6-1 StageBgm(5)", () => Practice.StageBgm(5), "通常のテーマ");
    Check("練習6-2 DifficultyLabel(12)", () => Practice.DifficultyLabel(12), "強敵");
    Check("練習6-2 DifficultyLabel(10)", () => Practice.DifficultyLabel(10), "強敵");
    Check("練習6-2 DifficultyLabel(5)", () => Practice.DifficultyLabel(5), "普通");
    Check("練習6-2 DifficultyLabel(4)", () => Practice.DifficultyLabel(4), "弱敵");
}

void RunP7()
{
    Check("練習7-1 GameOverMessage(0)", () => Practice.GameOverMessage(0), "ゲームオーバー");
    Check("練習7-1 GameOverMessage(-5)", () => Practice.GameOverMessage(-5), "ゲームオーバー");
    Check("練習7-1 GameOverMessage(10)", () => Practice.GameOverMessage(10), "プレイ続行");
}

void RunP8()
{
    Check("練習8-1 MinOneDamageWithMath(30, 12)", () => Practice.MinOneDamageWithMath(30, 12), 18);
    Check("練習8-1 MinOneDamageWithMath(10, 50)", () => Practice.MinOneDamageWithMath(10, 50), 1);
    Check("練習8-2 CapHpWithMath(130, 100)", () => Practice.CapHpWithMath(130, 100), 100);
    Check("練習8-2 CapHpWithMath(70, 100)", () => Practice.CapHpWithMath(70, 100), 70);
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
    Check("演習1 FinalDamage(15, true)", () => Exercises.FinalDamage(15, true), 30);
    Check("演習1 FinalDamage(15, false)", () => Exercises.FinalDamage(15, false), 15);
    Check("演習1 FinalDamage(0, true)", () => Exercises.FinalDamage(0, true), 0);
}

void RunEx2()
{
    Check("演習2 Rank(1200)", () => Exercises.Rank(1200), "S");
    Check("演習2 Rank(1000)", () => Exercises.Rank(1000), "S");
    Check("演習2 Rank(500)", () => Exercises.Rank(500), "A");
    Check("演習2 Rank(499)", () => Exercises.Rank(499), "B");
    Check("演習2 Rank(100)", () => Exercises.Rank(100), "B");
    Check("演習2 Rank(99)", () => Exercises.Rank(99), "C");
}

void RunEx3()
{
    Check("演習3 CanAttack(50, false, 10)", () => Exercises.CanAttack(50, false, 10), true);
    Check("演習3 CanAttack(1, false, 20)", () => Exercises.CanAttack(1, false, 20), true);
    Check("演習3 CanAttack(0, false, 10)", () => Exercises.CanAttack(0, false, 10), false);
    Check("演習3 CanAttack(50, true, 10)", () => Exercises.CanAttack(50, true, 10), false);
    Check("演習3 CanAttack(50, false, 9)", () => Exercises.CanAttack(50, false, 9), false);
}

void RunEx4()
{
    CheckFloat("演習4 MoveSpeed(\"dash\")", () => Exercises.MoveSpeed("dash"), 8.5f);
    CheckFloat("演習4 MoveSpeed(\"walk\")", () => Exercises.MoveSpeed("walk"), 4.0f);
    CheckFloat("演習4 MoveSpeed(\"crouch\")", () => Exercises.MoveSpeed("crouch"), 1.5f);
    CheckFloat("演習4 MoveSpeed(\"unknown\")", () => Exercises.MoveSpeed("unknown"), 0.0f);
}

void RunEx5()
{
    Check("演習5 HpBarColor(80, 100)", () => Exercises.HpBarColor(80, 100), "green");
    Check("演習5 HpBarColor(51, 100)", () => Exercises.HpBarColor(51, 100), "green");
    Check("演習5 HpBarColor(50, 100)", () => Exercises.HpBarColor(50, 100), "yellow");
    Check("演習5 HpBarColor(1, 3)", () => Exercises.HpBarColor(1, 3), "yellow");
    Check("演習5 HpBarColor(20, 100)", () => Exercises.HpBarColor(20, 100), "red");
    Check("演習5 HpBarColor(0, 100)", () => Exercises.HpBarColor(0, 100), "red");
    Check("演習5 HpBarColor(0, 0)", () => Exercises.HpBarColor(0, 0), "red");
}

void RunEx6()
{
    Check("演習6 CanJump(true, true, 0, 1)", () => Exercises.CanJump(true, true, 0, 1), false);
    Check("演習6 CanJump(false, true, 0, 1)", () => Exercises.CanJump(false, true, 0, 1), true);
    Check("演習6 CanJump(false, true, 5, 1)", () => Exercises.CanJump(false, true, 5, 1), true);
    Check("演習6 CanJump(false, false, 0, 1)", () => Exercises.CanJump(false, false, 0, 1), true);
    Check("演習6 CanJump(false, false, 1, 1)", () => Exercises.CanJump(false, false, 1, 1), false);
    Check("演習6 CanJump(false, false, 1, 2)", () => Exercises.CanJump(false, false, 1, 2), true);
    Check("演習6 CanJump(false, false, 0, 0)", () => Exercises.CanJump(false, false, 0, 0), false);
}

void RunEx7()
{
    Check("演習7 CountdownText(0)", () => Exercises.CountdownText(0), "TIME UP");
    Check("演習7 CountdownText(-3)", () => Exercises.CountdownText(-3), "TIME UP");
    Check("演習7 CountdownText(5)", () => Exercises.CountdownText(5), "00:05!");
    Check("演習7 CountdownText(10)", () => Exercises.CountdownText(10), "00:10!");
    Check("演習7 CountdownText(11)", () => Exercises.CountdownText(11), "00:11");
    Check("演習7 CountdownText(125)", () => Exercises.CountdownText(125), "02:05");
}

void RunEx8()
{
    Check("演習8 ReceiveDamage(100, 30, 10, false, true)", () => Exercises.ReceiveDamage(100, 30, 10, false, true), 100);
    Check("演習8 ReceiveDamage(100, 30, 10, false, false)", () => Exercises.ReceiveDamage(100, 30, 10, false, false), 80);
    Check("演習8 ReceiveDamage(100, 30, 10, true, false)", () => Exercises.ReceiveDamage(100, 30, 10, true, false), 90);
    Check("演習8 ReceiveDamage(100, 10, 50, false, false)", () => Exercises.ReceiveDamage(100, 10, 50, false, false), 99);
    Check("演習8 ReceiveDamage(100, 10, 50, true, false)", () => Exercises.ReceiveDamage(100, 10, 50, true, false), 99);
    Check("演習8 ReceiveDamage(15, 30, 10, false, false)", () => Exercises.ReceiveDamage(15, 30, 10, false, false), 0);
    Check("演習8 ReceiveDamage(10, 30, 10, true, false)", () => Exercises.ReceiveDamage(10, 30, 10, true, false), 0);
}

void RunEx9()
{
    Check("演習9 BossAction(0, 100, 3, 1, false)", () => Exercises.BossAction(0, 100, 3, 1, false), "ダウン");
    Check("演習9 BossAction(50, 0, 1, 1, false)", () => Exercises.BossAction(50, 0, 1, 1, false), "ダウン");
    Check("演習9 BossAction(30, 100, 3, 1, false)", () => Exercises.BossAction(30, 100, 3, 1, false), "怒り状態へ移行");
    Check("演習9 BossAction(30, 100, 3, 1, true)", () => Exercises.BossAction(30, 100, 3, 1, true), "超必殺技");
    Check("演習9 BossAction(80, 100, 3, 10, false)", () => Exercises.BossAction(80, 100, 3, 10, false), "必殺技");
    Check("演習9 BossAction(80, 100, 0, 1, false)", () => Exercises.BossAction(80, 100, 0, 1, false), "近接攻撃");
    Check("演習9 BossAction(80, 100, 2, 2, false)", () => Exercises.BossAction(80, 100, 2, 2, false), "近接攻撃");
    Check("演習9 BossAction(80, 100, 2, 6, false)", () => Exercises.BossAction(80, 100, 2, 6, false), "遠距離攻撃");
    Check("演習9 BossAction(80, 100, 2, 7, false)", () => Exercises.BossAction(80, 100, 2, 7, false), "接近");
}

void PrintUsage()
{
    Console.WriteLine("使い方:");
    Console.WriteLine("  dotnet run              練習問題と総合演習をすべて採点");
    Console.WriteLine("  dotnet run -- p         練習問題をすべて採点（practice も可）");
    Console.WriteLine("  dotnet run -- p1        第1節の練習問題だけを採点（p1〜p8）");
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
