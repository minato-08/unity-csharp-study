// 採点係。演習を解くためにこのファイルを読む必要はない。
// この章で `() => ...` の書き方（ラムダ式）と Func・Action を学ぶので、この章を終えればこのファイルは全部読めるはず。
// 演習5〜8 の採点では、イベントにラムダ式を登録して、いつ・何回・どんな引数で呼ばれたかを記録している。
//
// 演習のコードが途中でエラー（例外）を出しても採点が止まらないように、
// 1つずつ try / catch で囲んで調べている。

using System;
using System.Collections.Generic;

int passed = 0;
int total = 0;

Console.WriteLine("=== 第8章 演習の採点 ===");
Console.WriteLine();

// ----- 演習1（予想の答えを、実際にコードを動かした結果と比べる） -----
{
    Func<int, int> twice = x => x * 2;
    Func<int, int> plus3 = x => x + 3;
    Check("演習1 (a) plus3(twice(4))", () => Exercises.Ex1a, plus3(twice(4)));

    int countB = 0;
    Action ab = () => countB++;
    ab += () => countB += 10;
    ab();
    ab();
    Check("演習1 (b) 2つ登録して2回呼ぶ → count", () => Exercises.Ex1b, countB);

    int countC = 0;
    Action ac = () => countC++;
    ac -= () => countC++;
    ac();
    Check("演習1 (c) 別のラムダ式で -= してから呼ぶ → count", () => Exercises.Ex1c, countC);

    int n = 1;
    Func<int> get = () => n;
    n = 5;
    Check("演習1 (d) キャプチャした変数をあとで変える → get()", () => Exercises.Ex1d, get());

    List<Func<int>> listE = new List<Func<int>>();
    for (int i = 0; i < 3; i++)
    {
        listE.Add(() => i);
    }
    Check("演習1 (e) for 文の i をキャプチャ → list[0]()", () => Exercises.Ex1e, listE[0]());

    List<Func<int>> listF = new List<Func<int>>();
    foreach (int v in new int[] { 0, 1, 2 })
    {
        listF.Add(() => v);
    }
    Check("演習1 (f) foreach 文の v をキャプチャ → list[0]()", () => Exercises.Ex1f, listF[0]());

    Enemy ga = new Enemy("スライムA", 30, 5);
    Enemy gb = new Enemy("スライムB", 30, 5);
    Enemy gTarget = ga;
    Action gHit = () => gTarget.TakeDamage(10);
    gTarget = gb;
    gHit();
    Check("演習1 (g) ラムダ式の中の target → a.Hp", () => Exercises.Ex1g, ga.Hp);

    Enemy ha = new Enemy("スライムA", 30, 5);
    Enemy hb = new Enemy("スライムB", 30, 5);
    Enemy hTarget = ha;
    Action<int> hHit = hTarget.TakeDamage;
    hTarget = hb;
    hHit(10);
    Check("演習1 (h) target.TakeDamage を直接入れる → a.Hp", () => Exercises.Ex1h, ha.Hp);
}

// ----- 演習2 -----
{
    Enemy goblin = new Enemy("ゴブリン", 20, 8);
    goblin.TakeDamage(999);
    List<Enemy> list = new List<Enemy> { new Enemy("スライム", 30, 5), goblin, new Enemy("オーク", 50, 12) };
    Check("演習2 e => e.IsDead → 1", () => Exercises.CountIf(list, e => e.IsDead), 1);
    Check("演習2 e => e.Hp >= 30 → 2", () => Exercises.CountIf(list, e => e.Hp >= 30), 2);
    Check("演習2 e => true → 3", () => Exercises.CountIf(list, e => true), 3);
    Check("演習2 null の要素を飛ばす（[null, スライム] と e => true） → 1",
        () => Exercises.CountIf(new List<Enemy> { null, new Enemy("スライム", 30, 5) }, e => true), 1);
    Check("演習2 null の要素を condition に渡さない（e.Hp を読むと落ちる条件） → 1",
        () => Exercises.CountIf(new List<Enemy> { null, new Enemy("スライム", 30, 5) }, e => e.Hp > 0), 1);
    Check("演習2 enemies が null → 0", () => Exercises.CountIf(null, e => true), 0);
    Check("演習2 condition が null → 0", () => Exercises.CountIf(list, null), 0);
    Check("演習2 [] → 0", () => Exercises.CountIf(new List<Enemy>(), e => true), 0);
}

