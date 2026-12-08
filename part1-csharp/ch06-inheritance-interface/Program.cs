// 採点プログラム。演習を解くためにこのファイルを読む必要はありません。
// （`() => ...` の書き方はラムダ式と呼ばれ、第8章で扱います）
//
// 使い方:
//   dotnet run              練習問題＋総合演習のすべてを採点
//   dotnet run -- p         練習問題をすべて採点（practice でも可）
//   dotnet run -- p1        第1節の練習問題だけを採点（p1〜p6）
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
    Console.WriteLine("=== 第6章 練習問題＋総合演習の採点 ===");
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
        Console.WriteLine("全問正解です。README 末尾の「確認クイズ」を解いたら第7章へ進んでください。");
    }
    return;
}

string target = args[0].ToLowerInvariant();

switch (target)
{
    case "p":
    case "practice":
        Console.WriteLine("=== 第6章 練習問題の採点 ===");
        Console.WriteLine();
        RunAllPractice();
        PrintSingleSummary("練習問題");
        break;
    case "p1":
        Console.WriteLine("=== 第6章 練習1（第1節）の採点 ===");
        Console.WriteLine();
        TestP1();
        PrintSingleSummary("練習1");
        break;
    case "p2":
        Console.WriteLine("=== 第6章 練習2（第2節）の採点 ===");
        Console.WriteLine();
        TestP2();
        PrintSingleSummary("練習2");
        break;
    case "p3":
        Console.WriteLine("=== 第6章 練習3（第3節）の採点 ===");
        Console.WriteLine();
        TestP3();
        PrintSingleSummary("練習3");
        break;
    case "p4":
        Console.WriteLine("=== 第6章 練習4（第4節）の採点 ===");
        Console.WriteLine();
        TestP4();
        PrintSingleSummary("練習4");
        break;
    case "p5":
        Console.WriteLine("=== 第6章 練習5（第5節）の採点 ===");
        Console.WriteLine();
        TestP5();
        PrintSingleSummary("練習5");
        break;
    case "p6":
        Console.WriteLine("=== 第6章 練習6（第6節）の採点 ===");
        Console.WriteLine();
        TestP6();
        PrintSingleSummary("練習6");
        break;
    case "ex":
    case "exercises":
        Console.WriteLine("=== 第6章 総合演習の採点 ===");
        Console.WriteLine();
        RunAllExercises();
        PrintSingleSummary("総合演習");
        break;
    case "ex1":
        Console.WriteLine("=== 第6章 演習1の採点 ===");
        Console.WriteLine();
        TestEx1();
        PrintSingleSummary("演習1");
        break;
    case "ex2":
        Console.WriteLine("=== 第6章 演習2の採点 ===");
        Console.WriteLine();
        TestEx2();
        PrintSingleSummary("演習2");
        break;
    case "ex3":
        Console.WriteLine("=== 第6章 演習3の採点 ===");
        Console.WriteLine();
        TestEx3();
        PrintSingleSummary("演習3");
        break;
    case "ex4":
        Console.WriteLine("=== 第6章 演習4の採点 ===");
        Console.WriteLine();
        TestEx4();
        PrintSingleSummary("演習4");
        break;
    case "ex5":
        Console.WriteLine("=== 第6章 演習5の採点 ===");
        Console.WriteLine();
        TestEx5();
        PrintSingleSummary("演習5");
        break;
    case "ex6":
        Console.WriteLine("=== 第6章 演習6の採点 ===");
        Console.WriteLine();
        TestEx6();
        PrintSingleSummary("演習6");
        break;
    case "ex7":
        Console.WriteLine("=== 第6章 演習7の採点 ===");
        Console.WriteLine();
        TestEx7();
        PrintSingleSummary("演習7");
        break;
    case "ex8":
        Console.WriteLine("=== 第6章 演習8の採点 ===");
        Console.WriteLine();
        TestEx8();
        PrintSingleSummary("演習8");
        break;
    case "ex9":
        Console.WriteLine("=== 第6章 演習9の採点 ===");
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
    PracticeSlime s = null;
    Run(() => { s = new PracticeSlime(); });
    Check("練習1 new PracticeSlime() → Name", () => s.Name, "スライム");
    Check("練習1 new PracticeSlime() → MaxHp", () => s.MaxHp, 30);
    Check("練習1 new PracticeSlime() → Hp", () => s.Hp, 30);
    Check("練習1 TakeDamage(20) のあと Heal(15) → Hp 25", () =>
    {
        s.TakeDamage(20);
        s.Heal(15);
        return s.Hp;
    }, 25);
    Check("練習1 続けて Heal(20) → MaxHp 30 で止まる", () =>
    {
        s.Heal(20);
        return s.Hp;
    }, 30);
    Check("練習1 Heal(-5) → 変化なし", () =>
    {
        s.TakeDamage(10);
        s.Heal(-5);
        return s.Hp;
    }, 20);
    Check("練習1 倒れたあとに Heal(10) → Hp 0 のまま", () =>
    {
        s.TakeDamage(100);
        s.Heal(10);
        return s.Hp;
    }, 0);
}

