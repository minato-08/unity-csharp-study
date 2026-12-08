// 第3章 節ごとの練習問題
//
// README の各節を読み終えたら、その節に対応する練習問題を解いてください。
// 各メソッドの「TODO」と書かれた行を消して、正しい処理を書きます。
// 書き終えたら、このフォルダで次のように実行すると採点されます。
//
//   dotnet run -- p1   （第1節の練習だけ採点）
//   dotnet run -- p    （練習問題をすべて採点）
//
// 「return 0; // TODO」のような行は、ビルドを通すために置いてある仮の答えです。
// この章では Math.Max / Math.Min や LINQ（Sum / Max など）は使わず、ループで書いてください。

using System;
using System.Collections.Generic;

public static class Practice
{
    // ===== 練習1（第1節: 配列の宣言・読み書き・Length） =====

    // (1a) 先頭と末尾のスコアの合計
    // 配列 scores の先頭要素と末尾要素を足した値を返します。
    // scores には必ず1つ以上の要素が入っているものとします（長さ1なら同じ要素を2回足します）。
    // 例: FirstAndLastSum(new int[] { 10, 50, 30 }) → 40
    //     FirstAndLastSum(new int[] { 7 })          → 14
    // ヒント: 先頭は scores[0]、末尾は scores[scores.Length - 1] で読めます。
    public static int FirstAndLastSum(int[] scores)
    {
        return 0; // TODO
    }

    // (1b) 3体の敵の初期 HP 配列を作る
    // firstHp、secondHp、thirdHp をこの順で格納した長さ 3 の配列を作って返します。
    // 例: MakeInitialHps(30, 50, 20) → { 30, 50, 20 }
    public static int[] MakeInitialHps(int firstHp, int secondHp, int thirdHp)
    {
        return new int[0]; // TODO
    }

    // ===== 練習2（第2節: for 文 — 順方向・逆順） =====

    // (2a) 同じ HP で敵の配列を埋める（順方向の for）
    // 長さ count の新しい配列を作り、すべての要素に initialHp を入れて返します。
    // count が 0 のときは長さ 0 の空配列を返します。
    // 例: FillHp(3, 50) → { 50, 50, 50 }
    //     FillHp(0, 50) → { }
    // ヒント: for (int i = 0; i < count; i++) で先頭から順に代入します。
    public static int[] FillHp(int count, int initialHp)
    {
        return new int[0]; // TODO
    }

    // (2b) 配列を逆順に並べる（逆順の for）
    // 元の配列 values は書き換えず、要素を末尾から先頭へ逆順に並べた新しい配列を作って返します。
    // 例: ReverseOrder(new int[] { 10, 20, 30 }) → { 30, 20, 10 }
    //     ReverseOrder(new int[] { })            → { }
    // ヒント: 後ろから回すループは for (int i = values.Length - 1; i >= 0; i--) です。
    //         新しい配列の書き込み先インデックスを別の変数で 0 から増やすと分かりやすく書けます。
    public static int[] ReverseOrder(int[] values)
    {
        return new int[0]; // TODO
    }

    // ===== 練習3（第3節: foreach 文） =====

    // (3a) 受けたダメージの合計
    // 配列 damages のすべての要素を foreach で足し合わせた合計を返します。
    // 空配列のときは 0 を返します。
    // 例: TotalDamage(new int[] { 12, 8, 25 }) → 45
    //     TotalDamage(new int[] { })           → 0
    // ヒント: 合計を入れる変数はループの前で 0 に初期化します。
    public static int TotalDamage(int[] damages)
    {
        return 0; // TODO
    }

    // (3b) 倒れている敵がいるかどうか
    // 配列 hps に、HP が 0 以下の敵が1体でも含まれていれば true、全員が 1 以上なら false を返します。
    // 空配列のときは false を返します。
    // 例: HasDefeated(new int[] { 30, 0, 15 }) → true
    //     HasDefeated(new int[] { 30, 10 })    → false
    public static bool HasDefeated(int[] hps)
    {
        return false; // TODO
    }

    // ===== 練習4（第4節: while / break / continue） =====

    // (4a) 倒すまでに必要な攻撃回数（while）
    // 体力 hp の敵に対し、1回あたり attack（1以上）のダメージを与え続けます。
    // hp が 0 以下になるまでに必要な攻撃回数を返します。最初から hp <= 0 なら 0 を返します。
    // 例: TurnsToDefeat(100, 30) → 4（100 → 70 → 40 → 10 → -20）
    //     TurnsToDefeat(60, 30)  → 2（60 → 30 → 0）
    //     TurnsToDefeat(0, 30)   → 0
    // ヒント: while (hp > 0) の中で hp -= attack; と回数カウントを行います。
    public static int TurnsToDefeat(int hp, int attack)
    {
        return 0; // TODO
    }