// ----- 演習3 -----
{
    Enemy alive = new Enemy("スライム", 30, 5);
    Enemy dead = new Enemy("ゴブリン", 20, 50);
    dead.TakeDamage(999);
    Enemy strong = new Enemy("オーク", 30, 10);
    Enemy weak = new Enemy("コボルト", 30, 9);

    Check("演習3 IsAlive(Hp 30) → true", () => Exercises.IsAlive(alive), true);
    Check("演習3 IsAlive(Hp 0) → false", () => Exercises.IsAlive(dead), false);
    Check("演習3 IsStrong(Hp 30・攻撃力 10) → true", () => Exercises.IsStrong(strong), true);
    Check("演習3 IsStrong(Hp 30・攻撃力 9) → false", () => Exercises.IsStrong(weak), false);
    Check("演習3 IsStrong(Hp 0・攻撃力 50) → false", () => Exercises.IsStrong(dead), false);

    Enemy hp10 = new Enemy("A", 30, 5);
    hp10.TakeDamage(20);
    Enemy hp11 = new Enemy("B", 30, 5);
    hp11.TakeDamage(19);
    Check("演習3 MakeHpAtMost(10) に Hp 10 → true", () => Exercises.MakeHpAtMost(10)(hp10), true);
    Check("演習3 MakeHpAtMost(10) に Hp 11 → false", () => Exercises.MakeHpAtMost(10)(hp11), false);
    Check("演習3 MakeHpAtMost(10) に Hp 0 → false", () => Exercises.MakeHpAtMost(10)(dead), false);
    Check("演習3 MakeHpAtMost(11) に Hp 11 → true（limit ごとに別の条件になる）", () => Exercises.MakeHpAtMost(11)(hp11), true);

    List<Enemy> list = new List<Enemy> { alive, dead, strong, weak, null };
    Check("演習3 CountIf(list, IsAlive) → 3", () => Exercises.CountIf(list, Exercises.IsAlive), 3);
    Check("演習3 CountIf(list, IsStrong) → 1", () => Exercises.CountIf(list, Exercises.IsStrong), 1);
}

// ----- 演習4 -----
{
    Check("演習4 10、[×2, -3] → 17",
        () => Exercises.ApplyModifiers(10, new List<Func<int, int>> { x => x * 2, x => x - 3 }), 17);
    Check("演習4 10、[-3, ×2] → 14（かける順番で結果が変わる）",
        () => Exercises.ApplyModifiers(10, new List<Func<int, int>> { x => x - 3, x => x * 2 }), 14);
    Check("演習4 10、[-20] → 0（0 より下にしない）",
        () => Exercises.ApplyModifiers(10, new List<Func<int, int>> { x => x - 20 }), 0);
    Check("演習4 10、[-20, +5] → 0（途中ではなく最後の結果だけを 0 にそろえる）",
        () => Exercises.ApplyModifiers(10, new List<Func<int, int>> { x => x - 20, x => x + 5 }), 0);
    Check("演習4 10、[-10] → 0", () => Exercises.ApplyModifiers(10, new List<Func<int, int>> { x => x - 10 }), 0);
    Check("演習4 10、null → 10", () => Exercises.ApplyModifiers(10, null), 10);
    Check("演習4 10、[null, +1] → 11",
        () => Exercises.ApplyModifiers(10, new List<Func<int, int>> { null, x => x + 1 }), 11);
    Check("演習4 10、[] → 10", () => Exercises.ApplyModifiers(10, new List<Func<int, int>>()), 10);
}

