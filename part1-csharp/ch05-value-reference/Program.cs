// 採点プログラム。演習を解くためにこのファイルを読む必要はありません。
// （`() => ...` の書き方はラムダ式と呼ばれ、第8章で扱います）
//
// 使い方:
//   dotnet run              練習問題＋総合演習のすべてを採点
//   dotnet run -- p         練習問題をすべて採点（practice でも可）
//   dotnet run -- p1        第1節の練習問題だけを採点（p1〜p8）
//   dotnet run -- ex        総合演習をすべて採点（exercises でも可）
//   dotnet run -- ex1       演習1だけを採点（ex1〜ex9）

using System;
using System.Collections.Generic;

int passed = 0;
int total = 0;

if (args.Length > 1)
{
    PrintUsage();
    Environment.ExitCode = 1;
    return;
}

if (args.Length == 0)
{
    Console.WriteLine("=== 第5章 練習問題＋総合演習の採点 ===");
    Console.WriteLine();
    Console.WriteLine("--- 練習問題（Practice.cs） ---");
    RunAllPractice();
    int practicePassed = passed;
    int practiceTotal = total;

    Console.WriteLine();
    Console.WriteLine("--- 総合演習（Exercises.cs） ---");
    RunAllExercises();
    int exPassed = passed - practicePassed;
    int exTotal = total - practiceTotal;

    Console.WriteLine();
    Console.WriteLine($"練習問題: {practicePassed} / {practiceTotal}");
    Console.WriteLine($"総合演習: {exPassed} / {exTotal}");
    Console.WriteLine($"合計:     {passed} / {total}");
    if (passed == total)
    {
        Console.WriteLine("全問正解です。README 末尾の「確認クイズ」を解いたら第6章へ進んでください。");
    }
    return;
}

string target = args[0].ToLowerInvariant();

switch (target)
{
    case "p":
    case "practice":
        Console.WriteLine("=== 第5章 練習問題の採点 ===");
        Console.WriteLine();
        RunAllPractice();
        PrintSingleSummary("練習問題");
        break;
    case "p1":
        Console.WriteLine("=== 第5章 練習1（第1節）の採点 ===");
        Console.WriteLine();
        TestP1();
        PrintSingleSummary("練習1");
        break;
    case "p2":
        Console.WriteLine("=== 第5章 練習2（第2節）の採点 ===");
        Console.WriteLine();
        TestP2();
        PrintSingleSummary("練習2");
        break;
    case "p3":
        Console.WriteLine("=== 第5章 練習3（第3節）の採点 ===");
        Console.WriteLine();
        TestP3();
        PrintSingleSummary("練習3");
        break;
    case "p4":
        Console.WriteLine("=== 第5章 練習4（第4節）の採点 ===");
        Console.WriteLine();
        TestP4();
        PrintSingleSummary("練習4");
        break;
    case "p5":
        Console.WriteLine("=== 第5章 練習5（第5節）の採点 ===");
        Console.WriteLine();
        TestP5();
        PrintSingleSummary("練習5");
        break;
    case "p6":
        Console.WriteLine("=== 第5章 練習6（第6節）の採点 ===");
        Console.WriteLine();
        TestP6();
        PrintSingleSummary("練習6");
        break;
    case "p7":
        Console.WriteLine("=== 第5章 練習7（第7節）の採点 ===");
        Console.WriteLine();
        TestP7();
        PrintSingleSummary("練習7");
        break;
    case "p8":
        Console.WriteLine("=== 第5章 練習8（第8節）の採点 ===");
        Console.WriteLine();
        TestP8();
        PrintSingleSummary("練習8");
        break;
    case "ex":
    case "exercises":
        Console.WriteLine("=== 第5章 総合演習の採点 ===");
        Console.WriteLine();
        RunAllExercises();
        PrintSingleSummary("総合演習");
        break;
    case "ex1":
        Console.WriteLine("=== 第5章 演習1の採点 ===");
        Console.WriteLine();
        TestEx1();
        PrintSingleSummary("演習1");
        break;
    case "ex2":
        Console.WriteLine("=== 第5章 演習2の採点 ===");
        Console.WriteLine();
        TestEx2();
        PrintSingleSummary("演習2");
        break;
    case "ex3":
        Console.WriteLine("=== 第5章 演習3の採点 ===");
        Console.WriteLine();
        TestEx3();
        PrintSingleSummary("演習3");
        break;
    case "ex4":
        Console.WriteLine("=== 第5章 演習4の採点 ===");
        Console.WriteLine();
        TestEx4();
        PrintSingleSummary("演習4");
        break;
    case "ex5":
        Console.WriteLine("=== 第5章 演習5の採点 ===");
        Console.WriteLine();
        TestEx5();
        PrintSingleSummary("演習5");
        break;
    case "ex6":
        Console.WriteLine("=== 第5章 演習6の採点 ===");
        Console.WriteLine();
        TestEx6();
        PrintSingleSummary("演習6");
        break;
    case "ex7":
        Console.WriteLine("=== 第5章 演習7の採点 ===");
        Console.WriteLine();
        TestEx7();
        PrintSingleSummary("演習7");
        break;
    case "ex8":
        Console.WriteLine("=== 第5章 演習8の採点 ===");
        Console.WriteLine();
        TestEx8();
        PrintSingleSummary("演習8");
        break;
    case "ex9":
        Console.WriteLine("=== 第5章 演習9の採点 ===");
        Console.WriteLine();
        TestEx9();
        PrintSingleSummary("演習9");
        break;
    default:
        Console.WriteLine($"不明な引数です: {args[0]}");
        Console.WriteLine();
        PrintUsage();
        Environment.ExitCode = 1;
        break;
}

