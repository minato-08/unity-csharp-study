// 第8章 総合演習
//
// この章の総合演習は、このファイルに実装します。
// Types.cs には、演習1〜3 で使う Enemy と、演習9 で使う BossPhase が書いてあります。
// Types.cs は書き換えずに中身を読んで使ってください。
// 各メソッドの「TODO」と書かれた部分を消して、正しい処理を書いてください。
// 採点コマンド:
//   dotnet run -- ex     （総合演習すべて）
//   dotnet run -- ex1    （指定した演習のみ: ex1〜ex9）
//   dotnet run           （練習問題と総合演習のすべて）
//
// 演習1〜4 は下の Exercises クラスの中にあり、演習5〜9 は Exercises クラスの下に演習ごとのクラスとして並んでいます。
// クラスの宣言行（「public class Health」など）と、メソッド・プロパティ・イベントの名前・引数・型は変えないでください。
// クラスにフィールドやメソッドを自分で足すのは構いません。
//
// 「return 0; // TODO」や「e => false; // TODO」のような部分は、ビルドを通すために置いてある仮の答えです。消して書き直して構いません。
// 演習では、README に出てこない便利なメソッドと、README で「読めれば十分」とした List の Find・RemoveAll や LINQ（Where、Count など）は使わず、
// if とループで書いてください。

using System;
using System.Collections.Generic;

public static class Exercises
{
    // ===== 演習1 [★☆☆ 基礎]: 実行結果を予想する =====
    // 次の (a)〜(h) のコードを実行したとき、最後に聞いている値を予想して、定数を書き換えてください。
    // コードを実際に実行せず、README の第1節・第2節・第3節・第5節を見ながら考えてください。

    // (a)
    //   Func<int, int> twice = x => x * 2;
    //   Func<int, int> plus3 = x => x + 3;
    //   int r = plus3(twice(4));
    //   → r はいくつですか
    public const int Ex1a = -1; // TODO

    // (b)
    //   int count = 0;
    //   Action a = () => count++;
    //   a += () => count += 10;
    //   a();
    //   a();
    //   → count はいくつですか
    public const int Ex1b = -1; // TODO

    // (c)
    //   int count = 0;
    //   Action a = () => count++;
    //   a -= () => count++;
    //   a();
    //   → count はいくつですか
    public const int Ex1c = -1; // TODO

    // (d)
    //   int n = 1;
    //   Func<int> get = () => n;
    //   n = 5;
    //   → get() はいくつを返しますか
    public const int Ex1d = -1; // TODO

    // (e)
    //   List<Func<int>> list = new List<Func<int>>();
    //   for (int i = 0; i < 3; i++)
    //   {
    //       list.Add(() => i);
    //   }
    //   → list[0]() はいくつを返しますか
    public const int Ex1e = -1; // TODO

    // (f)
    //   List<Func<int>> list = new List<Func<int>>();
    //   foreach (int v in new int[] { 0, 1, 2 })
    //   {
    //       list.Add(() => v);
    //   }
    //   → list[0]() はいくつを返しますか
    public const int Ex1f = -1; // TODO

    // (g)（第5章の復習）
    //   Enemy a = new Enemy("スライムA", 30, 5);
    //   Enemy b = new Enemy("スライムB", 30, 5);
    //   Enemy target = a;
    //   Action hit = () => target.TakeDamage(10);
    //   target = b;
    //   hit();
    //   → a.Hp はいくつですか
    public const int Ex1g = -1; // TODO

    // (h)（第5章の復習）
    //   Enemy a = new Enemy("スライムA", 30, 5);
    //   Enemy b = new Enemy("スライムB", 30, 5);
    //   Enemy target = a;
    //   Action<int> hit = target.TakeDamage;
    //   target = b;
    //   hit(10);
    //   → a.Hp はいくつですか
    public const int Ex1h = -1; // TODO

    // ===== 演習2 [★☆☆ 基礎]: 条件を引数で受け取って数える（Func を引数にする） =====
    // enemies の中で、condition が true を返す敵の数を返します。
    // - null の要素は、condition に渡さずに飛ばします
    // - enemies そのものか condition が null なら、0 を返します
    // 例: [スライム(Hp 30), 倒れたゴブリン(Hp 0), オーク(Hp 50)] と e => e.IsDead → 1
    //     同じ List と e => e.Hp >= 30 → 2（倒れたゴブリンは Hp 0 なので数えません）
    public static int CountIf(List<Enemy> enemies, Func<Enemy, bool> condition)
    {
        return 0; // TODO
    }

    // ===== 演習3 [★☆☆ 基礎]: 条件をラムダ式で書く =====
    // 下の IsAlive と IsStrong は、Func<Enemy, bool> 型の static フィールドです。= の右側に、条件を表すラムダ式を書いてください。
    // MakeHpAtMost は、条件を表すラムダ式を作って返すメソッドです。
    // どれも、enemy に null が渡されることはないものとします（null は演習2の CountIf が飛ばします）。

