// 採点プログラム。問題を解くためにこのファイルを読む必要はありません。
// この章で `() => ...` の書き方（ラムダ式）と Func・Action を学ぶので、この章を終えればこのファイルも読めるようになります。
//
// 使い方:
//   dotnet run             … 練習問題と総合演習のすべてを採点
//   dotnet run -- p        … 練習問題すべてを採点（practice でも可）
//   dotnet run -- p1       … 指定した節の練習問題のみ（p1〜p6）
//   dotnet run -- ex       … 総合演習すべてを採点（exercises でも可）
//   dotnet run -- ex1      … 指定した演習のみ（ex1〜ex9）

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
    Console.WriteLine("=== 第8章 練習問題・総合演習の採点 ===");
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
        Console.WriteLine("全問正解です。README 最後の「確認クイズ」を終えたら Part 1 は完了です。");
    }
}
else if (mode == "p" || mode == "practice")
{
    Console.WriteLine("=== 第8章 練習問題の採点 ===");
    Console.WriteLine();
    RunAllPractice();
    Console.WriteLine();
    Console.WriteLine($"結果（練習問題）: {passed} / {total}");
}
else if (mode == "p1" || mode == "p2" || mode == "p3" || mode == "p4" || mode == "p5" || mode == "p6")
{
    Console.WriteLine($"=== 第8章 練習{mode.Substring(1)} の採点 ===");
    Console.WriteLine();
    RunPractice(mode);
    Console.WriteLine();
    Console.WriteLine($"結果（練習{mode.Substring(1)}）: {passed} / {total}");
}
else if (mode == "ex" || mode == "exercises")
{
    Console.WriteLine("=== 第8章 総合演習の採点 ===");
    Console.WriteLine();
    RunAllExercises();
    Console.WriteLine();
    Console.WriteLine($"結果（総合演習）: {passed} / {total}");
}
else if (mode == "ex1" || mode == "ex2" || mode == "ex3" || mode == "ex4" || mode == "ex5"
    || mode == "ex6" || mode == "ex7" || mode == "ex8" || mode == "ex9")
{
    Console.WriteLine($"=== 第8章 演習{mode.Substring(2)} の採点 ===");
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
    RunPractice("p6");
}