void RunAllPractice()
{
    TestP1();
    TestP2();
    TestP3();
    TestP4();
    TestP5();
    TestP6();
    TestP7();
    TestP8();
}

void RunAllExercises()
{
    TestEx1();
    TestEx2();
    TestEx3();
    TestEx4();
    TestEx5();
    TestEx6();
    TestEx7();
    TestEx8();
    TestEx9();
}

// ===== 練習問題のテスト =====

void TestP1()
{
    Check("練習1 (a) int の分類", () => Practice.P1a, "値型");
    Check("練習1 (b) Enemy（class）の分類", () => Practice.P1b, "参照型");
    Check("練習1 (c) Vec2（struct）の分類", () => Practice.P1c, "値型");
    Check("練習1 (d) int[]（配列）の分類", () => Practice.P1d, "参照型");
    Check("練習1 (e) string の分類", () => Practice.P1e, "参照型");
}

void TestP2()
{
    int a = 10;
    int b = a;
    b = 25;
    Check("練習2 (a) int を代入したあと b を変えた → a", () => Practice.P2a, a);

    Enemy x = new Enemy("スライム", 30);
    Enemy y = x;
    y.TakeDamage(10);
    Check("練習2 (b) Enemy を代入したあと y にダメージ → x.Hp", () => Practice.P2b, x.Hp);

    Vec2 p = new Vec2(3f, 4f);
    Vec2 q = p;
    q.X = 9f;
    Check("練習2 (c) Vec2 を代入したあと q.X を変えた → p.X", () => Practice.P2c, p.X);

    int[] arr = { 1, 2, 3 };
    int[] other = arr;
    other[0] = 99;
    Check("練習2 (d) 配列を代入したあと other[0] を変えた → arr[0]", () => Practice.P2d, arr[0]);

    int[] src = { 10, 20, 30 };
    int[] copy = null;
    Run(() => { copy = Practice.CopyInts(src); });
    Check("練習2 (e) CopyInts の長さ", () => copy.Length, 3);
    Check("練習2 (e) CopyInts の要素", () => $"{copy[0]} {copy[1]} {copy[2]}", "10 20 30");
    Check("練習2 (e) コピーは別配列（参照が異なる）", () => copy != null && !ReferenceEquals(copy, src), true);
    Check("練習2 (e) コピーの [0] を変えても元は 10 のまま", () => { copy[0] = 99; return src[0]; }, 10);
    Check("練習2 (e) 空配列のコピー", () => Practice.CopyInts(new int[0]).Length, 0);
}