void TestP2()
{
    Check("練習2 (a) Enemy e = new Golem(); のコンパイル可否", () => Practice.P2a, "可");
    Check("練習2 (b) Enemy e = new Golem(); Golem g = e; のコンパイル可否", () => Practice.P2b, "不可");
    Check("練習2 (c) Enemy e = new PracticeSlime(); e.Heal(5); のコンパイル可否", () => Practice.P2c, "不可");

    Enemy dead = new Mimic();
    dead.TakeDamage(999);
    List<Enemy> list = new List<Enemy> { new Golem(), null, dead, new Ghost() };
    Check("練習2 (d) [ゴーレム, null, 倒れたミミック, ゴースト] → 生存数 2", () => Practice.CountAliveEnemies(list), 2);
    Check("練習2 (d) 空リスト → 0", () => Practice.CountAliveEnemies(new List<Enemy>()), 0);
    Check("練習2 (d) null → 0", () => Practice.CountAliveEnemies(null), 0);
}

void TestP3()
{
    Enemy g = new Golem();
    g.TakeDamage(10);
    Check("練習3 (a) Enemy 型で入れた Golem に TakeDamage(10) → Hp", () => Practice.P3a, g.Hp);

    Enemy m = new Mimic();
    Check("練習3 (b) Enemy 型で入れた Mimic → Describe()", () => Practice.P3b, m.Describe());

    Enemy x = new Ghost();
    Check("練習3 (c) Enemy 型で入れた Ghost（new 隠ぺい） → Describe()", () => Practice.P3c, x.Describe());

    PracticeFireSlime fs = null;
    Run(() => { fs = new PracticeFireSlime(); });
    Check("練習3 PracticeFireSlime を Enemy 型で参照した AttackPower → 8", () =>
    {
        Enemy e = fs;
        return e.AttackPower;
    }, 8);
    Check("練習3 PracticeFireSlime の ToString() → \"ファイアスライム HP 30/30\"", () => fs.ToString(), "ファイアスライム HP 30/30");
    Check("練習3 PracticeFireSlime に TakeDamage(10) → Hp 18（+2 弱点）", () =>
    {
        Enemy e = fs;
        e.TakeDamage(10);
        return fs.Hp;
    }, 18);
    Check("練習3 PracticeFireSlime に TakeDamage(0) → Hp 18 のまま", () =>
    {
        fs.TakeDamage(0);
        return fs.Hp;
    }, 18);
}

void TestP4()
{
    PracticeWeapon sword = null;
    PracticeWeapon bow = null;
    Run(() =>
    {
        sword = new PracticeSword();
        bow = new PracticeBow();
    });
    Check("練習4 PracticeSword.Describe() → \"鉄の剣（攻撃力 10）\"", () => sword.Describe(), "鉄の剣（攻撃力 10）");
    Check("練習4 PracticeBow.Describe() → \"木の弓（攻撃力 7）\"", () => bow.Describe(), "木の弓（攻撃力 7）");
}

void TestP5()
{
    List<Enemy> list = new List<Enemy> { new Golem(), new Mimic(), null, new Golem(), new TreasureEnemy("宝箱スライム", 20, 50) };
    Check("練習5 (a) CountGolems → 2", () => Practice.CountGolems(list), 2);
    Check("練習5 (a) CountGolems(null) → 0", () => Practice.CountGolems(null), 0);

    Enemy treasure = new TreasureEnemy("黄金スライム", 20, 120);
    Check("練習5 (b) GetGoldOrZero(TreasureEnemy) → 120", () => Practice.GetGoldOrZero(treasure), 120);
    Check("練習5 (b) GetGoldOrZero(Golem) → 0", () => Practice.GetGoldOrZero(new Golem()), 0);
    Check("練習5 (b) GetGoldOrZero(null) → 0", () => Practice.GetGoldOrZero(null), 0);
}

