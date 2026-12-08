// 第1章 節ごとの練習問題
//
// README.md の各節を読み終えたら、その節に対応するメソッドの「TODO」を書き換えてください。
// 書き終えたら、このフォルダで次のコマンドを実行すると節単位で採点できます。
//
//   dotnet run -- p1    （第1節の練習問題だけを採点。p2〜p6 も同様）
//   dotnet run -- p     （第1章の練習問題をすべて採点）
//
// この章ではまだ if 文を学んでいません。すべての問題は if を使わずに解けます。
// 「public static」の意味は第4章で扱います。今はメソッドの定型的な書き出しとしてそのまま残してください。

public static class Practice
{
    // =========================================================================
    // 第1節: 文の実行順序と代入（dotnet run -- p1）
    // =========================================================================

    // ===== 練習1-1: スコアを更新する =====
    // 現在のスコア score に獲得ポイント points を足して score に代入し直し、その値を返します。
    // 手順: score = score + points; と書いてから、return score; で返します。
    // 例: UpdateScore(100, 50) → 150
    //     UpdateScore(0, 25)   → 25
    public static int UpdateScore(int score, int points)
    {
        // TODO: score に points を足して代入してください
        return score;
    }

    // ===== 練習1-2: 回復してからダメージを受ける =====
    // 現在の hp に回復量 heal を足して代入し、次の文でそこから damage を引いて代入した値を返します。
    // 手順: 1) hp = hp + heal; で回復し、2) hp = hp - damage; でダメージを引いてから返します。
    // 例: UpdateHp(100, 20, 35) → 85
    //     UpdateHp(50, 0, 10)   → 40
    public static int UpdateHp(int hp, int heal, int damage)
    {
        // TODO: 回復してからダメージを引いてください
        return hp;
    }

    // =========================================================================
    // 第2節: 変数と型（dotnet run -- p2）
    // =========================================================================

    // ===== 練習2-1: キャラクターの初期移動速度 =====
    // float 型のローカル変数 speed を宣言して 4.5f を代入し、その値を返します。
    // 手順: float 型の小数リテラルには末尾に f を付けます（4.5f）。
    // 例: DefaultMoveSpeed() → 4.5f
    public static float DefaultMoveSpeed()
    {
        return 0f; // TODO
    }

    // ===== 練習2-2: ダッシュ時の移動速度 =====
    // 歩行速度 walkSpeed を 1.5f 倍したダッシュ速度（float 型）を返します。
    // 手順: walkSpeed に 1.5f を掛けた結果を return で返します。
    // 例: DashSpeed(4.0f) → 6.0f
    //     DashSpeed(3.0f) → 4.5f
    public static float DashSpeed(float walkSpeed)
    {
        return 0f; // TODO
    }

    // =========================================================================
    // 第3節: 計算と演算子（dotnet run -- p3）
    // =========================================================================

    // ===== 練習3-1: 射撃の命中率（整数除算とキャスト） =====
    // 命中数 hits と発射数 shots（shots > 0 を前提）から、命中率（0.0〜1.0 の float）を返します。
    // 手順: int どうしの割り算では小数が切り捨てられるため、割り算の前に (float)hits とキャストしてから shots で割ります。
    // 例: HitRate(3, 4) → 0.75f
    //     HitRate(1, 2) → 0.5f
    public static float HitRate(int hits, int shots)
    {
        return 0f; // TODO
    }

    // ===== 練習3-2: アニメーションの次のコマ番号（インクリメントと %） =====
    // 現在のコマ番号 currentFrame（0 以上）を 1 進め、総コマ数 frameCount（正の整数）で循環させた番号を返します。
    // 手順: 1) currentFrame++; で 1 増やし、2) currentFrame % frameCount を返します。
    // 例: NextAnimFrame(0, 4) → 1
    //     NextAnimFrame(3, 4) → 0
    //     NextAnimFrame(1, 2) → 0
    public static int NextAnimFrame(int currentFrame, int frameCount)
    {
        return 0; // TODO
    }

    // =========================================================================
    // 第4節: 文字列（dotnet run -- p4）
    // =========================================================================

    // ===== 練習4-1: キャラ頭上の名前タグ（文字列補間） =====
    // 文字列補間（$"..."）を使い、"{playerName} Lv.{level}" の形の文字列を返します。
    // 手順: 先頭に $ を付けた文字列の中で、変数を { } で囲みます。
    // 例: FormatNameTag("Minato", 3) → "Minato Lv.3"
    //     FormatNameTag("Slime", 12) → "Slime Lv.12"
    public static string FormatNameTag(string playerName, int level)
    {
        return ""; // TODO
    }

    // ===== 練習4-2: 6桁0埋めのスコア表示（書式指定） =====
    // 文字列補間と書式指定を使い、スコアを最低6桁で0埋めした "SCORE: 000150" の形の文字列を返します。
    // 手順: 補間の { } 内で score の後ろに :000000 を書きます。
    // 例: FormatScore(150)     → "SCORE: 000150"
    //     FormatScore(0)       → "SCORE: 000000"
    //     FormatScore(1234567) → "SCORE: 1234567"
    public static string FormatScore(int score)
    {
        return ""; // TODO
    }

    // =========================================================================
    // 第5節: 比較演算子と bool（dotnet run -- p5）
    // =========================================================================

    // ===== 練習5-1: 生存判定 =====
    // hp が 0 より大きければ true、そうでなければ false を返します。
    // 手順: 比較式 hp > 0 の結果そのものが bool 値になるため、if を使わずそのまま return します。
    // 例: IsAlive(10) → true
    //     IsAlive(0)  → false
    //     IsAlive(-5) → false
    public static bool IsAlive(int hp)
    {
        return false; // TODO
    }

    // ===== 練習5-2: 所持金が足りるかどうか =====
    // 所持金 gold が値段 price 以上であれば true、そうでなければ false を返します。
    // 手順: 以上を表す比較演算子 >= を使って1行で返します。
    // 例: CanAfford(500, 300) → true
    //     CanAfford(300, 300) → true
    //     CanAfford(299, 300) → false
    public static bool CanAfford(int gold, int price)
    {
        return false; // TODO
    }

    // =========================================================================
    // 第6節: メソッドの基本（dotnet run -- p6）
    // =========================================================================

    // ===== 練習6-1: ダメージ適用（複合代入と値渡し） =====
    // 引数 hp から damage を引き（hp -= damage;）、新しい hp を return で返します。
    // 引数は値渡しであるため、計算後の値を return で返して呼び出し元へ渡します。
    // 例: TakeDamage(100, 30) → 70
    //     TakeDamage(5, 5)    → 0
    public static int TakeDamage(int hp, int damage)
    {
        // TODO: hp -= damage; で減らしてから return してください
        return hp;
    }

    // ===== 練習6-2: 2連撃のダメージ適用（メソッドの呼び出し） =====
    // 練習6-1 で実装した TakeDamage を2回呼び出し、
    // 1発目 firstDamage と2発目 secondDamage を順に受けたあとの HP を返します。
    // 手順: 1) hp = TakeDamage(hp, firstDamage); 2) hp = TakeDamage(hp, secondDamage); 3) return hp;
    // 例: TakeTwoHits(100, 20, 15) → 65
    //     TakeTwoHits(50, 10, 40)  → 0
    public static int TakeTwoHits(int hp, int firstDamage, int secondDamage)
    {
        return 0; // TODO
    }
}
