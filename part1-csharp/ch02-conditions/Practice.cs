// 第2章 節ごとの練習問題
//
// README.md の各節を読み終えたら、その節に対応するメソッドの「TODO」を書き換えてください。
// 書き終えたら、このフォルダで次のコマンドを実行すると節単位で採点できます。
//
//   dotnet run -- p1    （第1節の練習問題だけを採点。p2〜p8 も同様）
//   dotnet run -- p     （第2章の練習問題をすべて採点）
//
// 「return 0; // TODO」のような行はビルドを通すための仮の戻り値です。消して書き直して構いません。

using System;

public static class Practice
{
    // =========================================================================
    // 第1節: if の基本（dotnet run -- p1）
    // =========================================================================

    // ===== 練習1-1: 最低1ダメージの保証 =====
    // attack - defense を計算し、結果が 1 より小さければ 1 に補正して返します。
    // 手順: 1) int damage = attack - defense; 2) if (damage < 1) { damage = 1; } 3) return damage;
    // 例: MinOneDamage(30, 12) → 18
    //     MinOneDamage(10, 50) → 1
    //     MinOneDamage(10, 10) → 1
    public static int MinOneDamage(int attack, int defense)
    {
        return 0; // TODO
    }

    // ===== 練習1-2: HP がマイナスにならないようにする =====
    // hp が 0 より小さければ 0 に補正し、そうでなければ hp をそのまま返します。
    // 手順: if (hp < 0) { hp = 0; } と書いてから return hp; で返します。
    // 例: FloorHpToZero(-15) → 0
    //     FloorHpToZero(0)   → 0
    //     FloorHpToZero(42)  → 42
    public static int FloorHpToZero(int hp)
    {
        return 0; // TODO
    }

    // =========================================================================
    // 第2節: else と else if（dotnet run -- p2）
    // =========================================================================

    // ===== 練習2-1: 距離に応じた敵の行動 =====
    // プレイヤーとの距離 distance に応じて、次の文字列を返します。
    //   1 以下 → "攻撃"
    //   5 以下 → "追いかける"
    //   それ以外 → "うろうろする"
    // 手順: 範囲が狭い条件（distance <= 1）を先に判定してください。
    // 例: EnemyReaction(1) → "攻撃"
    //     EnemyReaction(3) → "追いかける"
    //     EnemyReaction(6) → "うろうろする"
    public static string EnemyReaction(int distance)
    {
        return ""; // TODO
    }

    // ===== 練習2-2: HP を 0〜maxHp の範囲に収める =====
    // hp が 0 より小さければ 0、maxHp より大きければ maxHp、それ以外なら hp を返します。
    // 手順: if / else if / else（または条件ごとの return）で3つのケースに分けます。
    // 例: ClampHp(-20, 100) → 0
    //     ClampHp(130, 100) → 100
    //     ClampHp(70, 100)  → 70
    public static int ClampHp(int hp, int maxHp)
    {
        return 0; // TODO
    }

    // =========================================================================
    // 第3節: 条件を組み合わせる: && || !（dotnet run -- p3）
    // =========================================================================

    // ===== 練習3-1: ショップで買えるかどうか =====
    // 所持金 gold が値段 price 以上で、かつバッグがいっぱいでない（isBagFull が false）なら true を返します。
    // 手順: && と ! を使い、if を使わずに1行で return してください。
    // 例: CanBuy(500, 300, false) → true
    //     CanBuy(500, 300, true)  → false
    //     CanBuy(100, 300, false) → false
    public static bool CanBuy(int gold, int price, bool isBagFull)
    {
        return false; // TODO
    }

    // ===== 練習3-2: 敵の平均 HP が低いかどうか（短絡評価） =====
    // 敵の数 enemyCount が 0 より大きく、かつ敵1体あたりの平均 HP（整数除算 totalHp / enemyCount）が
    // 10 未満なら true、そうでなければ false を返します。
    // 手順: enemyCount > 0 を && の左側に書くと、enemyCount == 0 のときに右側の 0 除算が実行されません。
    // 例: IsLowAverageHp(25, 3) → true   （25 / 3 は 8 で 10 未満）
    //     IsLowAverageHp(30, 3) → false  （30 / 3 は 10）
    //     IsLowAverageHp(0, 0)  → false  （0 除算にならないこと）
    public static bool IsLowAverageHp(int totalHp, int enemyCount)
    {
        return false; // TODO
    }

    // =========================================================================
    // 第4節: 条件演算子 ? :（dotnet run -- p4）
    // =========================================================================

    // ===== 練習4-1: ダッシュ状態による速度切り替え =====
    // isDashing が true なら 10、false なら 5 を、条件演算子（条件 ? A : B）で返します。
    // 例: DashSpeed(true)  → 10
    //     DashSpeed(false) → 5
    public static int DashSpeed(bool isDashing)
    {
        return 0; // TODO
    }