    // 倒れていない敵なら true を返します
    // 例: Hp 30 の敵 → true    Hp 0 の敵 → false
    public static Func<Enemy, bool> IsAlive = e => false; // TODO

    // 倒れていなくて、AttackPower が 10 以上の敵なら true を返します
    // 例: Hp 30・攻撃力 10 → true    Hp 30・攻撃力 9 → false    Hp 0・攻撃力 50 → false
    public static Func<Enemy, bool> IsStrong = e => false; // TODO

    // 「倒れていなくて、Hp が limit 以下」なら true を返すラムダ式を作って返します。
    // ゲームでは、「あと1撃で倒せる敵」を光らせるときに、MakeHpAtMost(プレイヤーの攻撃力) のように使います。
    // 例: MakeHpAtMost(10) が返したラムダ式に、Hp 10 の敵 → true    Hp 11 の敵 → false    Hp 0 の敵 → false
    public static Func<Enemy, bool> MakeHpAtMost(int limit)
    {
        return e => false; // TODO
    }

    // ===== 演習4 [★★☆ 標準]: ダメージに補正を順にかける（Func の List） =====
    // modifiers には、ダメージを補正する処理（「2 倍にする」「防御力の 3 を引く」など）が、かける順に入っています。
    // damage に、modifiers の補正を先頭から順にかけた結果を返します。前の補正の結果が、次の補正に渡されます。
    // - modifiers そのものが null なら、damage をそのまま返します
    // - null の要素は飛ばします
    // - 最後の結果が 0 より小さくなったら、0 を返します（ダメージで回復しないようにするためです）
    // ヒント: 途中の計算結果が負になってもその場では 0 にせず、ループが終わったあとで 0 未満なら 0 にそろえます。
    // 例: damage 10、[x => x * 2, x => x - 3] → 17    damage 10、[x => x - 3, x => x * 2] → 14
    //     damage 10、[x => x - 20] → 0    damage 10、null → 10    damage 10、[null, x => x + 1] → 11
    public static int ApplyModifiers(int damage, List<Func<int, int>> modifiers)
    {
        return 0; // TODO
    }
}

// ===== 演習5 [★★☆ 標準]: HP の変化をイベントで知らせる（イベントを発生させる） =====
// ゲームの中でどう動くべきかは、README の「演習5 で作るものが、ゲームの中でどう動くか」に表があります。先に読んでください。
// イベントの宣言（Changed と Died）は書いてあります。TakeDamage と Heal の中で、決まりに従ってイベントを発生させてください。
// - TakeDamage(damage): damage が 0 以下か、すでに倒れているなら、何もしません（イベントも発生させません）。
//   それ以外は Hp を damage だけ減らし（0 より下にはしません）、Changed を発生させます。
//   その結果 Hp が 0 になったら、続けて Died を発生させます
// - Heal(amount): amount が 0 以下か、すでに倒れているなら、何もしません（倒れた敵は回復で生き返りません）。
//   それ以外は Hp を amount だけ増やし（MaxHp より大きくはしません）、Hp が実際に変わったときだけ Changed を発生させます
// - Changed には、変わったあとの Hp と、MaxHp を渡します
// - どのイベントにも、購読者が1人もいないことがあります。そのときも例外を出さないでください（?.Invoke を使います）
// ヒント: Heal で「実際に変わったか」を判定するには、変更前の Hp を int oldHp = Hp; に覚えておいて比較します。
public class Health
{
    public int MaxHp { get; }
    public int Hp { get; private set; }

    // Hp が変わったときに発生します。1つ目の引数が変わったあとの Hp、2つ目が MaxHp です
    public event Action<int, int> Changed;

    // Hp が 0 になったときに、1回だけ発生します
    public event Action Died;

    public Health(int maxHp)
    {
        MaxHp = maxHp;
        Hp = maxHp;
    }

    public bool IsDead => Hp <= 0;

    public void TakeDamage(int damage)
    {
        // TODO
    }

    public void Heal(int amount)
    {
        // TODO
    }
}