    // (4b) 0 が出るまでの正の値の合計（continue と break）
    // 配列 values を先頭から順に見て、正の値を足し合わせます。
    // ただし、負の値は無効データとして continue で飛ばし、0 が現れたら集計終了として break でループを抜けます。
    // 例: SumUntilZero(new int[] { 10, -5, 20, 0, 100 }) → 30
    //     SumUntilZero(new int[] { -3, 5, 8 })           → 13
    public static int SumUntilZero(int[] values)
    {
        return 0; // TODO
    }

    // ===== 練習5（第5節: ループの基本パターン） =====

    // (5a) 最高スコアを探す（最大値パターン）
    // 配列 scores の中で一番大きい値を返します。scores には必ず1つ以上の要素が入っています。
    // 例: MaxScore(new int[] { 120, 450, 300 }) → 450
    //     MaxScore(new int[] { -10, -3, -20 })  → -3
    // ヒント: すべて負の数の配列でも正しく動くよう、初期値は 0 ではなく scores[0] にします。
    public static int MaxScore(int[] scores)
    {
        return 0; // TODO
    }

    // (5b) 装備スロットからアイテムの位置を探す（位置探索パターン）
    // 配列 slots から target と一致する要素を先頭から探し、最初に見つかったインデックスを返します。
    // 見つからなければ -1 を返します。
    // 例: FindSlotIndex(new string[] { "剣", "盾", "薬" }, "薬") → 2
    //     FindSlotIndex(new string[] { "剣", "盾", "薬" }, "弓") → -1
    // ヒント: return -1; はループの中ではなく、ループが終わった後に書きます。
    public static int FindSlotIndex(string[] slots, string target)
    {
        return -1; // TODO
    }

    // ===== 練習6（第6節: 配列を作って返す） =====

    // (6a) 全員の HP を回復した新しい配列を作る
    // 元の配列 hps は書き換えず、各要素に amount を足した新しい配列を作って返します。
    // 例: HealAll(new int[] { 10, 25, 40 }, 15) → { 25, 40, 55 }
    //     HealAll(new int[] { }, 15)            → { }
    // ヒント: int[] result = new int[hps.Length]; で新しい配列を用意してから代入します。
    public static int[] HealAll(int[] hps, int amount)
    {
        return new int[0]; // TODO
    }

    // ===== 練習7（第7節: List<T> の基本操作） =====

    // (7a) ドロップアイテムの List を作る
    // 空の List<string> を作り、firstItem、secondItem の順に Add して返します。
    // 例: CreateLootList("薬草", "銅貨") → ["薬草", "銅貨"]
    public static List<string> CreateLootList(string firstItem, string secondItem)
    {
        return new List<string>(); // TODO
    }

    // (7b) 基準以上のスコアだけを集める
    // 配列 scores の中から border 以上の要素だけを取り出し、元の順番のまま新しい List<int> にして返します。
    // 例: CollectHighScores(new int[] { 40, 80, 65, 90 }, 70) → [80, 90]
    //     CollectHighScores(new int[] { 10, 20 }, 50)         → []
    public static List<int> CollectHighScores(int[] scores, int border)
    {
        return new List<int>(); // TODO
    }

    // ===== 練習8（第8節: Dictionary<TKey, TValue> と TryGetValue） =====

    // (8a) アイテムの値段を安全に調べる
    // prices から itemName に対応する値段を返します。
    // 登録されていないアイテム名が渡されたときは例外を出さず 0 を返します。
    // 例: prices = { "薬": 50, "剣": 300 }
    //     GetPriceOrZero(prices, "剣") → 300
    //     GetPriceOrZero(prices, "弓") → 0
    // ヒント: prices.TryGetValue(itemName, out int price) を使います。
    public static int GetPriceOrZero(Dictionary<string, int> prices, string itemName)
    {
        return 0; // TODO
    }

    // (8b) アイテムの在庫を増やす
    // stock の itemName の個数を amount だけ増やします。
    // まだ登録されていないキーなら新しく amount で登録し、登録済みなら現在の個数に amount を足します。
    // 例: stock = { "薬": 2 }
    //     AddStock(stock, "薬", 3) → stock["薬"] は 5 になる
    //     AddStock(stock, "盾", 1) → stock["盾"] は 1 になる
    // ヒント: TryGetValue で現在の個数を取り出し（未登録なら 0）、それに amount を足して代入すると簡潔に書けます。
    public static void AddStock(Dictionary<string, int> stock, string itemName, int amount)
    {
        // TODO
    }

    // ===== 練習9（第9節: ループ中の List からの安全な削除） =====

    // (9a) 倒れた敵を List から直接取り除く
    // 渡された List hps の中から、HP が 0 以下の要素をすべてその場で削除します。
    // 0 以下の要素が連続して並んでいても見落とさず削除してください。
    // 例: [0, 0, 50, -3, 20] → [50, 20]
    // ヒント: 末尾から先頭へ回す for (int i = hps.Count - 1; i >= 0; i--) と RemoveAt(i) を使います。
    public static void RemoveDefeated(List<int> hps)
    {
        // TODO
    }
}