void TestP6()
{
    PracticeBarrel barrel = null;
    Run(() => { barrel = new PracticeBarrel(); });
    Check("練習6 PracticeBarrel 初期状態 → IsDead == false", () => barrel.IsDead, false);
    Check("練習6 TakeDamage(0) → IsDead == false", () => { barrel.TakeDamage(0); return barrel.IsDead; }, false);
    Check("練習6 TakeDamage(1) → IsDead == true", () => { barrel.TakeDamage(1); return barrel.IsDead; }, true);

    Enemy slime = new Enemy("スライム", 30);
    PracticeBarrel b2 = new PracticeBarrel();
    List<IDamageable> targets = new List<IDamageable> { slime, null, b2 };
    Check("練習6 HitAllOnce で敵とタルの両方にダメージが入る", () =>
    {
        Practice.HitAllOnce(targets, 10);
        return $"{slime.Hp}:{b2.IsDead}";
    }, "20:True");
    Check("練習6 HitAllOnce(null, 10) → 例外なし", () =>
    {
        Practice.HitAllOnce(null, 10);
        return true;
    }, true);
}

// ===== 総合演習のテスト =====

void TestEx1()
{
    Bat bat = null;
    Run(() => { bat = new Bat(); });
    Check("演習1 new Bat() → Name", () => bat.Name, "コウモリ");
    Check("演習1 new Bat() → MaxHp", () => bat.MaxHp, 12);
    Check("演習1 new Bat() → Hp", () => bat.Hp, 12);
    Check("演習1 TakeDamage(5) のあと → Hp 7", () => { bat.TakeDamage(5); return bat.Hp; }, 7);
    Check("演習1 Enemy 型で参照した AttackPower → 5", () => { Enemy e = new Bat(); return e.AttackPower; }, 5);
}

void TestEx2()
{
    ArmoredEnemy knight = null;
    Run(() => { knight = new ArmoredEnemy("騎士", 50, 3); });
    Check("演習2 Armor 3・Hp 50 に TakeDamage(10) → Hp 43", () => { knight.TakeDamage(10); return knight.Hp; }, 43);
    Check("演習2 続けて TakeDamage(2)（最低 1 減る）→ Hp 42", () => { knight.TakeDamage(2); return knight.Hp; }, 42);
    Check("演習2 続けて TakeDamage(3)（3 - 3 = 0 なので 1 減る）→ Hp 41", () => { knight.TakeDamage(3); return knight.Hp; }, 41);
    Check("演習2 続けて TakeDamage(0)（減らない）→ Hp 41", () => { knight.TakeDamage(0); return knight.Hp; }, 41);
    Check("演習2 続けて TakeDamage(-5)（減らない）→ Hp 41", () => { knight.TakeDamage(-5); return knight.Hp; }, 41);
    Check("演習2 Enemy 型を通して TakeDamage(13) → Hp 31", () => { Enemy e = knight; e.TakeDamage(13); return knight.Hp; }, 31);

    ArmoredEnemy weak = new ArmoredEnemy("見習い", 5, 1);
    Check("演習2 Hp 5 に TakeDamage(100) → Hp 0（0 未満にならない）", () => { weak.TakeDamage(100); return weak.Hp; }, 0);
}

void TestEx3()
{
    Boss boss = null;
    Run(() => { boss = new Boss("魔王", 200); });
    Check("演習3 Hp 200/200 → IsEnraged == false", () => boss.IsEnraged, false);
    Check("演習3 Hp 200/200 → AttackPower == 20", () => boss.AttackPower, 20);
    Check("演習3 Hp 101/200 → IsEnraged == false", () => { boss.TakeDamage(99); return boss.IsEnraged; }, false);
    Check("演習3 Hp 101/200 → AttackPower == 20", () => boss.AttackPower, 20);
    Check("演習3 Hp 100/200 → IsEnraged == true", () => { boss.TakeDamage(1); return boss.IsEnraged; }, true);
    Check("演習3 Hp 100/200 → AttackPower == 40", () => boss.AttackPower, 40);
    Check("演習3 Enemy 型を通して AttackPower → 40", () => { Enemy e = boss; return e.AttackPower; }, 40);

    Boss dragon = new Boss("竜", 201);
    Check("演習3 Hp 101/201 → IsEnraged == false", () => { dragon.TakeDamage(100); return dragon.IsEnraged; }, false);
    Check("演習3 Hp 100/201 → IsEnraged == true", () => { dragon.TakeDamage(1); return dragon.IsEnraged; }, true);
}