void TestP3()
{
    Enemy s1 = new Enemy("スライム", 30);
    HitPractice(s1);
    Check("練習3 (a) Hit(s) のあと → s.Hp", () => Practice.P3a, s1.Hp);

    Enemy s2 = new Enemy("スライム", 30);
    ReplacePractice(s2);
    Check("練習3 (b) Replace(s) のあと → s.MaxHp", () => Practice.P3b, s2.MaxHp);

    int totalScore = 50;
    AddScorePractice(ref totalScore, 100);
    Check("練習3 (c) AddScore(ref total, 100) のあと → total", () => Practice.P3c, totalScore);

    Enemy slime = new Enemy("スライム", 30);
    slime.TakeDamage(20);
    Check("練習3 (d) Hp 10/30 に HealEnemy(15) → Hp 25", () =>
    {
        Practice.HealEnemy(slime, 15);
        return slime.Hp;
    }, 25);
    Check("練習3 (d) Hp 25/30 に HealEnemy(20) → MaxHp 30 で止まる", () =>
    {
        Practice.HealEnemy(slime, 20);
        return slime.Hp;
    }, 30);
    Check("練習3 (d) HealEnemy(slime, -5) → 変化なし", () =>
    {
        slime.TakeDamage(10);
        Practice.HealEnemy(slime, -5);
        return slime.Hp;
    }, 20);
    Check("練習3 (d) HealEnemy(null, 10) → 例外なし", () =>
    {
        Practice.HealEnemy(null, 10);
        return true;
    }, true);
}

void TestP4()
{
    Transform2D t = new Transform2D();
    t.Position = new Vec2(1f, 2f);
    Check("練習4 (a) (1, 2) → SetPositionX(t, 5f)", () =>
    {
        Practice.SetPositionX(t, 5f);
        return t.Position;
    }, new Vec2(5f, 2f));
    Check("練習4 (a) null を渡しても例外が出ない", () =>
    {
        Practice.SetPositionX(null, 5f);
        return true;
    }, true);

    Transform2D t2 = new Transform2D();
    t2.Position = new Vec2(1f, 2f);
    Check("練習4 (b) (1, 2) → MoveRight(t2, 3f) → (4, 2)", () =>
    {
        Practice.MoveRight(t2, 3f);
        return t2.Position;
    }, new Vec2(4f, 2f));
    Check("練習4 (b) null を渡しても例外が出ない", () =>
    {
        Practice.MoveRight(null, 3f);
        return true;
    }, true);
}

void TestP5()
{
    Enemy s = new Enemy("スライム", 30);
    Enemy g = new Enemy("ゴブリン", 50);
    List<Enemy> list = new List<Enemy> { s, null, g };
    Check("練習5 (a) DamageAll で全敵に 10 ダメージ", () =>
    {
        Practice.DamageAll(list, 10);
        return $"{s.Hp} {g.Hp}";
    }, "20 40");
    Check("練習5 (a) null リストでも例外が出ない", () =>
    {
        Practice.DamageAll(null, 10);
        return true;
    }, true);

    int[] nums = { 10, 20, 30 };
    Check("練習5 (b) ResetAllToZero で全要素を 0 にする", () =>
    {
        Practice.ResetAllToZero(nums);
        return $"{nums[0]} {nums[1]} {nums[2]}";
    }, "0 0 0");
    Check("練習5 (b) null 配列でも例外が出ない", () =>
    {
        Practice.ResetAllToZero(null);
        return true;
    }, true);
}

