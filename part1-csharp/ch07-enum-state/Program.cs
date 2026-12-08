// 採点プログラム。問題を解くためにこのファイルを読む必要はありません。
// （`() => ...` の書き方はラムダ式と呼ばれ、第8章で扱います）
//
// 使い方:
//   dotnet run             … 練習問題と総合演習のすべてを採点
//   dotnet run -- p        … 練習問題すべてを採点（practice でも可）
//   dotnet run -- p1       … 指定した節の練習問題のみ（p1〜p5）
//   dotnet run -- ex       … 総合演習すべてを採点（exercises でも可）
//   dotnet run -- ex1      … 指定した演習のみ（ex1〜ex8）

using System;
using System.Collections.Generic;

int passed = 0;
int total = 0;

string mode = "all";
if (args.Length == 1)
{
    mode = args[0].ToLowerInvariant();
}
else if (args.Length > 1)
{
    PrintUsage();
    return;
}

if (mode == "all")
{
    Console.WriteLine("=== 第7章 練習問題・総合演習の採点 ===");
    Console.WriteLine();

    Console.WriteLine("--- 練習問題（Practice.cs） ---");
    RunAllPractice();
    int pPassed = passed;
    int pTotal = total;

    Console.WriteLine();
    Console.WriteLine("--- 総合演習（Exercises.cs） ---");
    RunAllExercises();
    int exPassed = passed - pPassed;
    int exTotal = total - pTotal;

    Console.WriteLine();
    Console.WriteLine($"練習問題 小計: {pPassed} / {pTotal}");
    Console.WriteLine($"総合演習 小計: {exPassed} / {exTotal}");
    Console.WriteLine($"合計: {passed} / {total}");
    if (passed == total)
    {
        Console.WriteLine("全問正解です。README 最後の「確認クイズ」を終えたら第8章へ進んでください。");
    }
}
else if (mode == "p" || mode == "practice")
{
    Console.WriteLine("=== 第7章 練習問題の採点 ===");
    Console.WriteLine();
    RunAllPractice();
    Console.WriteLine();
    Console.WriteLine($"結果（練習問題）: {passed} / {total}");
}
else if (mode == "p1" || mode == "p2" || mode == "p3" || mode == "p4" || mode == "p5")
{
    Console.WriteLine($"=== 第7章 練習{mode.Substring(1)} の採点 ===");
    Console.WriteLine();
    RunPractice(mode);
    Console.WriteLine();
    Console.WriteLine($"結果（練習{mode.Substring(1)}）: {passed} / {total}");
}
else if (mode == "ex" || mode == "exercises")
{
    Console.WriteLine("=== 第7章 総合演習の採点 ===");
    Console.WriteLine();
    RunAllExercises();
    Console.WriteLine();
    Console.WriteLine($"結果（総合演習）: {passed} / {total}");
}
else if (mode == "ex1" || mode == "ex2" || mode == "ex3" || mode == "ex4"
    || mode == "ex5" || mode == "ex6" || mode == "ex7" || mode == "ex8")
{
    Console.WriteLine($"=== 第7章 演習{mode.Substring(2)} の採点 ===");
    Console.WriteLine();
    RunExercise(mode);
    Console.WriteLine();
    Console.WriteLine($"結果（演習{mode.Substring(2)}）: {passed} / {total}");
}
else
{
    PrintUsage();
    return;
}

// ===== 練習問題のテスト =====

void RunAllPractice()
{
    RunPractice("p1");
    RunPractice("p2");
    RunPractice("p3");
    RunPractice("p4");
    RunPractice("p5");
}

