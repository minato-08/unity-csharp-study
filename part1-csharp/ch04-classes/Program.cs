// 採点係。演習を解くためにこのファイルを読む必要はない。
// （`() => ...` の書き方はラムダと呼ばれ、第8章でやる。そこまで進むと全部読めるようになる）
//
// 演習のコードが途中でエラー（例外）を出しても採点が止まらないように、
// 1つずつ try / catch で囲んで調べている。

using System;
using System.Collections.Generic;

int passed = 0;
int total = 0;

Console.WriteLine("=== 第4章 演習の採点 ===");
Console.WriteLine();

// ----- 演習1 -----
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

// ----- 演習2 -----
{
    Enemy slime = null;
    Enemy boss = null;
    Run(() => { slime = new Enemy("スライム", 30); boss = new Enemy("ボス", 500); });
    Check("演習2 new Enemy(\"スライム\", 30) の Name", () => slime.Name, "スライム");
    Check("演習2 new Enemy(\"スライム\", 30) の MaxHp", () => slime.MaxHp, 30);
    Check("演習2 new Enemy(\"スライム\", 30) の Hp", () => slime.Hp, 30);
    Check("演習2 new Enemy(\"ボス\", 500) の Hp（スライムとは別）", () => boss.Hp, 500);
}

// ----- 演習3（演習2 ができていなくても調べられるように、フィールドを直接設定する） -----
{
    Enemy e = MakeEnemy("スライム", 30, 30);
    Check("演習3 Hp 30 → TakeDamage(10) → Hp", () => { e.TakeDamage(10); return e.Hp; }, 20);
    Check("演習3 Hp 20 → TakeDamage(-5) → Hp（変わらない）", () => { e.TakeDamage(-5); return e.Hp; }, 20);
    Check("演習3 Hp 20 → TakeDamage(0) → Hp（変わらない）", () => { e.TakeDamage(0); return e.Hp; }, 20);
    Check("演習3 Hp 20 → TakeDamage(50) → Hp（0 で止まる）", () => { e.TakeDamage(50); return e.Hp; }, 0);
    Enemy other = MakeEnemy("ゴブリン", 40, 40);
    Check("演習3 別の敵の Hp は変わっていない", () => other.Hp, 40);
}

// ----- 演習4 -----
{
    Check("演習4 Hp 0 → IsDead", () => MakeEnemy("a", 30, 0).IsDead, true);
    Check("演習4 Hp 1 → IsDead", () => MakeEnemy("a", 30, 1).IsDead, false);
    Check("演習4 Hp -3 → IsDead", () => MakeEnemy("a", 30, -3).IsDead, true);
    CheckFloat("演習4 Hp 15 / MaxHp 30 → HpRatio", () => MakeEnemy("a", 30, 15).HpRatio, 0.5f);
    CheckFloat("演習4 Hp 30 / MaxHp 30 → HpRatio", () => MakeEnemy("a", 30, 30).HpRatio, 1f);
    CheckFloat("演習4 Hp 10 / MaxHp 40 → HpRatio", () => MakeEnemy("a", 40, 10).HpRatio, 0.25f);
    CheckFloat("演習4 Hp 0 / MaxHp 30 → HpRatio", () => MakeEnemy("a", 30, 0).HpRatio, 0f);
}

// ----- 演習5 -----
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

// ----- 演習6 -----
{
    Check("演習6 [Hp 30, 0, 12] → 2",
        () => Exercises.WeakestAliveIndex(Party(30, 0, 12)), 2);
    Check("演習6 [Hp 0, 50, 40] → 2（0番目は倒れている）",
        () => Exercises.WeakestAliveIndex(Party(0, 50, 40)), 2);
    Check("演習6 [Hp 1000, 800, 900] → 1",
        () => Exercises.WeakestAliveIndex(Party(1000, 800, 900)), 1);
    Check("演習6 [Hp 7, 7] → 0（同じなら小さいインデックス）",
        () => Exercises.WeakestAliveIndex(Party(7, 7)), 0);
    Check("演習6 [Hp 0] → -1",
        () => Exercises.WeakestAliveIndex(Party(0)), -1);
    Check("演習6 [] → -1",
        () => Exercises.WeakestAliveIndex(Party()), -1);
}

// ----- 演習7 -----
{
    Inventory bag = new Inventory();
    Check("演習7 空のとき CountOf(\"薬\")", () => bag.CountOf("薬"), 0);
    Check("演習7 Add(\"薬\", 3) → CountOf(\"薬\")", () => { bag.Add("薬", 3); return bag.CountOf("薬"); }, 3);
    Check("演習7 Add(\"薬\", 2) → CountOf(\"薬\")", () => { bag.Add("薬", 2); return bag.CountOf("薬"); }, 5);
    Check("演習7 Add(\"剣\", 1) → CountOf(\"剣\")", () => { bag.Add("剣", 1); return bag.CountOf("剣"); }, 1);
    Check("演習7 Use(\"剣\") の戻り値", () => bag.Use("剣"), true);
    Check("演習7 Use(\"剣\") のあとの CountOf(\"剣\")", () => bag.CountOf("剣"), 0);
    Check("演習7 剣 0 個で Use(\"剣\") の戻り値", () => bag.Use("剣"), false);
    Check("演習7 剣 0 個で Use(\"剣\") のあとの CountOf(\"剣\")（マイナスにならない）", () => bag.CountOf("剣"), 0);
    Check("演習7 持っていない Use(\"弓\") の戻り値", () => bag.Use("弓"), false);
    Check("演習7 薬の個数は変わっていない", () => bag.CountOf("薬"), 5);
}

// ----- 演習8 -----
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

Console.WriteLine();
Console.WriteLine($"結果: {passed} / {total}");
if (passed == total)
{
    Console.WriteLine("全問正解。README 最後の「確認クイズ」をやったら第5章へ。");
}

// ===== ここから下は採点用の道具 =====

Enemy MakeEnemy(string name, int maxHp, int hp)
{
    // 演習2 のコンストラクタに頼らず、フィールドを直接書き換えて作る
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