void TestP6()
{
    Check("練習6 (a) 別オブジェクトどうしの == 予想", () => Practice.P6a, "False");
    Check("練習6 (b) 同一オブジェクトへの参照どうしの == 予想", () => Practice.P6b, "True");
    Check("練習6 (c) string の値等価 == 予想", () => Practice.P6c, "True");

    Enemy a = new Enemy("スライム", 30);
    Enemy b = new Enemy("スライム", 30);
    Enemy c = a;
    Check("練習6 (d) IsTargetHit(a, c) → true（同一オブジェクト）", () => Practice.IsTargetHit(a, c), true);
    Check("練習6 (d) IsTargetHit(a, b) → false（別オブジェクト）", () => Practice.IsTargetHit(a, b), false);
    Check("練習6 (d) IsTargetHit(null, null) → false", () => Practice.IsTargetHit(null, null), false);
}

void TestP7()
{
    Check("練習7 (a) GetNameOrDefault(スライム) → \"スライム\"", () => Practice.GetNameOrDefault(new Enemy("スライム", 30)), "スライム");
    Check("練習7 (a) GetNameOrDefault(null) → \"なし\"", () => Practice.GetNameOrDefault(null), "なし");

    Enemy s = new Enemy("スライム", 30);
    Check("練習7 (b) SafeTakeDamage(スライム, 12) → Hp 18", () =>
    {
        Practice.SafeTakeDamage(s, 12);
        return s.Hp;
    }, 18);
    Check("練習7 (b) SafeTakeDamage(null, 12) → 例外なし", () =>
    {
        Practice.SafeTakeDamage(null, 12);
        return true;
    }, true);
}

void TestP8()
{
    Enemy alive = new Enemy("スライム", 30);
    Enemy dead1 = new Enemy("ゴブリン", 50);
    dead1.TakeDamage(50);
    Enemy dead2 = new Enemy("コウモリ", 12);
    dead2.TakeDamage(12);
    List<Enemy> list = new List<Enemy> { alive, null, dead1, dead2 };

    Check("練習8 (a) FindFirstDead → 最初の倒れた敵の参照そのもの", () => ReferenceEquals(Practice.FindFirstDead(list), dead1), true);
    Check("練習8 (a) 倒れた敵がいない → null", () => Practice.FindFirstDead(new List<Enemy> { alive }) == null, true);
    Check("練習8 (a) null リスト → null", () => Practice.FindFirstDead(null) == null, true);

    Check("練習8 (b) GetFirstDeadName(list) → \"ゴブリン\"", () => Practice.GetFirstDeadName(list), "ゴブリン");
    Check("練習8 (b) 倒れた敵がいないとき → \"なし\"", () => Practice.GetFirstDeadName(new List<Enemy> { alive }), "なし");
    Check("練習8 (b) null リスト → \"なし\"", () => Practice.GetFirstDeadName(null), "なし");
}

// ===== 総合演習のテスト =====

void TestEx1()
{
    int[] source = { 10, 20, 30 };
    int[] copy = null;
    Run(() => { copy = Exercises.CopyArray(source); });
    Check("演習1 { 10, 20, 30 } のコピーの長さ", () => copy.Length, 3);
    Check("演習1 コピーの要素", () => $"{copy[0]} {copy[1]} {copy[2]}", "10 20 30");
    Check("演習1 コピーは元とは別配列", () => copy != null && !ReferenceEquals(copy, source), true);
    Check("演習1 コピーを書き換えても source[0] は 10 のまま", () => { copy[0] = 99; return source[0]; }, 10);
    Check("演習1 空配列のコピー", () => Exercises.CopyArray(new int[0]).Length, 0);
    Check("演習1 null → 長さ 0 の新しい配列", () => Exercises.CopyArray(null).Length, 0);
}

void TestEx2()
{
    Check("演習2 [Hp 30, null, Hp 0, Hp 12] → 2", () => Exercises.CountAlive(Party(30, null, 0, 12)), 2);
    Check("演習2 [null, null] → 0", () => Exercises.CountAlive(Party(null, null)), 0);
    Check("演習2 [Hp 5, Hp 5, Hp 5] → 3", () => Exercises.CountAlive(Party(5, 5, 5)), 3);
    Check("演習2 [] → 0", () => Exercises.CountAlive(Party()), 0);
    Check("演習2 List そのものが null → 0", () => Exercises.CountAlive(null), 0);
}

