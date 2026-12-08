// 採点係。演習を解くためにこのファイルを読む必要はない。
// （`() => ...` の書き方はラムダと呼ばれ、第8章でやる。そこまで進むと全部読めるようになる）
//
// 演習のコードが途中でエラー（例外）を出しても採点が止まらないように、
// 1つずつ try / catch で囲んで調べている。

using System;
using System.Collections.Generic;

int passed = 0;
int total = 0;

Console.WriteLine("=== 第5章 演習の採点 ===");
Console.WriteLine();

// ----- 演習1（予想の答えを、実際にコードを動かした結果と比べる） -----
{
    int a = 10;
    int b = a;
    b = 20;
    Check("演習1 (a) int を代入したあと b を変えた → a", () => Exercises.Ex1a, a);

    Enemy x = new Enemy("スライム", 30);
    Enemy y = x;
    y.TakeDamage(10);
    Check("演習1 (b) Enemy を代入したあと y にダメージ → x.Hp", () => Exercises.Ex1b, x.Hp);

    Vec2 p = new Vec2(1f, 2f);
    Vec2 q = p;
    q.X = 5f;
    Check("演習1 (c) Vec2 を代入したあと q.X を変えた → p.X", () => Exercises.Ex1c, p.X);

    int[] arr = { 1, 2, 3 };
    int[] other = arr;
    other[0] = 99;
    Check("演習1 (d) 配列を代入したあと other[0] を変えた → arr[0]", () => Exercises.Ex1d, arr[0]);

    Enemy s1 = new Enemy("スライム", 30);
    Hit(s1);
    Check("演習1 (e) Hit(s) のあと → s.Hp", () => Exercises.Ex1e, s1.Hp);

    Enemy s2 = new Enemy("スライム", 30);
    Replace(s2);
    Check("演習1 (f) Replace(s) のあと → s.MaxHp", () => Exercises.Ex1f, s2.MaxHp);
}

// ----- 演習2 -----
{
    int[] source = { 10, 20, 30 };
    int[] copy = null;
    Run(() => { copy = Exercises.CopyArray(source); });
    Check("演習2 { 10, 20, 30 } のコピーの長さ", () => copy.Length, 3);
    Check("演習2 コピーの要素", () => $"{copy[0]} {copy[1]} {copy[2]}", "10 20 30");
    Check("演習2 コピーは source とは別の配列", () => ReferenceEquals(copy, source), false);
    Check("演習2 コピーの [0] を 99 にしても source[0] は 10 のまま", () => { copy[0] = 99; return source[0]; }, 10);
    Check("演習2 空の配列 { } のコピーの長さ", () => Exercises.CopyArray(new int[0]).Length, 0);
}

// ----- 演習3 -----
{
    Check("演習3 スライム → NameOrNone", () => Exercises.NameOrNone(new Enemy("スライム", 30)), "スライム");
    Check("演習3 null → NameOrNone", () => Exercises.NameOrNone(null), "なし");
}

// ----- 演習4 -----
{
    Check("演習4 [Hp 30, null, Hp 0, Hp 12] → 2",
        () => Exercises.CountAlive(Party(30, null, 0, 12)), 2);
    Check("演習4 [null, null] → 0",
        () => Exercises.CountAlive(Party(null, null)), 0);
    Check("演習4 [Hp 5, Hp 5, Hp 5] → 3",
        () => Exercises.CountAlive(Party(5, 5, 5)), 3);
    Check("演習4 [] → 0",
        () => Exercises.CountAlive(Party()), 0);
    Check("演習4 List そのものが null → 0",
        () => Exercises.CountAlive(null), 0);
}

// ----- 演習5 -----
{
    Enemy slime = new Enemy("スライム", 30);
    Enemy goblin1 = new Enemy("ゴブリン", 50);
    Enemy goblin2 = new Enemy("ゴブリン", 50);
    List<Enemy> list = new List<Enemy> { slime, null, goblin1, goblin2 };
    Check("演習5 \"ゴブリン\" → List の中の最初のゴブリンそのもの",
        () => ReferenceEquals(Exercises.FindByName(list, "ゴブリン"), goblin1), true);
    Check("演習5 \"スライム\" → List の中のスライムそのもの",
        () => ReferenceEquals(Exercises.FindByName(list, "スライム"), slime), true);
    Check("演習5 \"ボス\" → null",
        () => Exercises.FindByName(list, "ボス") == null, true);
    Check("演習5 [null, null] で \"スライム\" → null",
        () => Exercises.FindByName(new List<Enemy> { null, null }, "スライム") == null, true);
    Check("演習5 見つけた敵にダメージ → List の中のゴブリンの Hp も減る",
        () => { Exercises.FindByName(list, "ゴブリン").TakeDamage(20); return goblin1.Hp; }, 30);
}

// ----- 演習6 -----
{
    Transform2D t = new Transform2D();
    t.Position = new Vec2(1f, 2f);
    Check("演習6 (1, 2) → SetX(t, 5f) → Position", () => { Exercises.SetX(t, 5f); return t.Position; }, new Vec2(5f, 2f));
    Check("演習6 (5, 2) → SetX(t, -3f) → Position", () => { Exercises.SetX(t, -3f); return t.Position; }, new Vec2(-3f, 2f));
    Transform2D other = new Transform2D();
    other.Position = new Vec2(7f, 8f);
    Check("演習6 別の Transform2D の Position は変わっていない", () => other.Position, new Vec2(7f, 8f));
}