// ===== 演習6 [★★☆ 標準]・演習7 [★★★ 応用・設計]: 敵を倒したらスコアを加算する・購読を解除する =====
// 演習5 の Health を使うので、演習5 を先に解いてください。
// ゲームの中でどう動くべきかは、README の「演習6・演習7 で作るものが、ゲームの中でどう動くか」に表があります。先に読んでください。
//
// 演習6 [★★☆ 標準]: Watch(enemy, points)
// - enemy の Died イベントを購読して、その敵が倒れたときに Score を points だけ増やします
// - enemy が null なら、何もしません
//
// 演習7 [★★★ 応用・設計]: Unwatch(enemy) と、同じ敵を2回 Watch したとき
// - Unwatch(enemy): Watch で購読していた enemy の Died の購読を解除します。解除したあとでその敵が倒れても、Score は増えません
//   Watch していない敵や null が渡されたときは、何もしません
// - すでに Watch している敵をもう一度 Watch したときは、何もしません（2回目の points は使いません）。
//   そうしないと、1体倒しただけでスコアが2回加算されてしまいます
// - Unwatch したあとで、同じ敵をもう一度 Watch することはできます。そのときは、新しく渡した points を使います
//
// 書き方のガイド:
//   - Dictionary<Health, Action> をフィールドに持ち、「どの敵にどのハンドラーを登録したか」を覚えておきます
//   - Watch では Action handler = () => Score += points; を変数に保存し、enemy.Died += handler; と辞書への登録をセットで行います
//   - Unwatch では ContainsKey で確認してから enemy.Died -= handlers[enemy]; と辞書からの削除を行います
public class ScoreBoard
{
    public int Score { get; private set; }

    public void Watch(Health enemy, int points)
    {
        // TODO
    }

    public void Unwatch(Health enemy)
    {
        // TODO
    }
}

// ===== 演習8 [★★★ 応用・設計]: 敵が全滅したらステージクリア（イベントを受けて、イベントを発生させる） =====
// 演習5 の Health を使うので、演習5 を先に解いてください。
// ゲームの中でどう動くべきかは、README の「演習8 で作るものが、ゲームの中でどう動くか」に表があります。先に読んでください。
// - コンストラクタで、enemies の中の「null ではなく、まだ倒れていない敵」の数を Remaining にし、その敵それぞれの Died を購読します
//   enemies そのものが null なら、Remaining は 0 です。同じ敵が2回入っていることはないものとします
// - 購読した敵が倒れるたびに Remaining を 1 減らし、0 になったら Cleared イベントを発生させます
// - IsCleared: Remaining が 0 なら true を返します
// - Cleared に購読者が1人もいないときも、例外を出さないでください
// - 最初から Remaining が 0 の場合（敵がいない、全員倒れている）は、Cleared は発生させません。IsCleared は true です
// 必要なフィールドやメソッドは、自分でこのクラスに足してください。
public class StageWatcher
{
    public event Action Cleared;

    public int Remaining { get; private set; }

    public StageWatcher(List<Health> enemies)
    {
        // TODO
    }

    public bool IsCleared => false; // TODO
}

// ===== 演習9 [★★★ 応用・設計]: ボスのフェーズ変化を監視する（enum × イベント連携・購読解除） =====
// 第7章の enum（Types.cs の BossPhase）と、第8章のイベント（演習5 の Health）を組み合わせた課題です。
// 演習5 の Health を使うので、演習5 を先に解いてください。
// ゲームの中でどう動くべきかは、README の「演習9 で作るものが、ゲームの中でどう動くか」に表があります。先に読んでください。
//
// - コンストラクタ BossPhaseWatcher(Health boss):
//   - boss が null またはすでに倒れている（boss.IsDead）なら、Phase を BossPhase.Defeated にし、イベントは購読しません
//     （コンストラクタ内では PhaseChanged を発生させません）
//   - それ以外は Phase を BossPhase.Normal にし、boss.Changed と boss.Died を購読します
// - boss.Changed(hp, maxHp) を受けたとき:
//   - Phase が Normal であり、hp > 0 かつ hp * 2 <= maxHp（HP が最大値の半分以下）になったなら、
//     Phase を BossPhase.Enraged に変え、PhaseChanged(BossPhase.Normal, BossPhase.Enraged) を発生させます
//   - 一度 Enraged になったら、回復して HP が半分を超えても Normal には戻りません
// - boss.Died() を受けたとき:
//   - Phase が Defeated でなければ、直前の Phase を prev として覚えてから Phase を BossPhase.Defeated に変え、
//     PhaseChanged(prev, BossPhase.Defeated) を発生させます
// - Detach():
//   - boss の Changed と Died の購読を解除します（Unity の OnDisable と同じ役割です）
//   - boss が null のときや、すでに Detach 済みのときに呼んでも例外を出さないでください
//   - 解除したあとにボスがダメージを受けても、Phase は変わらず PhaseChanged も発生しません
// - PhaseChanged の購読者が1人もいないときも例外を出さないでください
//
// 書き方のガイド:
//   - Detach() で購読解除できるように、private Health boss; に参照を保持しておきます
//   - 購読するハンドラーは名前付きメソッド（OnBossChanged と OnBossDied）にして、+= と -= で同じメソッドグループを使います
public class BossPhaseWatcher
{
    public BossPhase Phase { get; private set; }

    // フェーズが変わったときに発生します。1つ目の引数が変わる前のフェーズ、2つ目が新しいフェーズです
    public event Action<BossPhase, BossPhase> PhaseChanged;

    public BossPhaseWatcher(Health boss)
    {
        // TODO
    }

    public void Detach()
    {
        // TODO
    }
}