    // ===== 練習4-2: ポーズ状態の UI ラベル =====
    // 文字列補間と条件演算子 ? : を使い、isPaused が true なら "状態: ポーズ中"、
    // false なら "状態: プレイ中" を返します。
    // 手順: 文字列補間の { } 内で ? : を使うときは、式全体を ( ) で囲みます。
    // 例: PauseLabel(true)  → "状態: ポーズ中"
    //     PauseLabel(false) → "状態: プレイ中"
    public static string PauseLabel(bool isPaused)
    {
        return ""; // TODO
    }

    // =========================================================================
    // 第5節: switch 文（dotnet run -- p5）
    // =========================================================================

    // ===== 練習5-1: アイテム ID から名前を求める =====
    // switch 文を使って、itemId に応じたアイテム名を返します。
    //   1 → "ポーション"
    //   2 → "エーテル"
    //   3 → "エリクサー"
    //   それ以外 → "？？？"
    // 例: ItemName(2) → "エーテル"
    //     ItemName(9) → "？？？"
    public static string ItemName(int itemId)
    {
        return ""; // TODO
    }

    // ===== 練習5-2: ステージ番号ごとのテーマ曲（空の case ラベル） =====
    // switch 文を使って、stageNumber に応じたテーマ曲名を返します。
    //   1 または 2 → "前半のテーマ"（空の case ラベルを並べて書きます）
    //   3          → "ボスのテーマ"
    //   それ以外   → "通常のテーマ"
    // 例: StageTheme(1) → "前半のテーマ"
    //     StageTheme(2) → "前半のテーマ"
    //     StageTheme(3) → "ボスのテーマ"
    //     StageTheme(9) → "通常のテーマ"
    public static string StageTheme(int stageNumber)
    {
        return ""; // TODO
    }

    // =========================================================================
    // 第6節: switch 式（dotnet run -- p6）
    // =========================================================================

    // ===== 練習6-1: ステージ BGM の選択（定数パターン） =====
    // switch 式（stageNumber switch { ... }）を使って、次の文字列を返します。
    //   1 → "草原のテーマ"
    //   2 → "洞窟のテーマ"
    //   それ以外（_）→ "通常のテーマ"
    // 例: StageBgm(1) → "草原のテーマ"
    //     StageBgm(2) → "洞窟のテーマ"
    //     StageBgm(5) → "通常のテーマ"
    public static string StageBgm(int stageNumber)
    {
        return ""; // TODO
    }

    // ===== 練習6-2: 敵レベルの危険度ラベル（関係パターン） =====
    // switch 式と関係パターン（>= 10 など）を使って、敵のレベル level に応じたラベルを返します。
    //   10 以上 → "強敵"
    //   5 以上  → "普通"
    //   それ以外（_）→ "弱敵"
    // 例: DifficultyLabel(12) → "強敵"
    //     DifficultyLabel(5)  → "普通"
    //     DifficultyLabel(4)  → "弱敵"
    public static string DifficultyLabel(int level)
    {
        return ""; // TODO
    }

    // =========================================================================
    // 第7節: 変数のスコープと確実な代入（dotnet run -- p7）
    // =========================================================================

    // ===== 練習7-1: ゲームオーバー表示の切り替え =====
    // if の外で string message; を宣言し、hp <= 0 なら "ゲームオーバー"、
    // そうでなければ "プレイ続行" を代入したあと、if / else の外で return message; として返します。
    // 手順: if と else の両方で message に代入すると、すべてのコードパスで確実な代入が成り立ちます。
    // 例: GameOverMessage(0)  → "ゲームオーバー"
    //     GameOverMessage(-5) → "ゲームオーバー"
    //     GameOverMessage(10) → "プレイ続行"
    public static string GameOverMessage(int hp)
    {
        return ""; // TODO
    }

    // =========================================================================
    // 第8節: Math.Max / Math.Min（dotnet run -- p8）
    // =========================================================================

    // ===== 練習8-1: Math.Max で最低1ダメージにする =====
    // Math.Max を使い、attack - defense と 1 のうち大きいほうを 1 行で返します。
    // Unity の Mathf.Max(1, attack - defense) と同じ書き方です。
    // 例: MinOneDamageWithMath(30, 12) → 18
    //     MinOneDamageWithMath(10, 50) → 1
    public static int MinOneDamageWithMath(int attack, int defense)
    {
        return 0; // TODO
    }

    // ===== 練習8-2: Math.Min で回復後の HP を最大値以下に抑える =====
    // Math.Min を使い、hp と maxHp のうち小さいほうを 1 行で返します。
    // Unity の Mathf.Min(hp, maxHp) と同じ書き方です。
    // 例: CapHpWithMath(130, 100) → 100
    //     CapHpWithMath(70, 100)  → 70
    public static int CapHpWithMath(int hp, int maxHp)
    {
        return 0; // TODO
    }
}