void TestEx3()
{
    Transform2D t = new Transform2D();
    t.Position = new Vec2(1f, 2f);
    Check("演習3 (1, 2) → MoveBy(3, -1) → (4, 1)", () =>
    {
        Exercises.MoveBy(t, 3f, -1f);
        return t.Position;
    }, new Vec2(4f, 1f));
    Check("演習3 (4, 1) → MoveBy(-4, 5) → (0, 6)", () =>
    {
        Exercises.MoveBy(t, -4f, 5f);
        return t.Position;
    }, new Vec2(0f, 6f));
    Check("演習3 t が null でも例外が出ない", () =>
    {
        Exercises.MoveBy(null, 1f, 1f);
        return true;
    }, true);
}

void TestEx4()
{
    Enemy slime = new Enemy("スライム", 30);
    Enemy goblin1 = new Enemy("ゴブリン", 50);
    Enemy goblin2 = new Enemy("ゴブリン", 50);
    List<Enemy> list = new List<Enemy> { slime, null, goblin1, goblin2 };
    Check("演習4 \"ゴブリン\" → 最初のゴブリンと同一参照", () => ReferenceEquals(Exercises.FindByName(list, "ゴブリン"), goblin1), true);
    Check("演習4 \"スライム\" → スライムと同一参照", () => ReferenceEquals(Exercises.FindByName(list, "スライム"), slime), true);
    Check("演習4 \"ボス\" → null", () => Exercises.FindByName(list, "ボス") == null, true);
    Check("演習4 list が null → null", () => Exercises.FindByName(null, "スライム") == null, true);
    Check("演習4 name が null → null", () => Exercises.FindByName(list, null) == null, true);
    Check("演習4 見つけた敵にダメージ → List 内のゴブリンの Hp も減る", () =>
    {
        Exercises.FindByName(list, "ゴブリン").TakeDamage(20);
        return goblin1.Hp;
    }, 30);
}

void TestEx5()
{
    Enemy slimeA = new Enemy("スライム", 30);
    Enemy slimeB = new Enemy("スライム", 30);
    Check("演習5 同一オブジェクトに damage 10 → true かつ Hp 20", () =>
    {
        bool ok = Exercises.DamageIfSame(slimeA, slimeA, 10);
        return $"{ok}:{slimeA.Hp}";
    }, "True:20");
    Check("演習5 同名でも別オブジェクト → false かつ Hp 変わらない", () =>
    {
        bool ok = Exercises.DamageIfSame(slimeA, slimeB, 10);
        return $"{ok}:{slimeA.Hp}:{slimeB.Hp}";
    }, "False:20:30");
    Check("演習5 damage <= 0 → false かつ Hp 変わらない", () =>
    {
        bool ok = Exercises.DamageIfSame(slimeA, slimeA, 0);
        return $"{ok}:{slimeA.Hp}";
    }, "False:20");
    Check("演習5 すでに倒れている敵 → false", () =>
    {
        slimeA.TakeDamage(20);
        return Exercises.DamageIfSame(slimeA, slimeA, 5);
    }, false);
    Check("演習5 null を渡しても false（例外なし）", () =>
    {
        return Exercises.DamageIfSame(null, null, 10) || Exercises.DamageIfSame(slimeB, null, 10);
    }, false);
}

void TestEx6()
{
    Enemy slime = new Enemy("スライム", 30);
    slime.TakeDamage(20);
    Enemy deadGoblin = new Enemy("ゴブリン", 50);
    deadGoblin.TakeDamage(50);
    Enemy bat = new Enemy("コウモリ", 12);
    bat.TakeDamage(2);
    List<Enemy> list = new List<Enemy> { slime, null, deadGoblin, bat };

    Check("演習6 HealAllAlive(list, 5) → 回復対象は 2 体", () => Exercises.HealAllAlive(list, 5), 2);
    Check("演習6 → スライムは 15、ゴブリンは 0 のまま、コウモリは 12 で止まる",
        () => $"{slime.Hp} {deadGoblin.Hp} {bat.Hp}", "15 0 12");
    Check("演習6 amount <= 0 → 0 を返し Hp 変わらない", () =>
    {
        int count = Exercises.HealAllAlive(list, 0);
        return $"{count}:{slime.Hp}";
    }, "0:15");
    Check("演習6 enemies が null → 0", () => Exercises.HealAllAlive(null, 5), 0);
}

