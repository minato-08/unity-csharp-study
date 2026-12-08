// 採点係。演習を解くためにこのファイルを読む必要はない。
// （`() => ...` の書き方はラムダと呼ばれ、第8章でやる。そこまで進むと全部読めるようになる）
//
// 演習のコードが途中でエラー（例外）を出しても採点が止まらないように、
// 1つずつ try / catch で囲んで調べている。

using System;
using System.Collections.Generic;

int passed = 0;
int total = 0;

Console.WriteLine("=== 第6章 演習の採点 ===");
Console.WriteLine();

// ----- 演習1（予想の答えを、実際にコードを動かした結果と比べる） -----
{
    Golem g = new Golem();
    g.TakeDamage(15);
    Check("演習1 (a) Golem 型の変数で TakeDamage(15) → Hp", () => Exercises.Ex1a, g.Hp);

    Enemy e = new Golem();
    e.TakeDamage(15);
    Check("演習1 (b) Enemy 型の変数に入れた Golem で TakeDamage(15) → Hp", () => Exercises.Ex1b, e.Hp);

    Enemy m = new Mimic();
    Check("演習1 (c) Enemy 型の変数に入れた Mimic → Describe()", () => Exercises.Ex1c, m.Describe());

    Enemy x = new Ghost();
    Check("演習1 (d) Enemy 型の変数に入れた Ghost → Describe()", () => Exercises.Ex1d, x.Describe());

    Ghost y = new Ghost();
    Check("演習1 (e) Ghost 型の変数に入れた Ghost → Describe()", () => Exercises.Ex1e, y.Describe());

    Enemy s = new Golem();
    Swap(s);
    Check("演習1 (f) Swap(s) のあと → s.Describe()", () => Exercises.Ex1f, s.Describe());

    List<Enemy> list = new List<Enemy> { new Golem(), new Mimic(), new Ghost() };
    int sum = 0;
    foreach (Enemy one in list)
    {
        one.TakeDamage(10);
        sum += one.Hp;
    }
    Check("演習1 (g) 3体に TakeDamage(10) → Hp の合計", () => Exercises.Ex1g, sum);
}

// ----- 演習2 -----
{
    Bat bat = null;
    Run(() => { bat = new Bat(); });
    Check("演習2 new Bat() → Name", () => bat.Name, "コウモリ");
    Check("演習2 new Bat() → MaxHp", () => bat.MaxHp, 12);
    Check("演習2 new Bat() → Hp", () => bat.Hp, 12);
    Check("演習2 TakeDamage(5) のあと → Hp（Enemy の TakeDamage がそのまま使われる）",
        () => { bat.TakeDamage(5); return bat.Hp; }, 7);
    Check("演習2 Enemy 型の変数に入れて AttackPower（Enemy と同じ 5）",
        () => { Enemy e = new Bat(); return e.AttackPower; }, 5);
}

// ----- 演習3 -----
{
    ArmoredEnemy knight = new ArmoredEnemy("騎士", 50, 3);
    Check("演習3 Armor 3・Hp 50 に TakeDamage(10) → Hp",
        () => { knight.TakeDamage(10); return knight.Hp; }, 43);
    Check("演習3 続けて TakeDamage(2)（最低 1 は減る） → Hp",
        () => { knight.TakeDamage(2); return knight.Hp; }, 42);
    Check("演習3 続けて TakeDamage(3)（3 - 3 = 0 なので 1 減る） → Hp",
        () => { knight.TakeDamage(3); return knight.Hp; }, 41);
    Check("演習3 続けて TakeDamage(0)（減らない） → Hp",
        () => { knight.TakeDamage(0); return knight.Hp; }, 41);
    Check("演習3 続けて TakeDamage(-5)（減らない） → Hp",
        () => { knight.TakeDamage(-5); return knight.Hp; }, 41);
    Check("演習3 Enemy 型の変数を通して TakeDamage(13) → Hp",
        () => { Enemy e = knight; e.TakeDamage(13); return knight.Hp; }, 31);
    ArmoredEnemy weak = new ArmoredEnemy("見習い", 5, 1);
    Check("演習3 Hp 5・Armor 1 に TakeDamage(100) → Hp（0 より下にならない）",
        () => { weak.TakeDamage(100); return weak.Hp; }, 0);
}

