// 採点係。演習を解くためにこのファイルを読む必要はない。
// （`() => ...` の書き方はラムダと呼ばれ、第8章でやる。そこまで進むと全部読めるようになる）
//
// 演習のコードが途中でエラー（例外）を出しても採点が止まらないように、
// 1つずつ try / catch で囲んで調べている。

using System;
using System.Collections.Generic;

int passed = 0;
int total = 0;

Console.WriteLine("=== 第7章 演習の採点 ===");
Console.WriteLine();

// ----- 演習1（予想の答えを、実際にコードを動かした結果と比べる） -----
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

// ----- 演習2 -----
{
    Check("演習2 Idle → \"待機中\"", () => Exercises.StateLabel(EnemyState.Idle), "待機中");
    Check("演習2 Chase → \"追跡中\"", () => Exercises.StateLabel(EnemyState.Chase), "追跡中");
    Check("演習2 Attack → \"攻撃中\"", () => Exercises.StateLabel(EnemyState.Attack), "攻撃中");
    Check("演習2 Dead → \"撃破\"", () => Exercises.StateLabel(EnemyState.Dead), "撃破");
    Check("演習2 (EnemyState)99 → \"不明\"", () => Exercises.StateLabel((EnemyState)99), "不明");
}

// ----- 演習3 -----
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

// ----- 演習4 -----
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

// ----- 演習5 -----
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

// ----- 演習6 -----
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

// ----- 演習7 -----
{
    Trap trap = new Trap();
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

    Check("演習7 罠A だけ Tick(2) → 罠B の State",
        () =>
        {
            Trap a = new Trap();
            Trap b = new Trap();
            a.Tick(2f);
            return b.State;
        }, TrapState.Off);
}

// ----- 演習8 -----
{
    Guard g = new Guard();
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

Console.WriteLine();
Console.WriteLine($"結果: {passed} / {total}");
if (passed == total)
{
    Console.WriteLine("全問正解。README 最後の「確認クイズ」をやったら第8章へ。");
}

// ===== ここから下は採点用の道具 =====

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