void TestEx7()
{
    Enemy deadSlime = new Enemy("スライム", 30);
    deadSlime.TakeDamage(30);
    List<Enemy> list = new List<Enemy>
    {
        new Enemy("スライム", 30),
        new Enemy("スライム", 10),
        deadSlime,
        null,
        new Enemy("ゴブリン", 50),
    };
    Dictionary<string, int> counts = null;
    Run(() => { counts = Exercises.CountAliveByName(list); });
    Check("演習7 登録されたキーの数", () => counts.Count, 2);
    Check("演習7 \"スライム\" の生存数（倒れた1体は除外）", () => counts["スライム"], 2);
    Check("演習7 \"ゴブリン\" の生存数", () => counts["ゴブリン"], 1);
    Check("演習7 \"ボス\" は未登録", () => counts.ContainsKey("ボス"), false);
    Check("演習7 空リスト → 空の Dictionary", () => Exercises.CountAliveByName(new List<Enemy>()).Count, 0);
    Check("演習7 null → 空の Dictionary", () => Exercises.CountAliveByName(null).Count, 0);
}

void TestEx8()
{
    Turret turret = new Turret();
    Check("演習8 new Turret() → HasTarget", () => turret.HasTarget, false);
    Check("演習8 狙う敵がいないとき Fire(10)", () => turret.Fire(10), false);

    Enemy slime = new Enemy("スライム", 30);
    Check("演習8 SetTarget(スライム) → HasTarget", () => { turret.SetTarget(slime); return turret.HasTarget; }, true);
    Check("演習8 Target は渡したスライムと同一参照", () => ReferenceEquals(turret.Target, slime), true);
    Check("演習8 Fire(10) の戻り値", () => turret.Fire(10), true);
    Check("演習8 Fire(10) のあと slime.Hp == 20", () => slime.Hp, 20);
    Check("演習8 Fire(0) の戻り値（撃たない）", () => turret.Fire(0), false);
    Check("演習8 Fire(-5) のあとも slime.Hp == 20", () => { turret.Fire(-5); return slime.Hp; }, 20);
    Check("演習8 Fire(0) のあとも狙い続けている", () => turret.HasTarget, true);
    Check("演習8 Fire(25) で倒す → true", () => turret.Fire(25), true);
    Check("演習8 倒したあとの slime.Hp == 0", () => slime.Hp, 0);
    Check("演習8 倒したあとの Target は null", () => turret.Target == null, true);
    Check("演習8 倒したあと Fire(10) → false", () => turret.Fire(10), false);

    Check("演習8 SetTarget(null) → HasTarget", () => { turret.SetTarget(null); return turret.HasTarget; }, false);
    Enemy dead = new Enemy("ゴブリン", 50);
    dead.Hp = 0;
    Check("演習8 倒れている敵を SetTarget → Target は null", () => { turret.SetTarget(dead); return turret.Target == null; }, true);

    Enemy bat = new Enemy("コウモリ", 10);
    Turret t1 = new Turret();
    Turret t2 = new Turret();
    Run(() => { t1.SetTarget(bat); t2.SetTarget(bat); });
    Check("演習8 2台で同じコウモリを狙い、t1 が Fire(10) で倒す", () => t1.Fire(10), true);
    Check("演習8 → t2.HasTarget（同じコウモリが倒れている）", () => t2.HasTarget, false);
    Check("演習8 → t2.Fire(5) → false", () => t2.Fire(5), false);
    Check("演習8 → t2.Fire(5) のあと t2.Target は null", () => t2.Target == null, true);

    Enemy e1 = new Enemy("スライム", 30);
    Enemy e2 = new Enemy("ゴブリン", 50);
    Turret t3 = new Turret();
    Check("演習8 SetTarget を2回呼ぶと後の敵に切り替わる",
        () => { t3.SetTarget(e1); t3.SetTarget(e2); t3.Fire(10); return $"{e1.Hp} {e2.Hp}"; }, "30 40");
}