void RunPractice(string target)
{
    switch (target)
    {
        case "p1":
            {
                Check("練習1-1 RunCalc(10, d => d * 2) → 20", () => Practice.RunCalc(10, d => d * 2), 20);
                Check("練習1-1 RunCalc(10, null) → 10", () => Practice.RunCalc(10, null), 10);
                Check("練習1-2 BindTakeDamage(slime) を呼ぶと slime.Hp が減る",
                    () =>
                    {
                        Enemy slime = new Enemy("スライム", 30, 5);
                        DamageAction hit = Practice.BindTakeDamage(slime);
                        hit(12);
                        return slime.Hp;
                    }, 18);
                Check("練習1-2 BindTakeDamage(null) → null", () => Practice.BindTakeDamage(null) == null, true);
            }
            break;

        case "p2":
            {
                Check("練習2-1 ApplyBonus(100, s => s + 50) → 150", () => Practice.ApplyBonus(100, s => s + 50), 150);
                Check("練習2-1 ApplyBonus(100, null) → 100", () => Practice.ApplyBonus(100, null), 100);
                Check("練習2-2 Repeat(3, ...) → 3 回呼ばれる",
                    () =>
                    {
                        int count = 0;
                        Practice.Repeat(3, () => count++);
                        return count;
                    }, 3);
                Check("練習2-2 Repeat(0, ...) → 0 回（呼ばれない）",
                    () =>
                    {
                        int count = 0;
                        Practice.Repeat(0, () => count++);
                        return count;
                    }, 0);
                Check("練習2-2 Repeat(3, null) → 例外を出さない",
                    () =>
                    {
                        Practice.Repeat(3, null);
                        return true;
                    }, true);
            }
            break;

        case "p3":
            {
                Check("練習3-1 CreateDamageMultiplier(3)(10) → 30", () => Practice.CreateDamageMultiplier(3)(10), 30);
                Check("練習3-1 CreateDamageMultiplier(2)(7) → 14", () => Practice.CreateDamageMultiplier(2)(7), 14);
                Check("練習3-2 CreateClampedAdder(5, 10)(3) → 8", () => Practice.CreateClampedAdder(5, 10)(3), 8);
                Check("練習3-2 CreateClampedAdder(5, 10)(7) → 10（max で止まる）", () => Practice.CreateClampedAdder(5, 10)(7), 10);
                Check("練習3-3 CreateStageButtons(3, log) で各ボタンを順に押す → \"0, 1, 2\"",
                    () =>
                    {
                        List<int> log = new List<int>();
                        List<Action> buttons = Practice.CreateStageButtons(3, log);
                        buttons[0]();
                        buttons[1]();
                        buttons[2]();
                        return string.Join(", ", log);
                    }, "0, 1, 2");
                Check("練習3-3 CreateStageButtons(0, log) → 要素数 0",
                    () => Practice.CreateStageButtons(0, new List<int>()).Count, 0);
                Check("練習3-3 CreateStageButtons(3, null) → 要素数 0（例外を出さない）",
                    () => Practice.CreateStageButtons(3, null).Count, 0);
            }
            break;

        case "p4":
            {
                Enemy slime = new Enemy("スライム", 30, 5);
                Enemy orc = new Enemy("オーク", 50, 12);
                List<Enemy> list = new List<Enemy> { null, slime, orc };
                Check("練習4-1 FindFirst(list, e => e.Hp >= 40) → オーク",
                    () => Practice.FindFirst(list, e => e.Hp >= 40)?.Name, "オーク");
                Check("練習4-1 FindFirst(list, e => e.Hp >= 100) → null",
                    () => Practice.FindFirst(list, e => e.Hp >= 100) == null, true);
                Check("練習4-1 FindFirst(null, e => true) → null",
                    () => Practice.FindFirst(null, e => true) == null, true);
                Check("練習4-2 ApplyToAll で全敵に 5 ダメージ（null 要素を飛ばす）",
                    () =>
                    {
                        Enemy a = new Enemy("A", 20, 5);
                        Enemy b = new Enemy("B", 30, 5);
                        Practice.ApplyToAll(new List<Enemy> { a, null, b }, e => e.TakeDamage(5));
                        return $"{a.Hp}/{b.Hp}";
                    }, "15/25");
                Check("練習4-2 ApplyToAll(null, ...) / action が null → 例外を出さない",
                    () =>
                    {
                        Practice.ApplyToAll(null, e => e.TakeDamage(5));
                        Practice.ApplyToAll(list, null);
                        return true;
                    }, true);
            }
            break;

        case "p5":
            {
                Check("練習5-1 SafeCall(null) → 例外を出さない",
                    () =>
                    {
                        Practice.SafeCall(null);
                        return true;
                    }, true);
                Check("練習5-1 SafeCall(action) → 1 回呼ばれる",
                    () =>
                    {
                        int n = 0;
                        Practice.SafeCall(() => n++);
                        return n;
                    }, 1);
                Check("練習5-2 CombineActions(a, b) → a → b の順に呼ばれる",
                    () =>
                    {
                        List<string> log = new List<string>();
                        Action combined = Practice.CombineActions(() => log.Add("A"), () => log.Add("B"));
                        combined();
                        return Join(log);
                    }, "A → B");
                Check("練習5-2 CombineActions(null, b) → b だけ呼ばれる",
                    () =>
                    {
                        int n = 0;
                        Action combined = Practice.CombineActions(null, () => n += 5);
                        combined();
                        return n;
                    }, 5);
                Check("練習5-2 CombineActions(null, null) → null",
                    () => Practice.CombineActions(null, null) == null, true);
            }
            break;

        case "p6":
            {
                CoinPouch pouch = null;
                CoinDisplay display = null;
                Run(() =>
                {
                    pouch = new CoinPouch();
                    display = new CoinDisplay();
                });
                Check("練習6-1 購読者なしで Add(10) → Coins は 10（例外を出さない）",
                    () => { pouch.Add(10); return pouch.Coins; }, 10);
                Check("練習6-1 Add(0) と Add(-5) → Coins は変わらない",
                    () => { pouch.Add(0); pouch.Add(-5); return pouch.Coins; }, 10);
                Check("練習6-2 Attach して Add(5) → LastCoins は 15",
                    () =>
                    {
                        display.Attach(pouch);
                        pouch.Add(5);
                        return display.LastCoins;
                    }, 15);
                Check("練習6-2 → UpdateCount は 1", () => display.UpdateCount, 1);
                Check("練習6-2 Detach して Add(20) → LastCoins は 15 のまま（解除済み）",
                    () =>
                    {
                        display.Detach(pouch);
                        pouch.Add(20);
                        return display.LastCoins;
                    }, 15);
                Check("練習6-2 → UpdateCount は 1 のまま", () => display.UpdateCount, 1);
                Check("練習6-2 Attach(null) / Detach(null) → 例外を出さない",
                    () =>
                    {
                        display.Attach(null);
                        display.Detach(null);
                        return true;
                    }, true);
            }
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
    RunExercise("ex9");
}

void RunExercise(string target)
{
    switch (target)
    {
        case "ex1":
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
            break;

        case "ex2":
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
            break;

        case "ex3":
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
            break;

        case "ex4":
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
            break;

        case "ex5":
            {
                Health h = null;
                Run(() => { h = new Health(30); });
                Check("演習5 購読者がいないときに TakeDamage(10) → Hp（例外を出さない）",
                    () => { h.TakeDamage(10); return h.Hp; }, 20);

                List<string> log = new List<string>();
                Run(() =>
                {
                    h.Changed += (hp, max) => log.Add($"Changed {hp}/{max}");
                    h.Died += () => log.Add("Died");
                });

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
            break;

        case "ex6":
            {
                ScoreBoard board = null;
                Health e1 = null;
                Health e2 = null;
                Run(() =>
                {
                    board = new ScoreBoard();
                    e1 = new Health(10);
                    e2 = new Health(10);
                    board.Watch(e1, 100);
                    board.Watch(e2, 300);
                });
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
            break;

        case "ex7":
            {
                ScoreBoard board = null;
                Health e1 = null;
                Run(() =>
                {
                    board = new ScoreBoard();
                    e1 = new Health(10);
                });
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
            break;

        case "ex8":
            {
                Health a = new Health(10);
                Health b = new Health(10);
                Health dead = new Health(10);
                Run(() => { dead.TakeDamage(10); });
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
            break;

        case "ex9":
            {
                Health boss = new Health(100);
                BossPhaseWatcher w = null;
                List<string> log = new List<string>();
                Run(() =>
                {
                    w = new BossPhaseWatcher(boss);
                    w.PhaseChanged += (prev, next) => log.Add($"{prev}->{next}");
                });

                Check("演習9 作った直後 → Phase は Normal", () => w.Phase, BossPhase.Normal);
                Check("演習9 40 ダメージ（HP 60/100） → Phase は Normal のまま",
                    () => { boss.TakeDamage(40); return w.Phase; }, BossPhase.Normal);
                Check("演習9 → 発生したイベント（なし）", () => Join(log), "");
                Check("演習9 10 ダメージ（HP 50/100、ちょうど半分） → Phase は Enraged",
                    () => { boss.TakeDamage(10); return w.Phase; }, BossPhase.Enraged);
                Check("演習9 → 発生したイベント", () => Join(log), "Normal->Enraged");
                Check("演習9 30 回復（HP 80/100） → Enraged のまま（戻らない）",
                    () => { log.Clear(); boss.Heal(30); return $"{w.Phase}/{Join(log)}"; }, "Enraged/");
                Check("演習9 100 ダメージ（HP 0/100） → Phase は Defeated",
                    () => { log.Clear(); boss.TakeDamage(100); return w.Phase; }, BossPhase.Defeated);
                Check("演習9 → 発生したイベント", () => Join(log), "Enraged->Defeated");

                Check("演習9 Normal から一撃で倒す → Normal->Defeated",
                    () =>
                    {
                        Health b2 = new Health(100);
                        BossPhaseWatcher w2 = new BossPhaseWatcher(b2);
                        List<string> l2 = new List<string>();
                        w2.PhaseChanged += (p, n) => l2.Add($"{p}->{n}");
                        b2.TakeDamage(100);
                        return $"{w2.Phase}/{Join(l2)}";
                    }, "Defeated/Normal->Defeated");

                Check("演習9 Detach 後にダメージを与えても Phase が変わらず通知も来ない",
                    () =>
                    {
                        Health b3 = new Health(100);
                        BossPhaseWatcher w3 = new BossPhaseWatcher(b3);
                        int calls = 0;
                        w3.PhaseChanged += (p, n) => calls++;
                        w3.Detach();
                        w3.Detach();
                        b3.TakeDamage(60);
                        b3.TakeDamage(60);
                        return $"{w3.Phase}/{calls}";
                    }, "Normal/0");

                Check("演習9 boss が null → Phase は Defeated、Detach も例外を出さない",
                    () =>
                    {
                        BossPhaseWatcher wNull = new BossPhaseWatcher(null);
                        wNull.Detach();
                        return wNull.Phase;
                    }, BossPhase.Defeated);

                Check("演習9 すでに倒れている boss → Phase は Defeated",
                    () =>
                    {
                        Health deadBoss = new Health(50);
                        deadBoss.TakeDamage(50);
                        BossPhaseWatcher wDead = new BossPhaseWatcher(deadBoss);
                        return wDead.Phase;
                    }, BossPhase.Defeated);

                Check("演習9 PhaseChanged の購読者がいなくても例外を出さない",
                    () =>
                    {
                        Health b4 = new Health(100);
                        BossPhaseWatcher w4 = new BossPhaseWatcher(b4);
                        b4.TakeDamage(50);
                        b4.TakeDamage(50);
                        return w4.Phase;
                    }, BossPhase.Defeated);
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
    Console.WriteLine("  dotnet run -- p1       指定した節の練習問題のみ採点（p1〜p6）");
    Console.WriteLine("  dotnet run -- ex       総合演習すべてを採点（exercises でも可）");
    Console.WriteLine("  dotnet run -- ex1      指定した演習のみ採点（ex1〜ex9）");
}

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