void TestEx4()
{
    Enemy dead = new Enemy("スライム", 30);
    dead.TakeDamage(999);
    List<Enemy> list = new List<Enemy> { new Enemy("スライム", 30), new Golem(), null, new Mimic(), dead };
    Check("演習4 [スライム, ゴーレム, null, ミミック, 倒れた敵] → 32", () => Exercises.TotalAttack(list), 32);
    Check("演習4 [] → 0", () => Exercises.TotalAttack(new List<Enemy>()), 0);
    Check("演習4 null → 0", () => Exercises.TotalAttack(null), 0);
    Check("演習4 [null, 倒れた敵] → 0", () => Exercises.TotalAttack(new List<Enemy> { null, dead }), 0);
}

void TestEx5()
{
    Boss calm = new Boss("冷静ボス", 200);
    Boss angry = new Boss("怒りボス", 200);
    angry.TakeDamage(120);
    Boss deadBoss = new Boss("倒れたボス", 200);
    deadBoss.TakeDamage(200);

    List<Enemy> list = new List<Enemy> { new Golem(), calm, null, angry, deadBoss, new Mimic() };
    Check("演習5 生存かつ怒り状態のボスだけ数える → 1", () => Exercises.CountEnragedBosses(list), 1);
    Check("演習5 冷静ボスも HP 半分以下になれば 2", () =>
    {
        calm.TakeDamage(100);
        return Exercises.CountEnragedBosses(list);
    }, 2);
    Check("演習5 空リスト → 0", () => Exercises.CountEnragedBosses(new List<Enemy>()), 0);
    Check("演習5 null → 0", () => Exercises.CountEnragedBosses(null), 0);
}

void TestEx6()
{
    Crate crate = null;
    Run(() => { crate = new Crate(2); });
    Check("演習6 new Crate(2) → IsDead == false", () => crate.IsDead, false);
    Check("演習6 TakeDamage(100) → Durability 1（大きさに関係なく 1 減る）", () => { crate.TakeDamage(100); return crate.Durability; }, 1);
    Check("演習6 → IsDead == false", () => crate.IsDead, false);
    Check("演習6 TakeDamage(0) → Durability 1 のまま", () => { crate.TakeDamage(0); return crate.Durability; }, 1);
    Check("演習6 TakeDamage(1) → Durability 0", () => { crate.TakeDamage(1); return crate.Durability; }, 0);
    Check("演習6 → IsDead == true", () => crate.IsDead, true);
    Check("演習6 壊れたあと TakeDamage(5) → Durability 0 のまま", () => { crate.TakeDamage(5); return crate.Durability; }, 0);
    Check("演習6 new Crate(-3) → Durability 0 かつ IsDead == true", () =>
    {
        Crate broken = new Crate(-3);
        return $"{broken.Durability}:{broken.IsDead}";
    }, "0:True");
    Check("演習6 IDamageable 型を通して TakeDamage(1) → IsDead == true", () =>
    {
        IDamageable d = new Crate(1);
        d.TakeDamage(1);
        return d.IsDead;
    }, true);
}

void TestEx7()
{
    Enemy slime = new Enemy("スライム", 30);
    Crate crate = new Crate(1);
    Golem golem = new Golem();
    Enemy dead = new Enemy("コウモリ", 12);
    dead.TakeDamage(999);
    List<IDamageable> targets = new List<IDamageable> { slime, crate, null, golem, dead };

    Check("演習7 damage 30 で [スライム 30, 木箱 1, null, ゴーレム 60, 倒れた敵] → 2",
        () => Exercises.HitAll(targets, 30), 2);
    Check("演習7 → スライムの Hp 0", () => slime.Hp, 0);
    Check("演習7 → ゴーレムの Hp 45（ダメージ半減）", () => golem.Hp, 45);
    Check("演習7 もう一度 damage 30（既死亡は数えない）→ 0", () => Exercises.HitAll(targets, 30), 0);
    Check("演習7 → ゴーレムの Hp 30", () => golem.Hp, 30);
    Check("演習7 damage 0 → 0", () => Exercises.HitAll(targets, 0), 0);
    Check("演習7 targets が null → 0", () => Exercises.HitAll(null, 30), 0);
    Check("演習7 [] → 0", () => Exercises.HitAll(new List<IDamageable>(), 30), 0);
}