// ----- 演習7 -----
{
    List<Enemy> list = new List<Enemy>
    {
        new Enemy("スライム", 30), new Enemy("スライム", 30), null, new Enemy("ゴブリン", 50),
    };
    Dictionary<string, int> counts = null;
    Run(() => { counts = Exercises.CountByName(list); });
    Check("演習7 [スライム, スライム, null, ゴブリン] → 登録されたキーの数", () => counts.Count, 2);
    Check("演習7 → \"スライム\" の数", () => counts["スライム"], 2);
    Check("演習7 → \"ゴブリン\" の数", () => counts["ゴブリン"], 1);
    Check("演習7 → \"ボス\" は登録されていない", () => counts.ContainsKey("ボス"), false);
    Check("演習7 [] → 空の Dictionary（null ではない）", () => Exercises.CountByName(new List<Enemy>()).Count, 0);
}

// ----- 演習8 -----
{
    Turret turret = new Turret();
    Check("演習8 new Turret() → HasTarget", () => turret.HasTarget, false);
    Check("演習8 狙う敵がいないとき Fire(10)", () => turret.Fire(10), false);

    Enemy slime = new Enemy("スライム", 30);
    Check("演習8 SetTarget(スライム) → HasTarget", () => { turret.SetTarget(slime); return turret.HasTarget; }, true);
    Check("演習8 Target は渡したスライムそのもの", () => ReferenceEquals(turret.Target, slime), true);
    Check("演習8 Fire(10) の戻り値", () => turret.Fire(10), true);
    Check("演習8 Fire(10) のあと、元の変数 slime の Hp", () => slime.Hp, 20);
    Check("演習8 Fire(0) の戻り値（撃たない）", () => turret.Fire(0), false);
    Check("演習8 Fire(-5) のあとの slime.Hp（変わらない）", () => { turret.Fire(-5); return slime.Hp; }, 20);
    Check("演習8 Fire(0) のあとも狙い続けている", () => turret.HasTarget, true);
    Check("演習8 Fire(25) で倒した → 戻り値", () => turret.Fire(25), true);
    Check("演習8 倒したあとの slime.Hp", () => slime.Hp, 0);
    Check("演習8 倒したあとの Target は null", () => turret.Target == null, true);
    Check("演習8 倒したあと Fire(10)", () => turret.Fire(10), false);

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
    Check("演習8 → t2.Fire(5)", () => t2.Fire(5), false);
    Check("演習8 → t2.Fire(5) のあと t2.Target は null", () => t2.Target == null, true);

    Enemy e1 = new Enemy("スライム", 30);
    Enemy e2 = new Enemy("ゴブリン", 50);
    Turret t3 = new Turret();
    Check("演習8 SetTarget を2回呼ぶと、あとの敵に切り替わる",
        () => { t3.SetTarget(e1); t3.SetTarget(e2); t3.Fire(10); return $"{e1.Hp} {e2.Hp}"; }, "30 40");
}

// ----- 演習9 -----
{
    PlayerState player = new PlayerState();
    player.Hp = 80;
    player.Position = new Vec2(3f, 4f);
    player.Items.Add("鍵");

    PlayerState save = null;
    Run(() => { save = player.Clone(); });
    Check("演習9 Clone() は null ではない", () => save != null, true);
    Check("演習9 Clone() は元とは別のオブジェクト", () => ReferenceEquals(save, player), false);
    Check("演習9 Clone() の Hp", () => save.Hp, 80);
    Check("演習9 Clone() の Position", () => save.Position, new Vec2(3f, 4f));
    Check("演習9 Clone() の Items", () => string.Join(",", save.Items), "鍵");
    Check("演習9 Clone() の Items は元とは別の List", () => ReferenceEquals(save.Items, player.Items), false);

    Run(() =>
    {
        player.Hp = 10;
        player.Position = new Vec2(9f, 9f);
        player.Items.Add("剣");
    });
    Check("演習9 セーブのあと元の Hp を 10 にした → セーブの Hp", () => save.Hp, 80);
    Check("演習9 セーブのあと元の Position を変えた → セーブの Position", () => save.Position, new Vec2(3f, 4f));
    Check("演習9 セーブのあと元に \"剣\" を追加 → セーブの Items", () => string.Join(",", save.Items), "鍵");
    Check("演習9 セーブ側に \"盾\" を追加 → 元の Items",
        () => { save.Items.Add("盾"); return string.Join(",", player.Items); }, "鍵,剣");

    PlayerState empty = new PlayerState();
    Check("演習9 アイテムなしの PlayerState の Clone() の Items（null ではなく空）",
        () => empty.Clone().Items.Count, 0);
}

Console.WriteLine();
Console.WriteLine($"結果: {passed} / {total}");
if (passed == total)
{
    Console.WriteLine("全問正解。README 最後の「確認クイズ」をやったら第6章へ。");
}

// ===== ここから下は採点用の道具 =====

void Hit(Enemy e)
{
    e.TakeDamage(5);
}

void Replace(Enemy e)
{
    e = new Enemy("ボス", 500);
}

// Party(30, null, 0) のように書くと、Hp 30 の敵・null・Hp 0 の敵が入った List を作る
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