// ----- 演習4 -----
{
    Boss boss = new Boss("魔王", 200);
    Check("演習4 Hp 200/200 → IsEnraged", () => boss.IsEnraged, false);
    Check("演習4 Hp 200/200 → AttackPower", () => boss.AttackPower, 20);
    Check("演習4 Hp 101/200 → IsEnraged", () => { boss.TakeDamage(99); return boss.IsEnraged; }, false);
    Check("演習4 Hp 101/200 → AttackPower", () => boss.AttackPower, 20);
    Check("演習4 Hp 100/200 → IsEnraged", () => { boss.TakeDamage(1); return boss.IsEnraged; }, true);
    Check("演習4 Hp 100/200 → AttackPower", () => boss.AttackPower, 40);
    Check("演習4 Enemy 型の変数を通して AttackPower（Hp 100/200）",
        () => { Enemy e = boss; return e.AttackPower; }, 40);
    Boss dragon = new Boss("竜", 201);
    Check("演習4 Hp 101/201 → IsEnraged", () => { dragon.TakeDamage(100); return dragon.IsEnraged; }, false);
    Check("演習4 Hp 100/201 → IsEnraged", () => { dragon.TakeDamage(1); return dragon.IsEnraged; }, true);
}

// ----- 演習5 -----
{
    Enemy dead = new Enemy("スライム", 30);
    dead.TakeDamage(999);
    List<Enemy> list = new List<Enemy> { new Enemy("スライム", 30), new Golem(), null, new Mimic(), dead };
    Check("演習5 [スライム, ゴーレム, null, ミミック, 倒れた敵] → 32", () => Exercises.TotalAttack(list), 32);
    Check("演習5 [] → 0", () => Exercises.TotalAttack(new List<Enemy>()), 0);
    Check("演習5 null → 0", () => Exercises.TotalAttack(null), 0);
    Check("演習5 [null, 倒れた敵] → 0", () => Exercises.TotalAttack(new List<Enemy> { null, dead }), 0);
}

// ----- 演習6 -----
{
    Crate crate = new Crate(2);
    Check("演習6 new Crate(2) → IsDead", () => crate.IsDead, false);
    Check("演習6 TakeDamage(100) → Durability（大きさに関係なく 1 減る）",
        () => { crate.TakeDamage(100); return crate.Durability; }, 1);
    Check("演習6 → IsDead", () => crate.IsDead, false);
    Check("演習6 TakeDamage(0) → Durability（減らない）",
        () => { crate.TakeDamage(0); return crate.Durability; }, 1);
    Check("演習6 TakeDamage(1) → Durability", () => { crate.TakeDamage(1); return crate.Durability; }, 0);
    Check("演習6 → IsDead", () => crate.IsDead, true);
    Check("演習6 壊れたあと TakeDamage(5) → Durability（0 より下にならない）",
        () => { crate.TakeDamage(5); return crate.Durability; }, 0);
    Check("演習6 IDamageable 型の変数を通して TakeDamage(1) → IsDead",
        () => { IDamageable d = new Crate(1); d.TakeDamage(1); return d.IsDead; }, true);
}

// ----- 演習7 -----
{
    Enemy slime = new Enemy("スライム", 30);
    Crate crate = new Crate(1);
    Golem golem = new Golem();
    Enemy dead = new Enemy("コウモリ", 12);
    dead.TakeDamage(999);
    List<IDamageable> targets = new List<IDamageable> { slime, crate, null, golem, dead };
    Check("演習7 damage 30 で [スライム 30, 木箱 1, null, ゴーレム 60, 倒れた敵] → 2",
        () => Exercises.HitAll(targets, 30), 2);
    Check("演習7 → スライムの Hp", () => slime.Hp, 0);
    Check("演習7 → ゴーレムの Hp（ダメージは半分）", () => golem.Hp, 45);
    Check("演習7 もう一度 damage 30（スライムと木箱はもう倒れている） → 0",
        () => Exercises.HitAll(targets, 30), 0);
    Check("演習7 → ゴーレムの Hp", () => golem.Hp, 30);
    Check("演習7 damage 0 → 0", () => Exercises.HitAll(targets, 0), 0);
    Check("演習7 targets が null → 0", () => Exercises.HitAll(null, 30), 0);
    Check("演習7 [] → 0", () => Exercises.HitAll(new List<IDamageable>(), 30), 0);
}