// ----- 演習5 -----
{
    Health h = new Health(30);
    Check("演習5 購読者がいないときに TakeDamage(10) → Hp（例外を出さない）",
        () => { h.TakeDamage(10); return h.Hp; }, 20);

    List<string> log = new List<string>();
    h.Changed += (hp, max) => log.Add($"Changed {hp}/{max}");
    h.Died += () => log.Add("Died");

    Check("演習5 TakeDamage(5) → 発生したイベント",
        () => { log.Clear(); h.TakeDamage(5); return Join(log); }, "Changed 15/30");
    Check("演習5 TakeDamage(0) と TakeDamage(-2) → 発生したイベント（なし）",
        () => { log.Clear(); h.TakeDamage(0); h.TakeDamage(-2); return Join(log); }, "");
    Check("演習5 → Hp", () => h.Hp, 15);
    Check("演習5 Heal(10) → 発生したイベント",
        () => { log.Clear(); h.Heal(10); return Join(log); }, "Changed 25/30");
    Check("演習5 Heal(10) → 発生したイベント（MaxHp で止まる）",
        () => { log.Clear(); h.Heal(10); return Join(log); }, "Changed 30/30");
    Check("演習5 満タンで Heal(5) → 発生したイベント（Hp が変わらないので発生しない）",
        () => { log.Clear(); h.Heal(5); return Join(log); }, "");
    Check("演習5 Heal(0) と Heal(-3) → 発生したイベント（なし）",
        () => { log.Clear(); h.TakeDamage(1); log.Clear(); h.Heal(0); h.Heal(-3); return Join(log); }, "");
    Check("演習5 TakeDamage(100) → 発生したイベントと順番",
        () => { log.Clear(); h.TakeDamage(100); return Join(log); }, "Changed 0/30 → Died");
    Check("演習5 倒れたあとで TakeDamage(5) と Heal(10) → 発生したイベント（なし）",
        () => { log.Clear(); h.TakeDamage(5); h.Heal(10); return Join(log); }, "");
    Check("演習5 → Hp（倒れたら回復しない）", () => h.Hp, 0);

    Check("演習5 Changed だけ購読して倒す → 例外を出さない（Died の購読者がいない）",
        () =>
        {
            Health h2 = new Health(10);
            int changed = 0;
            h2.Changed += (hp, max) => changed++;
            h2.TakeDamage(10);
            return changed;
        }, 1);
    Check("演習5 Died に2人が購読 → 2人とも呼ばれる",
        () =>
        {
            Health h3 = new Health(10);
            int calls = 0;
            h3.Died += () => calls++;
            h3.Died += () => calls += 10;
            h3.TakeDamage(10);
            return calls;
        }, 11);
}

// ----- 演習6 -----
{
    ScoreBoard board = new ScoreBoard();
    Health e1 = new Health(10);
    Health e2 = new Health(10);
    Run(() => { board.Watch(e1, 100); board.Watch(e2, 300); });
    Check("演習6 Watch しただけ → Score", () => board.Score, 0);
    Check("演習6 1体目（100 点）を倒す → Score", () => { e1.TakeDamage(10); return board.Score; }, 100);
    Check("演習6 2体目に 5 ダメージ（まだ倒れない） → Score", () => { e2.TakeDamage(5); return board.Score; }, 100);
    Check("演習6 2体目（300 点）を倒す → Score", () => { e2.TakeDamage(5); return board.Score; }, 400);
    Check("演習6 Watch(null, 50) → Score（何もしない）", () => { board.Watch(null, 50); return board.Score; }, 400);

    Check("演習6 3体を順に Watch して、最後の敵だけ倒す → その敵の点数が入る",
        () =>
        {
            ScoreBoard b = new ScoreBoard();
            Health x = new Health(5);
            Health y = new Health(5);
            Health z = new Health(5);
            b.Watch(x, 10);
            b.Watch(y, 20);
            b.Watch(z, 30);
            z.TakeDamage(5);
            return b.Score;
        }, 30);
    Check("演習6 2つの ScoreBoard が同じ敵を Watch → 両方に点数が入る",
        () =>
        {
            ScoreBoard b1 = new ScoreBoard();
            ScoreBoard b2 = new ScoreBoard();
            Health x = new Health(5);
            b1.Watch(x, 50);
            b2.Watch(x, 70);
            x.TakeDamage(5);
            return b1.Score + b2.Score;
        }, 120);
}