void TestEx8()
{
    ShieldEnemy guard = null;
    Run(() => { guard = new ShieldEnemy("盾兵", 30); });
    Check("演習8 初期状態 → HasShield == true", () => guard.HasShield, true);
    Check("演習8 初期状態 → Hp 30", () => guard.Hp, 30);
    Check("演習8 TakeDamage(0) → HasShield == true（盾は壊れない）", () => { guard.TakeDamage(0); return guard.HasShield; }, true);
    Check("演習8 TakeDamage(10) → HasShield == false（盾が壊れる）", () => { guard.TakeDamage(10); return guard.HasShield; }, false);
    Check("演習8 → Hp 30 のまま（盾で防いだ）", () => guard.Hp, 30);
    Check("演習8 もう一度 TakeDamage(10) → Hp 20", () => { guard.TakeDamage(10); return guard.Hp; }, 20);
    Check("演習8 TakeDamage(25) → Hp 0（0 未満にならない）", () => { guard.TakeDamage(25); return guard.Hp; }, 0);

    ShieldEnemy a = new ShieldEnemy("盾兵A", 30);
    ShieldEnemy b = new ShieldEnemy("盾兵B", 30);
    Check("演習8 盾兵A だけを攻撃 → 盾兵B の HasShield == true", () => { a.TakeDamage(10); return b.HasShield; }, true);
    Check("演習8 IDamageable 型を通して2回攻撃 → Hp 20", () =>
    {
        ShieldEnemy c = new ShieldEnemy("盾兵C", 30);
        IDamageable d = c;
        d.TakeDamage(10);
        d.TakeDamage(10);
        return c.Hp;
    }, 20);
}

void TestEx9()
{
    Troll troll = null;
    Run(() => { troll = new Troll(); });
    Check("演習9 初期状態 → Hp 40", () => troll.Hp, 40);
    Check("演習9 満タンで Tick(3) → Hp 40（MaxHp を超えない）", () => { troll.Tick(3f); return troll.Hp; }, 40);
    Check("演習9 TakeDamage(10) → Hp 30", () => { troll.TakeDamage(10); return troll.Hp; }, 30);
    Check("演習9 Tick(0.75) → Hp 30（1 秒未満）", () => { troll.Tick(0.75f); return troll.Hp; }, 30);
    Check("演習9 Tick(0.75) → Hp 31（1.5 秒で 1 回復、0.5 秒持ち越し）", () => { troll.Tick(0.75f); return troll.Hp; }, 31);
    Check("演習9 Tick(2.5) → Hp 34（0.5 + 2.5 = 3.0 秒で 3 回復）", () => { troll.Tick(2.5f); return troll.Hp; }, 34);
    Check("演習9 Tick(0.5) のあと TakeDamage(0) → Hp 34", () => { troll.Tick(0.5f); troll.TakeDamage(0); return troll.Hp; }, 34);
    Check("演習9 Tick(0.5) → Hp 35（TakeDamage(0) では蓄積が消えない）", () => { troll.Tick(0.5f); return troll.Hp; }, 35);
    Check("演習9 Tick(0.75) のあと TakeDamage(5) → Hp 30", () => { troll.Tick(0.75f); troll.TakeDamage(5); return troll.Hp; }, 30);
    Check("演習9 Tick(0.5) → Hp 30（攻撃を受けて蓄積が 0 に戻った）", () => { troll.Tick(0.5f); return troll.Hp; }, 30);
    Check("演習9 Tick(0.5) → Hp 31（0 から 1 秒たまった）", () => { troll.Tick(0.5f); return troll.Hp; }, 31);
    Check("演習9 Tick(20) → Hp 40（MaxHp で止まる）", () => { troll.Tick(20f); return troll.Hp; }, 40);
    Check("演習9 TakeDamage(100) で倒したあと Tick(5) → Hp 0（倒れていたら回復しない）", () =>
    {
        troll.TakeDamage(100);
        troll.Tick(5f);
        return troll.Hp;
    }, 0);

    Troll other = new Troll();
    Check("演習9 ITickable 型の List を通して Tick(2) → Hp 37", () =>
    {
        other.TakeDamage(5);
        List<ITickable> tickables = new List<ITickable> { other };
        foreach (ITickable t in tickables)
        {
            t.Tick(2f);
        }
        return other.Hp;
    }, 37);
}

// ===== 採点用ヘルパー =====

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
    Console.WriteLine("  dotnet run -- p1        第1節の練習問題だけを採点（p1〜p6）");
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