void RunPractice(string target)
{
    switch (target)
    {
        case "p1":
            Check("練習1-1 (int)MedalRank.None → 0", () => (int)MedalRank.None, 0);
            Check("練習1-1 (int)MedalRank.Bronze → 10", () => (int)MedalRank.Bronze, 10);
            Check("練習1-1 (int)MedalRank.Silver → 20", () => (int)MedalRank.Silver, 20);
            Check("練習1-1 (int)MedalRank.Gold → 30", () => (int)MedalRank.Gold, 30);
            Check("練習1-2 IsInCombat(Idle) → false", () => Practice.IsInCombat(EnemyState.Idle), false);
            Check("練習1-2 IsInCombat(Chase) → true", () => Practice.IsInCombat(EnemyState.Chase), true);
            Check("練習1-2 IsInCombat(Attack) → true", () => Practice.IsInCombat(EnemyState.Attack), true);
            Check("練習1-2 IsInCombat(Dead) → false", () => Practice.IsInCombat(EnemyState.Dead), false);
            Check("練習1-3 DoorState の既定値 → Closed", () => Practice.P1DefaultDoorState, default(DoorState));
            break;

        case "p2":
            Check("練習2-1 ParseEnemyState(0) → Idle", () => Practice.ParseEnemyState(0), EnemyState.Idle);
            Check("練習2-1 ParseEnemyState(2) → Attack", () => Practice.ParseEnemyState(2), EnemyState.Attack);
            Check("練習2-1 ParseEnemyState(3) → Dead", () => Practice.ParseEnemyState(3), EnemyState.Dead);
            Check("練習2-1 ParseEnemyState(99) → Idle（未定義値）", () => Practice.ParseEnemyState(99), EnemyState.Idle);
            Check("練習2-1 ParseEnemyState(-1) → Idle（未定義値）", () => Practice.ParseEnemyState(-1), EnemyState.Idle);
            Check("練習2-2 FormatRareTag(Common) → \"Common\"", () => Practice.FormatRareTag(ItemRarity.Common), "Common");
            Check("練習2-2 FormatRareTag(Rare) → \"★Rare\"", () => Practice.FormatRareTag(ItemRarity.Rare), "★Rare");
            Check("練習2-2 FormatRareTag(Epic) → \"★Epic\"", () => Practice.FormatRareTag(ItemRarity.Epic), "★Epic");
            break;

        case "p3":
            Check("練習3-1 MoveSpeed(Idle) → 0", () => Practice.MoveSpeed(EnemyState.Idle), 0f);
            Check("練習3-1 MoveSpeed(Chase) → 3.5", () => Practice.MoveSpeed(EnemyState.Chase), 3.5f);
            Check("練習3-1 MoveSpeed(Attack) → 0.5", () => Practice.MoveSpeed(EnemyState.Attack), 0.5f);
            Check("練習3-1 MoveSpeed(Dead) → 0", () => Practice.MoveSpeed(EnemyState.Dead), 0f);
            Check("練習3-1 MoveSpeed((EnemyState)99) → 0", () => Practice.MoveSpeed((EnemyState)99), 0f);
            Check("練習3-2 IsHorizontal(Up) → false", () => Practice.IsHorizontal(Direction.Up), false);
            Check("練習3-2 IsHorizontal(Right) → true", () => Practice.IsHorizontal(Direction.Right), true);
            Check("練習3-2 IsHorizontal(Down) → false", () => Practice.IsHorizontal(Direction.Down), false);
            Check("練習3-2 IsHorizontal(Left) → true", () => Practice.IsHorizontal(Direction.Left), true);
            Check("練習3-2 IsHorizontal((Direction)99) → false", () => Practice.IsHorizontal((Direction)99), false);
            break;

        case "p4":
            {
                DashController d = null;
                Run(() => { d = new DashController(); });
                Check("練習4 作った直後 → Ready", () => d.State, DashState.Ready);
                Check("練習4 Ready で StartDash() → true", () => d.StartDash(), true);
                Check("練習4 → State は Dashing", () => d.State, DashState.Dashing);
                Check("練習4 Dashing 中に StartDash() → false", () => d.StartDash(), false);
                Check("練習4 Tick(0.25) → まだ Dashing", () => { d.Tick(0.25f); return d.State; }, DashState.Dashing);
                Check("練習4 Tick(0.25) → Cooldown（0.5 秒経過）", () => { d.Tick(0.25f); return d.State; }, DashState.Cooldown);
                Check("練習4 Cooldown 中に StartDash() → false", () => d.StartDash(), false);
                Check("練習4 Tick(1.0) → まだ Cooldown", () => { d.Tick(1.0f); return d.State; }, DashState.Cooldown);
                Check("練習4 Tick(1.0) → Ready（2.0 秒経過）", () => { d.Tick(1.0f); return d.State; }, DashState.Ready);
                Check("練習4 Ready で 5 秒放置後に StartDash → Tick(0.25) は Dashing（経過時間リセット確認）",
                    () =>
                    {
                        d.Tick(5.0f);
                        d.StartDash();
                        d.Tick(0.25f);
                        return d.State;
                    }, DashState.Dashing);
            }
            break;

        case "p5":
            Check("練習5-1 AddPoison(Burn) → Burn | Poison", () => Practice.AddPoison(StatusEffect.Burn), StatusEffect.Burn | StatusEffect.Poison);
            Check("練習5-1 AddPoison(None) → Poison", () => Practice.AddPoison(StatusEffect.None), StatusEffect.Poison);
            Check("練習5-2 HasPoison(Poison | Slow) → true", () => Practice.HasPoison(StatusEffect.Poison | StatusEffect.Slow), true);
            Check("練習5-2 HasPoison(Burn) → false", () => Practice.HasPoison(StatusEffect.Burn), false);
            Check("練習5-2 HasPoison(None) → false", () => Practice.HasPoison(StatusEffect.None), false);
            Check("練習5-3 CurePoison(Poison | Burn) → Burn", () => Practice.CurePoison(StatusEffect.Poison | StatusEffect.Burn), StatusEffect.Burn);
            Check("練習5-3 CurePoison(Slow) → Slow（毒が付いていなくても変わらない）", () => Practice.CurePoison(StatusEffect.Slow), StatusEffect.Slow);
            break;
    }
}

