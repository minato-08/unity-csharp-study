// 第8章 練習問題（各解説節の直後に解く短い確認問題）
//
// README の各節を読み終えたら、対応する練習問題の TODO を書き換えてください。
// どれも 1〜2 分で取り組める短い確認問題です。
// 節ごとの採点コマンド:
//   dotnet run -- p1   （第1節）
//   dotnet run -- p2   （第2節）
//   dotnet run -- p3   （第3節）
//   dotnet run -- p4   （第4節）
//   dotnet run -- p5   （第5節）
//   dotnet run -- p6   （第6節）
//   dotnet run -- p    （練習問題すべて）
//
// デリゲート名・クラス名・メソッド名・プロパティ名・イベント名・引数・戻り値の型は変えないでください。
// 練習で使う Enemy は Types.cs に定義されています。

using System;
using System.Collections.Generic;

// ===== 練習1（第1節）で使うデリゲート型 =====
// Unity では普段 Action / Func を使いますが、第1節では delegate の基本を軽く確認します。
public delegate int DamageCalc(int damage);
public delegate void DamageAction(int damage);

public static class Practice
{
    // ===== 練習1（第1節: デリゲートの代入・呼び出し・インスタンスメソッドの保持） =====

    // 練習1-1: デリゲート calc に damage を渡して計算結果を返します。
    // - calc が null なら damage をそのまま返します
    // ヒント: if (calc == null) return damage; のあとに calc(damage) を返します。
    // 例: RunCalc(10, d => d * 2) → 20    RunCalc(10, null) → 10
    public static int RunCalc(int damage, DamageCalc calc)
    {
        return 0; // TODO
    }

    // 練習1-2: 指定した敵 target の TakeDamage メソッドを DamageAction デリゲートとして返します。
    // - target が null なら null を返します
    // ヒント: メソッド名の後ろに () を付けず return target.TakeDamage; と書きます。
    //         このデリゲートには「TakeDamage メソッド」と「target 自身への参照」の両方が保持されます。
    public static DamageAction BindTakeDamage(Enemy target)
    {
        return null; // TODO
    }

    // ===== 練習2（第2節: Action と Func） =====

    // 練習2-1: スコア score に計算処理 calc を適用した結果を返します。
    // - calc が null なら score をそのまま返します
    // 例: ApplyBonus(100, s => s + 50) → 150    ApplyBonus(100, null) → 100
    public static int ApplyBonus(int score, Func<int, int> calc)
    {
        return 0; // TODO
    }

    // 練習2-2: 処理 action を times 回くり返し呼び出します。
    // - action が null または times が 0 以下なら何もしません
    // ヒント: for 文で times 回ループし、毎回 action(); を呼びます。
    // 例: times = 3 → action を 3 回呼び出す
    public static void Repeat(int times, Action action)
    {
        // TODO
    }

    // ===== 練習3（第3節: ラムダ式・変数キャプチャ・for 文のローカルコピー） =====

    // 練習3-1: 受け取ったダメージを rate 倍にして返す Func<int, int>（式形式のラムダ）を作って返します。
    // ヒント: return x => x * rate; の 1 行で書けます。
    // 例: CreateDamageMultiplier(3)(10) → 30
    public static Func<int, int> CreateDamageMultiplier(int rate)
    {
        return x => 0; // TODO
    }

    // 練習3-2: 受け取った値に add を足し、max を超えていたら max にそろえて返す Func<int, int>（ステートメント形式のラムダ）を返します。
    // ヒント: return x => { ... return ...; }; の形で複数行の処理を書けます。
    // 例: CreateClampedAdder(5, 10)(7) → 10    CreateClampedAdder(5, 10)(3) → 8
    public static Func<int, int> CreateClampedAdder(int add, int max)
    {
        return x => 0; // TODO
    }