// ----- 演習7 -----
{
    ScoreBoard board = new ScoreBoard();
    Health e1 = new Health(10);
    Check("演習7 Watch → Unwatch → 倒す → Score（購読を解除したので増えない）",
        () => { board.Watch(e1, 100); board.Unwatch(e1); e1.TakeDamage(10); return board.Score; }, 0);
    Check("演習7 Watch していない敵を Unwatch → Score（例外を出さない）",
        () => { board.Unwatch(new Health(10)); return board.Score; }, 0);
    Check("演習7 Unwatch(null) → Score（例外を出さない）", () => { board.Unwatch(null); return board.Score; }, 0);

    Health e2 = new Health(10);
    Check("演習7 同じ敵を2回 Watch（100 点、999 点）して倒す → Score（1回だけ、最初の点数で加算）",
        () => { board.Watch(e2, 100); board.Watch(e2, 999); e2.TakeDamage(10); return board.Score; }, 100);

    Health e3 = new Health(10);
    Check("演習7 Watch(10 点) → Unwatch → Watch(50 点) → 倒す → Score（新しい点数で1回だけ加算）",
        () => { board.Watch(e3, 10); board.Unwatch(e3); board.Watch(e3, 50); e3.TakeDamage(10); return board.Score; }, 150);

    Health e4 = new Health(10);
    Check("演習7 Watch → Unwatch を2回 → 倒す → Score（2回目の Unwatch で例外を出さない）",
        () => { board.Watch(e4, 10); board.Unwatch(e4); board.Unwatch(e4); e4.TakeDamage(10); return board.Score; }, 150);

    Check("演習7 2体を Watch して、片方だけ Unwatch → 両方倒す → Score（もう片方の点数だけ入る）",
        () =>
        {
            ScoreBoard b = new ScoreBoard();
            Health x = new Health(5);
            Health y = new Health(5);
            b.Watch(x, 10);
            b.Watch(y, 20);
            b.Unwatch(x);
            x.TakeDamage(5);
            y.TakeDamage(5);
            return b.Score;
        }, 20);
}

// ----- 演習8 -----
{
    Health a = new Health(10);
    Health b = new Health(10);
    Health dead = new Health(10);
    dead.TakeDamage(10);
    StageWatcher w = null;
    Run(() => { w = new StageWatcher(new List<Health> { a, null, dead, b }); });

    int cleared = 0;
    Run(() => { w.Cleared += () => cleared++; });
    Check("演習8 [敵A, null, 倒れた敵, 敵B] → Remaining", () => w.Remaining, 2);
    Check("演習8 → IsCleared", () => w.IsCleared, false);
    Check("演習8 敵A を倒す → Remaining", () => { a.TakeDamage(10); return w.Remaining; }, 1);
    Check("演習8 → Cleared が発生した回数", () => cleared, 0);
    Check("演習8 倒れた敵A をもう一度攻撃 → Remaining（減らない）", () => { a.TakeDamage(10); return w.Remaining; }, 1);
    Check("演習8 敵B に 3 ダメージ → Remaining", () => { b.TakeDamage(3); return w.Remaining; }, 1);
    Check("演習8 敵B を倒す → Remaining", () => { b.TakeDamage(7); return w.Remaining; }, 0);
    Check("演習8 → IsCleared", () => w.IsCleared, true);
    Check("演習8 → Cleared が発生した回数", () => cleared, 1);

    Check("演習8 enemies が null → Remaining", () => new StageWatcher(null).Remaining, 0);
    Check("演習8 enemies が null → IsCleared", () => new StageWatcher(null).IsCleared, true);
    Check("演習8 全員倒れている → IsCleared", () => new StageWatcher(new List<Health> { dead }).IsCleared, true);
    Check("演習8 Cleared の購読者がいないまま全滅させる → IsCleared（例外を出さない）",
        () =>
        {
            Health x = new Health(5);
            StageWatcher sw = new StageWatcher(new List<Health> { x });
            x.TakeDamage(5);
            return sw.IsCleared;
        }, true);
    Check("演習8 ScoreBoard と StageWatcher が同じ敵を見ている → 両方に届く",
        () =>
        {
            Health x = new Health(5);
            ScoreBoard sb = new ScoreBoard();
            sb.Watch(x, 100);
            StageWatcher sw = new StageWatcher(new List<Health> { x });
            int c = 0;
            sw.Cleared += () => c++;
            x.TakeDamage(5);
            return $"Score {sb.Score} / Cleared {c}";
        }, "Score 100 / Cleared 1");
}

Console.WriteLine();
Console.WriteLine($"結果: {passed} / {total}");
if (passed == total)
{
    Console.WriteLine("全問正解。README 最後の「確認クイズ」をやったら、Part 1 は完了です。");
}

// ===== ここから下は採点用の道具 =====

string Join(List<string> items)
{
    return string.Join(" → ", items);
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