// ===== 総合演習のテスト =====

void RunAllExercises()
{
    RunExercise("ex1");
    RunExercise("ex2");
    RunExercise("ex3");
    RunExercise("ex4");
    RunExercise("ex5");
    RunExercise("ex6");
    RunExercise("ex7");
    RunExercise("ex8");
}

void RunExercise(string target)
{
    switch (target)
    {
        case "ex1":
            {
                Direction da = Direction.Down;
                Check("演習1 (a) (int)Direction.Down", () => Exercises.Ex1a, (int)da);

                Direction db = (Direction)3;
                Check("演習1 (b) ((Direction)3).ToString()", () => Exercises.Ex1b, db.ToString());

                Direction dc = (Direction)7;
                Check("演習1 (c) ((Direction)7).ToString()", () => Exercises.Ex1c, dc.ToString());

                Item item = new Item();
                Check("演習1 (d) new Item() の Rarity.ToString()", () => Exercises.Ex1d, item.Rarity.ToString());

                Check("演習1 (e) (int)ItemRarity.Epic", () => Exercises.Ex1e, (int)ItemRarity.Epic);

                Check("演習1 (f) ItemRarity.Common < ItemRarity.Epic", () => Exercises.Ex1f, ItemRarity.Common < ItemRarity.Epic);
            }
            break;

        case "ex2":
            {
                Check("演習2 Idle → \"待機中\"", () => Exercises.StateLabel(EnemyState.Idle), "待機中");
                Check("演習2 Chase → \"追跡中\"", () => Exercises.StateLabel(EnemyState.Chase), "追跡中");
                Check("演習2 Attack → \"攻撃中\"", () => Exercises.StateLabel(EnemyState.Attack), "攻撃中");
                Check("演習2 Dead → \"撃破\"", () => Exercises.StateLabel(EnemyState.Dead), "撃破");
                Check("演習2 (EnemyState)99 → \"不明\"", () => Exercises.StateLabel((EnemyState)99), "不明");
            }
            break;

        case "ex3":
            {
                Check("演習3 TurnRight(Up)", () => Exercises.TurnRight(Direction.Up), Direction.Right);
                Check("演習3 TurnRight(Right)", () => Exercises.TurnRight(Direction.Right), Direction.Down);
                Check("演習3 TurnRight(Down)", () => Exercises.TurnRight(Direction.Down), Direction.Left);
                Check("演習3 TurnRight(Left)（一周して Up に戻る）", () => Exercises.TurnRight(Direction.Left), Direction.Up);
                Check("演習3 TurnLeft(Right)", () => Exercises.TurnLeft(Direction.Right), Direction.Up);
                Check("演習3 TurnLeft(Down)", () => Exercises.TurnLeft(Direction.Down), Direction.Right);
                Check("演習3 TurnLeft(Left)", () => Exercises.TurnLeft(Direction.Left), Direction.Down);
                Check("演習3 TurnLeft(Up)（一周して Left に戻る）", () => Exercises.TurnLeft(Direction.Up), Direction.Left);
                Check("演習3 TurnRight を2回 → 反対の向き（Up → Down）",
                    () => Exercises.TurnRight(Exercises.TurnRight(Direction.Up)), Direction.Down);
            }
            break;

        case "ex4":
            {
                Check("演習4 (hp 30, 距離 1.5) → Attack（ちょうど攻撃できる距離）", () => Exercises.DecideState(30, 1.5f), EnemyState.Attack);
                Check("演習4 (hp 30, 距離 1.6) → Chase", () => Exercises.DecideState(30, 1.6f), EnemyState.Chase);
                Check("演習4 (hp 30, 距離 8) → Chase（ちょうど気づく距離）", () => Exercises.DecideState(30, 8f), EnemyState.Chase);
                Check("演習4 (hp 30, 距離 8.5) → Idle", () => Exercises.DecideState(30, 8.5f), EnemyState.Idle);
                Check("演習4 (hp 30, 距離 0) → Attack", () => Exercises.DecideState(30, 0f), EnemyState.Attack);
                Check("演習4 (hp 0, 距離 1) → Dead", () => Exercises.DecideState(0, 1f), EnemyState.Dead);
                Check("演習4 (hp -5, 距離 100) → Dead（hp が負でも倒れている）", () => Exercises.DecideState(-5, 100f), EnemyState.Dead);
                Check("演習4 (hp 1, 距離 100) → Idle（hp 1 は倒れていない）", () => Exercises.DecideState(1, 100f), EnemyState.Idle);
            }
            break;

        case "ex5":
            {
                List<EnemyState> states = new List<EnemyState> { EnemyState.Idle, EnemyState.Chase, EnemyState.Idle, EnemyState.Dead };
                Check("演習5 [Idle, Chase, Idle, Dead] → キーの数", () => Exercises.CountByState(states).Count, 3);
                Check("演習5 → Idle の数", () => Exercises.CountByState(states)[EnemyState.Idle], 2);
                Check("演習5 → Chase の数", () => Exercises.CountByState(states)[EnemyState.Chase], 1);
                Check("演習5 → Dead の数", () => Exercises.CountByState(states)[EnemyState.Dead], 1);
                Check("演習5 → Attack のキーがあるか（1体もいないので false）",
                    () => Exercises.CountByState(states).ContainsKey(EnemyState.Attack), false);
                Check("演習5 [Attack, Attack, Attack] → Attack の数",
                    () => Exercises.CountByState(new List<EnemyState> { EnemyState.Attack, EnemyState.Attack, EnemyState.Attack })[EnemyState.Attack], 3);
                Check("演習5 [] → キーの数", () => Exercises.CountByState(new List<EnemyState>()).Count, 0);
                Check("演習5 null → キーの数（null ではなく空の Dictionary を返す）", () => Exercises.CountByState(null).Count, 0);
            }
            break;

        case "ex6":
            {
                Door door = null;
                Run(() => { door = new Door(); });
                Check("演習6 作った直後 → State", () => door.State, DoorState.Locked);
                Check("演習6 Locked で Open() → 戻り値（鍵がかかっていて開かない）", () => door.Open(), false);
                Check("演習6 → State（変わらない）", () => door.State, DoorState.Locked);
                Check("演習6 Locked で Close() → 戻り値", () => door.Close(), false);
                Check("演習6 Locked で Lock() → 戻り値", () => door.Lock(), false);
                Check("演習6 → State（変わらない）", () => door.State, DoorState.Locked);
                Check("演習6 Unlock() → 戻り値", () => door.Unlock(), true);
                Check("演習6 → State", () => door.State, DoorState.Closed);
                Check("演習6 Closed で Unlock() → 戻り値（もう鍵は開いている）", () => door.Unlock(), false);
                Check("演習6 Closed で Lock() → 戻り値", () => door.Lock(), true);
                Check("演習6 → State", () => door.State, DoorState.Locked);
                Check("演習6 Unlock() → Open() → 戻り値", () => { door.Unlock(); return door.Open(); }, true);
                Check("演習6 → State", () => door.State, DoorState.Open);
                Check("演習6 Open で Lock() → 戻り値（開いたままでは鍵をかけられない）", () => door.Lock(), false);
                Check("演習6 → State（変わらない）", () => door.State, DoorState.Open);
                Check("演習6 Open で Open() → 戻り値", () => door.Open(), false);
                Check("演習6 Close() → 戻り値", () => door.Close(), true);
                Check("演習6 → State", () => door.State, DoorState.Closed);

                Check("演習6 ドアA の鍵を開けても、ドアB は Locked のまま",
                    () =>
                    {
                        Door a = new Door();
                        Door b = new Door();
                        a.Unlock();
                        return b.State;
                    }, DoorState.Locked);
            }
            break;

        case "ex7":
            {
                Trap trap = null;
                Run(() => { trap = new Trap(); });
                Check("演習7 作った直後 → State", () => trap.State, TrapState.Off);
                Check("演習7 作った直後 → IsDangerous", () => trap.IsDangerous, false);
                Check("演習7 Tick(1) → State（Off に入って 1 秒）", () => { trap.Tick(1f); return trap.State; }, TrapState.Off);
                Check("演習7 Tick(1) → State（Off に入って 2 秒たったので切り替わる）", () => { trap.Tick(1f); return trap.State; }, TrapState.Warning);
                Check("演習7 → IsDangerous（予告中はまだ安全）", () => trap.IsDangerous, false);
                Check("演習7 Tick(0.5) → State", () => { trap.Tick(0.5f); return trap.State; }, TrapState.Warning);
                Check("演習7 Tick(0.5) → State（Warning に入って 1 秒）", () => { trap.Tick(0.5f); return trap.State; }, TrapState.On);
                Check("演習7 → IsDangerous", () => trap.IsDangerous, true);
                Check("演習7 Tick(1) → State", () => { trap.Tick(1f); return trap.State; }, TrapState.On);
                Check("演習7 Tick(0.25) → State（On に入って 1.25 秒）", () => { trap.Tick(0.25f); return trap.State; }, TrapState.On);
                Check("演習7 Tick(0.25) → State（On に入って 1.5 秒）", () => { trap.Tick(0.25f); return trap.State; }, TrapState.Off);
                Check("演習7 → IsDangerous", () => trap.IsDangerous, false);
                Check("演習7 Tick(5) → State（1回の Tick で切り替わるのは1回だけ）", () => { trap.Tick(5f); return trap.State; }, TrapState.Warning);
                Check("演習7 Tick(5) → State", () => { trap.Tick(5f); return trap.State; }, TrapState.On);
                Check("演習7 Tick(5) → State", () => { trap.Tick(5f); return trap.State; }, TrapState.Off);
                Check("演習7 Tick(1.5) → State（端数は持ち越さないので、まだ Off）", () => { trap.Tick(1.5f); return trap.State; }, TrapState.Off);

                Check("演習7 ITickable 型経由で Tick(2) → Warning",
                    () =>
                    {
                        Trap t = new Trap();
                        ITickable tickable = t;
                        tickable.Tick(2f);
                        return t.State;
                    }, TrapState.Warning);
                Check("演習7 罠A だけ Tick(2) → 罠B の State",
                    () =>
                    {
                        Trap a = new Trap();
                        Trap b = new Trap();
                        a.Tick(2f);
                        return b.State;
                    }, TrapState.Off);
            }
            break;

        case "ex8":
            {
                Guard g = null;
                Run(() => { g = new Guard(); });
                Check("演習8 作った直後 → State", () => g.State, EnemyState.Idle);
                Check("演習8 作った直後 → IsDead", () => g.IsDead, false);
                Check("演習8 Tick(0.5, 距離 10) → State（遠いので気づかない）", () => { g.Tick(0.5f, 10f); return g.State; }, EnemyState.Idle);
                Check("演習8 Tick(0.5, 距離 8) → State（ちょうど気づく距離）", () => { g.Tick(0.5f, 8f); return g.State; }, EnemyState.Chase);
                Check("演習8 Tick(0.5, 距離 5) → State", () => { g.Tick(0.5f, 5f); return g.State; }, EnemyState.Chase);
                Check("演習8 Tick(0.5, 距離 1.5) → State（ちょうど攻撃できる距離）", () => { g.Tick(0.5f, 1.5f); return g.State; }, EnemyState.Attack);
                Check("演習8 → AttackCount（Attack に切り替わった Tick では、まだ攻撃しない）", () => g.AttackCount, 0);
                Check("演習8 Tick(0.5, 距離 1) → AttackCount（準備 0.5 秒）", () => { g.Tick(0.5f, 1f); return g.AttackCount; }, 0);
                Check("演習8 Tick(0.5, 距離 1) → AttackCount（準備 1 秒で攻撃）", () => { g.Tick(0.5f, 1f); return g.AttackCount; }, 1);
                Check("演習8 Tick(0.75, 距離 1) → AttackCount（準備 0.75 秒）", () => { g.Tick(0.75f, 1f); return g.AttackCount; }, 1);
                Check("演習8 Tick(0.5, 距離 2) → State（離れたので追いかける）", () => { g.Tick(0.5f, 2f); return g.State; }, EnemyState.Chase);
                Check("演習8 Tick(0.5, 距離 1) → State", () => { g.Tick(0.5f, 1f); return g.State; }, EnemyState.Attack);
                Check("演習8 Tick(0.5, 距離 1) → AttackCount（離れたときに準備時間が 0 に戻っている）",
                    () => { g.Tick(0.5f, 1f); return g.AttackCount; }, 1);
                Check("演習8 Tick(0.5, 距離 1) → AttackCount", () => { g.Tick(0.5f, 1f); return g.AttackCount; }, 2);
                Check("演習8 Tick(0.5, 距離 20) → State（1回の Tick で Attack から Idle へは飛ばない）",
                    () => { g.Tick(0.5f, 20f); return g.State; }, EnemyState.Chase);
                Check("演習8 Tick(0.5, 距離 20) → State", () => { g.Tick(0.5f, 20f); return g.State; }, EnemyState.Idle);
                Check("演習8 TakeDamage(0) → State（何も起きない）", () => { g.TakeDamage(0); return g.State; }, EnemyState.Idle);
                Check("演習8 TakeDamage(-3) → Hp（何も起きない）", () => { g.TakeDamage(-3); return g.Hp; }, 30);
                Check("演習8 → State", () => g.State, EnemyState.Idle);
                Check("演習8 待機中に TakeDamage(5) → Hp", () => { g.TakeDamage(5); return g.Hp; }, 25);
                Check("演習8 → State（攻撃されて気づく）", () => g.State, EnemyState.Chase);
                Check("演習8 TakeDamage(100) → Hp（0 より下にならない）", () => { g.TakeDamage(100); return g.Hp; }, 0);
                Check("演習8 → State", () => g.State, EnemyState.Dead);
                Check("演習8 → IsDead", () => g.IsDead, true);
                Check("演習8 倒れたあと Tick(1, 距離 1) → State", () => { g.Tick(1f, 1f); return g.State; }, EnemyState.Dead);
                Check("演習8 → AttackCount（倒れたら攻撃しない）", () => g.AttackCount, 2);

                Check("演習8 攻撃中に TakeDamage(5) → State（Attack のまま）",
                    () =>
                    {
                        Guard a = new Guard();
                        a.Tick(0.5f, 5f);
                        a.Tick(0.5f, 1f);
                        a.TakeDamage(5);
                        return a.State;
                    }, EnemyState.Attack);
                Check("演習8 IDamageable 型の変数を通して TakeDamage(30) → IsDead",
                    () =>
                    {
                        IDamageable d = new Guard();
                        d.TakeDamage(30);
                        return d.IsDead;
                    }, true);
            }
            break;
    }
}

// ===== ここから下は採点用の道具 =====

void PrintUsage()
{
    Console.WriteLine("使い方:");
    Console.WriteLine("  dotnet run             練習問題と総合演習のすべてを採点");
    Console.WriteLine("  dotnet run -- p        練習問題すべてを採点（practice でも可）");
    Console.WriteLine("  dotnet run -- p1       指定した節の練習問題のみ採点（p1〜p5）");
    Console.WriteLine("  dotnet run -- ex       総合演習すべてを採点（exercises でも可）");
    Console.WriteLine("  dotnet run -- ex1      指定した演習のみ採点（ex1〜ex8）");
}

void Run(Action action)
{
    try
    {
        action();
    }
    catch (Exception)
    {
        // ここで出たエラーは、続く Check のほうで ❌ として表示される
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