    // 練習3-3: Unity のステージ選択ボタン登録と同じ仕組みを練習します。
    // 0 から stageCount - 1 までの各ボタンについて、呼ばれたら log.Add(ボタン番号) を実行する Action を
    // for 文で作成し、List<Action> に入れて返します。
    // - stageCount が 0 以下か、log が null なら、空の List<Action> を返します
    // ヒント: for (int i = 0; i < stageCount; i++) の中で、いったん int stageIndex = i; とローカル変数へコピーしてから
    //         () => log.Add(stageIndex) を追加してください（i を直接使うと全ボタンが最後の値になってしまいます）。
    // 例: stageCount = 3 で返った buttons の buttons[0]() と buttons[2]() を呼ぶ → log は [0, 2]
    public static List<Action> CreateStageButtons(int stageCount, List<int> log)
    {
        return new List<Action>(); // TODO
    }

    // ===== 練習4（第4節: メソッドに処理を渡す） =====

    // 練習4-1: enemies の中から、condition が true を返す最初の敵を返します。
    // - enemies または condition が null なら null を返します
    // - enemies の中の null 要素は condition に渡さず飛ばします
    // - 見つからなければ null を返します
    // 例: [スライム(Hp 30), オーク(Hp 50)] と e => e.Hp >= 40 → オーク
    public static Enemy FindFirst(List<Enemy> enemies, Func<Enemy, bool> condition)
    {
        return null; // TODO
    }

    // 練習4-2: enemies に含まれるすべての敵（null 要素は除く）に対して action を実行します。
    // - enemies または action が null なら何もしません
    // 例: 範囲攻撃で全敵に e => e.TakeDamage(5) を実行する場面と同じ構造です。
    public static void ApplyToAll(List<Enemy> enemies, Action<Enemy> action)
    {
        // TODO
    }

    // ===== 練習5（第5節: マルチキャストデリゲートと ?.Invoke()） =====

    // 練習5-1: action が登録されていれば呼び出し、null なら例外を出さずに何もしません。
    // ヒント: ?.Invoke() を使うと 1 行で安全に書けます。
    public static void SafeCall(Action action)
    {
        // TODO
    }

    // 練習5-2: first と second を順に呼び出すマルチキャストデリゲートを作って返します。
    // - first や second が null の場合でも例外を出さず、null でない側だけを登録します（両方 null なら null を返します）
    // ヒント: Action result = null; に対して += で first と second を順に追加します。
    public static Action CombineActions(Action first, Action second)
    {
        return null; // TODO
    }
}

// ===== 練習6（第6節: event の定義・発火・購読・解除） =====

// 練習6-1: コインの枚数を管理し、増えたときにイベントで知らせるクラスです（README 第6節の Wallet と同じ構造です）。
// - Add(amount): amount が 0 以下なら何もしません。
//   それ以外は先に Coins を amount だけ増やし、続けて CoinsChanged を新しい Coins の値で発生させます。
// - 購読者が1人もいないときも例外を出さないでください（?.Invoke を使います）。
public class CoinPouch
{
    public int Coins { get; private set; }
    public event Action<int> CoinsChanged;

    public void Add(int amount)
    {
        // TODO
    }
}

// 練習6-2: CoinPouch の CoinsChanged イベントを購読して最新の枚数を記録するクラスです。
// - Attach(pouch): pouch が null でなければ、pouch.CoinsChanged を購読します（+=）
// - Detach(pouch): pouch が null でなければ、pouch.CoinsChanged の購読を解除します（-=）
// - 通知を受け取ったら、LastCoins を受け取った枚数に更新し、UpdateCount を 1 増やします
// ヒント: 後から -= で確実に解除できるよう、private void OnCoinsChanged(int coins) のような名前付きメソッドを作り、
//         pouch.CoinsChanged += OnCoinsChanged; と pouch.CoinsChanged -= OnCoinsChanged; を対にして書きます。
public class CoinDisplay
{
    public int LastCoins { get; private set; }
    public int UpdateCount { get; private set; }

    public void Attach(CoinPouch pouch)
    {
        // TODO
    }

    public void Detach(CoinPouch pouch)
    {
        // TODO
    }
}