void TestEx9()
{
    PlayerState player = new PlayerState();
    player.Hp = 80;
    player.Position = new Vec2(3f, 4f);
    player.Items.Add("鍵");

    PlayerState save = null;
    Run(() => { save = player.Clone(); });
    Check("演習9 Clone() は null ではない", () => save != null, true);
    Check("演習9 Clone() は元とは別オブジェクト", () => save != null && !ReferenceEquals(save, player), true);
    Check("演習9 Clone() の Hp", () => save.Hp, 80);
    Check("演習9 Clone() の Position", () => save.Position, new Vec2(3f, 4f));
    Check("演習9 Clone() の Items", () => string.Join(",", save.Items), "鍵");
    Check("演習9 Clone() の Items は別 List", () => save.Items != null && !ReferenceEquals(save.Items, player.Items), true);

    Run(() =>
    {
        player.Hp = 10;
        player.Position = new Vec2(9f, 9f);
        player.Items.Add("剣");
    });
    Check("演習9 元の Hp 変更後も save.Hp は 80", () => save.Hp, 80);
    Check("演習9 元の Position 変更後も save.Position は (3, 4)", () => save.Position, new Vec2(3f, 4f));
    Check("演習9 元に \"剣\" を追加後も save.Items は \"鍵\"", () => string.Join(",", save.Items), "鍵");

    Check("演習9 RestoreFrom(save) で Hp・Position・Items が戻る", () =>
    {
        player.RestoreFrom(save);
        return $"{player.Hp} {player.Position} {string.Join(",", player.Items)}";
    }, "80 (3, 4) 鍵");
    Check("演習9 RestoreFrom 後も player.Items と save.Items は別 List", () =>
    {
        player.Items.Add("盾");
        return string.Join(",", save.Items);
    }, "鍵");
    Check("演習9 RestoreFrom(null) は何もしない", () =>
    {
        player.RestoreFrom(null);
        return player.Hp;
    }, 80);

    PlayerState nullItems = new PlayerState();
    nullItems.Items = null;
    Check("演習9 Items が null の PlayerState を Clone → 空 List", () => nullItems.Clone().Items.Count, 0);
}

// ===== 採点用ヘルパー =====

void HitPractice(Enemy e)
{
    e.TakeDamage(8);
}

void ReplacePractice(Enemy e)
{
    e = new Enemy("ボス", 500);
}

void AddScorePractice(ref int score, int points)
{
    score += points;
}

List<Enemy> Party(params int?[] hps)
{
    List<Enemy> list = new List<Enemy>();
    for (int i = 0; i < hps.Length; i++)
    {
        if (hps[i] == null)
        {
            list.Add(null);
        }
        else
        {
            Enemy e = new Enemy($"敵{i}", 1000);
            e.Hp = hps[i].Value;
            list.Add(e);
        }
    }
    return list;
}

void PrintSingleSummary(string label)
{
    Console.WriteLine();
    Console.WriteLine($"{label} の結果: {passed} / {total}");
    if (passed == total)
    {
        Console.WriteLine("すべて正解です。");
    }
}

void PrintUsage()
{
    Console.WriteLine("使い方:");
    Console.WriteLine("  dotnet run              練習問題＋総合演習のすべてを採点");
    Console.WriteLine("  dotnet run -- p         練習問題をすべて採点（practice も可）");
    Console.WriteLine("  dotnet run -- p1        第1節の練習問題だけを採点（p1〜p8）");
    Console.WriteLine("  dotnet run -- ex        総合演習をすべて採点（exercises も可）");
    Console.WriteLine("  dotnet run -- ex1       演習1だけを採点（ex1〜ex9）");
}

void Run(Action action)
{
    try
    {
        action();
    }
    catch (Exception)
    {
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
