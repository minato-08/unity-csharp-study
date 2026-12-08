// 第1章 章末の総合演習
//
// README.md のすべての節と Practice.cs を終えたら、このファイルの「TODO」を書き換えてください。
// 書き終えたら、このフォルダで次のコマンドを実行すると採点できます。
//
//   dotnet run -- ex1   （演習1だけを採点。ex2〜ex9 も同様）
//   dotnet run -- ex    （総合演習をすべて採点）
//   dotnet run          （練習問題と総合演習をすべて採点）
//
// この章ではまだ if 文を学んでいません。すべての演習は if を使わずに解けます。

public static class Exercises
{
    // =========================================================================
    // 基礎（★☆☆）
    // =========================================================================

    // ===== 演習1 [★☆☆]: スコア加算 =====
    // 現在のスコア currentScore に、獲得ポイント points を足した値を返します。
    // 例: AddScore(100, 50) → 150
    //     AddScore(0, 0)    → 0
    public static int AddScore(int currentScore, int points)
    {
        return currentScore + points; // TODO
    }

    // ===== 演習2 [★☆☆]: 基本ダメージの計算 =====
    // 攻撃力 attack から防御力 defense を引いた値を返します。
    // （防御力が攻撃力より高いときの最低ダメージ保証は第2章で学びます。ここでは単純に引きます）
    // 例: CalcDamage(30, 12) → 18
    //     CalcDamage(10, 10) → 0
    public static int CalcDamage(int attack, int defense)
    {
        return attack - defense; // TODO
    }

    // ===== 演習3 [★☆☆]: 1フレーム分の移動 =====
    // Unity の Update() で毎フレーム行う位置更新の計算です。
    // 現在の X 座標 x に、速さ speed（1秒あたりの移動量）× 経過秒数 deltaTime を足した位置を返します。
    // 例: MoveX(0f, 5f, 0.5f)    → 2.5f
    //     MoveX(10f, -2f, 0.25f) → 9.5f
    public static float MoveX(float x, float speed, float deltaTime)
    {
        return 0f; // TODO
    }

    // =========================================================================
    // 標準（★★☆）
    // =========================================================================

    // ===== 演習4 [★★☆]: 撃破判定 =====
    // 敵の残り HP hp からダメージ damage を引いた値が 0 以下なら true、
    // そうでなければ false を返します（if を使わずに比較式で書いてください）。
    // 例: IsDefeated(30, 30) → true
    //     IsDefeated(30, 50) → true
    //     IsDefeated(30, 10) → false
    public static bool IsDefeated(int hp, int damage)
    {
        return false; // TODO
    }

    // ===== 演習5 [★★☆]: HP バーの割合 =====
    // Unity の HP バー（Slider や Image.fillAmount）に渡す残り HP の割合を 0.0〜1.0 の float で返します（maxHp > 0 を前提）。
    // 注意: int どうしの割り算では小数部分が切り捨てられるため、割り算の前に (float) でキャストします。
    // 例: HpRatio(50, 100)  → 0.5f
    //     HpRatio(1, 3)     → 0.33333334f
    //     HpRatio(100, 100) → 1.0f
    public static float HpRatio(int currentHp, int maxHp)
    {
        float ratio = (float)currentHp / maxHp;

        return ratio; // TODO
    }

    // ===== 演習6 [★★☆]: 秒を分と秒に分ける =====
    // 合計秒数 totalSeconds（0 以上）が何分にあたるかを返します。
    // 例: Minutes(125) → 2
    //     Minutes(59)  → 0
    public static int Minutes(int totalSeconds)
    {
        int minutes = totalSeconds / 60;
        return minutes; // TODO
    }

    // 合計秒数 totalSeconds（0 以上）から、分を除いた残りの秒数を返します。
    // ヒント: 60 で割った余りを求める演算子を使います。
    // 例: Seconds(125) → 5
    //     Seconds(60)  → 0
    public static int Seconds(int totalSeconds)
    {
        int seconds = totalSeconds % 60;
        return seconds; // TODO
    }

    // =========================================================================
    // 応用・設計（★★★）
    // =========================================================================

    // ===== 演習7 [★★★]: タイマーの表示文字列 =====
    // 演習6 で実装した Minutes と Seconds を呼び出し、合計秒数を "02:05" のような MM:SS 形式で返します。
    // 整理のヒント:
    //   1) int min = Minutes(totalSeconds); と int sec = Seconds(totalSeconds); で分と秒を取得する
    //   2) 文字列補間と書式指定 00 で 2 桁の 0 埋めにする
    // 例: TimerText(125) → "02:05"
    //     TimerText(5)   → "00:05"
    //     TimerText(600) → "10:00"
    public static string TimerText(int totalSeconds)
    {
        int minutes = Minutes(totalSeconds);
        int seconds = Seconds(totalSeconds);

        return $"{minutes:00}:{seconds:00}"; // TODO
    }

    // ===== 演習8 [★★★]: ショップのまとめ買い判定と残金計算 =====
    // 単価 unitPrice のアイテムを count 個まとめて買うときの判定です。
    // 整理のヒント: まず合計金額（int totalPrice = unitPrice * count;）を求めると式が見やすくなります。
    //
    // 所持金 gold が合計金額以上なら true、足りなければ false を返します。
    // 例: CanBuyBulk(1000, 150, 6) → true   （合計 900 <= 1000）
    //     CanBuyBulk(800, 150, 6)  → false  （合計 900 > 800）
    public static bool CanBuyBulk(int gold, int unitPrice, int count)
    {
        return hp > 0; // TODO
    }

    // 単価 unitPrice のアイテムを count 個買ったあとの残金を返します（買える前提で計算します）。
    // 例: GoldAfterBulkBuy(1000, 150, 6) → 100
    //     GoldAfterBulkBuy(900, 150, 6)  → 0
    public static int GoldAfterBulkBuy(int gold, int unitPrice, int count)
    {
        return 0; // TODO
    }

    // ===== 演習9 [★★★]: ゲーム画面の HUD ステータス表示 =====
    // 演習5 の HpRatio と演習7 の TimerText を組み合わせて、次の形式の UI テキストを返します。
    //   "{name} HP:{currentHp}/{maxHp} ({HP割合のパーセント小数第1位}%) [{MM:SS}]"
    // 整理のヒント:
    //   1) float percent = HpRatio(currentHp, maxHp) * 100f; でパーセント値を求める
    //   2) string timer = TimerText(totalSeconds); でタイマー文字列を作る
    //   3) 文字列補間で1つにまとめる（percent は {percent:0.0} で小数第1位までに整える）
    // 例: HudStatus("Minato", 50, 100, 125) → "Minato HP:50/100 (50.0%) [02:05]"
    //     HudStatus("Hero", 1, 3, 5)        → "Hero HP:1/3 (33.3%) [00:05]"
    //     HudStatus("Boss", 100, 100, 600)  → "Boss HP:100/100 (100.0%) [10:00]"
    public static string HudStatus(string name, int currentHp, int maxHp, int totalSeconds)
    {
        return ""; // TODO
    }
}