// ----- 演習8 -----
{
    ShieldEnemy guard = new ShieldEnemy("盾兵", 30);
    Check("演習8 初期状態 → HasShield", () => guard.HasShield, true);
    Check("演習8 初期状態 → Hp", () => guard.Hp, 30);
    Check("演習8 TakeDamage(0) → HasShield（盾は壊れない）",
        () => { guard.TakeDamage(0); return guard.HasShield; }, true);
    Check("演習8 TakeDamage(10) → HasShield（盾が壊れる）",
        () => { guard.TakeDamage(10); return guard.HasShield; }, false);
    Check("演習8 → Hp（盾で防いだので減らない）", () => guard.Hp, 30);
    Check("演習8 もう一度 TakeDamage(10) → Hp", () => { guard.TakeDamage(10); return guard.Hp; }, 20);
    Check("演習8 TakeDamage(25) → Hp（0 より下にならない）", () => { guard.TakeDamage(25); return guard.Hp; }, 0);

    ShieldEnemy a = new ShieldEnemy("盾兵A", 30);
    ShieldEnemy b = new ShieldEnemy("盾兵B", 30);
    Check("演習8 盾兵A だけを攻撃 → 盾兵B の HasShield",
        () => { a.TakeDamage(10); return b.HasShield; }, true);
    Check("演習8 IDamageable 型の変数を通して2回攻撃 → Hp（1回目は盾で防ぐ）",
        () =>
        {
            ShieldEnemy c = new ShieldEnemy("盾兵C", 30);
            IDamageable d = c;
            d.TakeDamage(10);
            d.TakeDamage(10);
            return c.Hp;
        }, 20);
}

// ----- 演習9 -----
{
    Troll troll = new Troll();
    Check("演習9 初期状態 → Hp", () => troll.Hp, 40);
    Check("演習9 満タンで Tick(3) → Hp（40 より上にならない）", () => { troll.Tick(3f); return troll.Hp; }, 40);
    Check("演習9 TakeDamage(10) → Hp", () => { troll.TakeDamage(10); return troll.Hp; }, 30);
    Check("演習9 Tick(0.75) → Hp（まだ 1 秒たまっていない）", () => { troll.Tick(0.75f); return troll.Hp; }, 30);
    Check("演習9 Tick(0.75) → Hp（1.5 秒たまったので 1 回復）", () => { troll.Tick(0.75f); return troll.Hp; }, 31);
    Check("演習9 Tick(2.5) → Hp（端数 0.5 秒 + 2.5 秒 = 3 秒で 3 回復）", () => { troll.Tick(2.5f); return troll.Hp; }, 34);
    Check("演習9 Tick(0.5) のあと TakeDamage(0) → Hp", () => { troll.Tick(0.5f); troll.TakeDamage(0); return troll.Hp; }, 34);
    Check("演習9 Tick(0.5) → Hp（TakeDamage(0) ではためた時間が消えない）",
        () => { troll.Tick(0.5f); return troll.Hp; }, 35);
    Check("演習9 Tick(0.75) のあと TakeDamage(5) → Hp", () => { troll.Tick(0.75f); troll.TakeDamage(5); return troll.Hp; }, 30);
    Check("演習9 Tick(0.5) → Hp（攻撃を受けて、ためた時間が 0 に戻った）",
        () => { troll.Tick(0.5f); return troll.Hp; }, 30);
    Check("演習9 Tick(0.5) → Hp（0 から 1 秒たまった）", () => { troll.Tick(0.5f); return troll.Hp; }, 31);
    Check("演習9 Tick(20) → Hp（MaxHp の 40 で止まる）", () => { troll.Tick(20f); return troll.Hp; }, 40);
    Check("演習9 TakeDamage(100) で倒したあと Tick(5) → Hp（倒れていたら回復しない）",
        () => { troll.TakeDamage(100); troll.Tick(5f); return troll.Hp; }, 0);

    Troll other = new Troll();
    Check("演習9 ITickable 型の List を通して Tick(2) → Hp",
        () =>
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

Console.WriteLine();
Console.WriteLine($"結果: {passed} / {total}");
if (passed == total)
{
    Console.WriteLine("全問正解。README 最後の「確認クイズ」をやったら第7章へ。");
}

// ===== ここから下は採点用の道具 =====

void Swap(Enemy e)
{
    e = new Mimic();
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
