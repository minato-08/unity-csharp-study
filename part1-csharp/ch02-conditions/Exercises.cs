// 第2章 章末の総合演習
//
// README.md のすべての節と Practice.cs を終えたら、このファイルの「TODO」を書き換えてください。
// 書き終えたら、このフォルダで次のコマンドを実行すると採点できます。
//
//   dotnet run -- ex1   （演習1だけを採点。ex2〜ex9 も同様）
//   dotnet run -- ex    （総合演習をすべて採点）
//   dotnet run          （練習問題と総合演習をすべて採点）
//
// この章の総合演習では、条件分岐を自分で書けるようにするため Math.Max / Math.Min は使わず、
// if・else if・else・論理演算子・条件演算子・switch で記述してください。

public static class Exercises
{
    // =========================================================================
    // 基礎（★☆☆）
    // =========================================================================

    // ===== 演習1 [★☆☆]: クリティカルダメージ =====
    // isCritical が true なら baseDamage を 2 倍にして返し、false なら baseDamage をそのまま返します。
    // 例: FinalDamage(15, true)  → 30
    //     FinalDamage(15, false) → 15
    public static int FinalDamage(int baseDamage, bool isCritical)
    {
        int damage = (attack - defense) switch
        {
            < 1 => 1,
            _   => attack - defense,
        };
        return damage;
    }

    // ===== 演習2 [★☆☆]: スコアからランクを決める =====
    // score に応じて次のランク文字列を返します。
    //   1000 以上 → "S"
    //   500 以上  → "A"
    //   100 以上  → "B"
    //   100 未満  → "C"
    // 例: Rank(1200) → "S"
    //     Rank(500)  → "A"
    //     Rank(99)   → "C"
    public static string Rank(int score)
    {
        if (score >= 1000)
        {
            return "S";
        }
        else if (score >= 500)
        {
            return "A";
        }
        else if (score >= 100)
        {
            return "B";
        }
        else
        {
            return "C";
        }
    }

    // ===== 演習3 [★☆☆]: 攻撃できるかどうか =====
    // 次の3つの条件をすべて満たすときだけ true、それ以外は false を返します。
    //   - 生きている（hp が 0 より大きい）
    //   - 気絶していない（isStunned が false）
    //   - スタミナ stamina が 10 以上
    // 例: CanAttack(50, false, 10) → true
    //     CanAttack(0, false, 10)  → false
    //     CanAttack(50, true, 10)  → false
    //     CanAttack(50, false, 9)  → false
    public static bool CanAttack(int hp, bool isStunned, int stamina)
    {
        return false; // TODO
    }

    // =========================================================================
    // 標準（★★☆）
    // =========================================================================

    // ===== 演習4 [★★☆]: 移動モードごとの速度（第1章の float 復習） =====
    // プレイヤーの移動モード mode に応じて、移動速度（float）を返します。
    //   "dash"   → 8.5f
    //   "walk"   → 4.0f
    //   "crouch" → 1.5f
    //   それ以外 → 0.0f
    // switch 文または switch 式で書いてください。
    // 例: MoveSpeed("dash")    → 8.5f
    //     MoveSpeed("crouch")  → 1.5f
    //     MoveSpeed("unknown") → 0.0f
    public static float MoveSpeed(string mode)
    {
        return 0f; // TODO
    }

    // ===== 演習5 [★★☆]: HP バーの色（第1章の整数除算とキャストの復習） =====
    // 残り HP の割合（currentHp ÷ maxHp）に応じて、HP バーの色の名前を返します。
    //   maxHp が 0 以下、または currentHp が 0 以下のとき → "red"（0 除算を防ぐため最初に判定します）
    //   割合が 0.5f より大きい → "green"
    //   割合が 0.2f より大きい → "yellow"
    //   それ以外               → "red"
    // 注意: int どうしの割り算では小数部分が切り捨てられます。割り算の前に (float) でキャストしてください。
    // 例: HpBarColor(80, 100) → "green"
    //     HpBarColor(50, 100) → "yellow"
    //     HpBarColor(1, 3)    → "yellow"
    //     HpBarColor(20, 100) → "red"
    //     HpBarColor(0, 0)    → "red"
    public static string HpBarColor(int currentHp, int maxHp)
    {
        float ratio = (float)currentHp / maxHp;
        string color = ratio switch
        {
            > 0.5f => "green",
            > 0.2f => "yellow",
            _      => "red",
        };

        return color;
    }

    // ===== 演習6 [★★☆]: ポーズ対応つきの二段ジャンプ判定 =====
    // ゲームの仕様は次のとおりです。
    //   - ポーズ中（isPaused が true）のときはジャンプできません（false）
    //   - ポーズ中でないとき:
    //       - 地面にいる（isGrounded が true）なら、いつでもジャンプできます
    //       - 空中にいるなら、使用済み回数 airJumpsUsed が上限 maxAirJumps より少ないときだけジャンプできます
    // ヒント: && と || を組み合わせるときは、( ) でグループを明示すると読みやすくなります。
    // 例: CanJump(true, true, 0, 1)   → false  （ポーズ中）
    //     CanJump(false, true, 1, 1)  → true   （地面にいる）
    //     CanJump(false, false, 0, 1) → true   （空中で残り回数あり）
    //     CanJump(false, false, 1, 1) → false  （空中で使い切った）
    public static bool CanJump(bool isPaused, bool isGrounded, int airJumpsUsed, int maxAirJumps)
    {
        if (isGrounded)
        {
            return true;
        }
        if (airJumpsUsed < maxAirJumps)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // =========================================================================
    // 応用・設計（★★★）
    // =========================================================================

    // ===== 演習7 [★★★]: カウントダウンタイマー表示（第1章の /・%・書式指定の復習） =====
    // 残り秒数 remainingSeconds に応じて、タイマー UI の表示文字列を返します。
    //   - remainingSeconds が 0 以下 → "TIME UP"
    //   - remainingSeconds が 10 以下（1〜10秒）→ "00:05!" のように MM:SS の末尾に "!" を付ける
    //   - それ以外（11秒以上）→ "02:05" のように MM:SS 形式で返す
    // 整理のヒント:
    //   1) まず remainingSeconds <= 0 なら "TIME UP" を return する
    //   2) 次に remainingSeconds / 60 と remainingSeconds % 60 で分と秒を求める
    //   3) 10 秒以下なら末尾に "!" を付けて返す
    // 例: CountdownText(0)   → "TIME UP"
    //     CountdownText(-3)  → "TIME UP"
    //     CountdownText(5)   → "00:05!"
    //     CountdownText(10)  → "00:10!"
    //     CountdownText(125) → "02:05"
    public static string CountdownText(int remainingSeconds)
    {
        return ""; // TODO
    }

    // ===== 演習8 [★★★]: 無敵時間と防御つきのダメージ処理 =====
    // 攻撃を受けたあとの新しい HP を返します。仕様は次のとおりです。
    //   1) 無敵中（isInvincible が true）ならダメージを受けず、hp をそのまま返します
    //   2) まず基本ダメージを attack - defense とします（1 未満なら最低ダメージ 1 にします）
    //   3) 防御中（isGuarding が true）ならダメージを半分（整数除算 damage / 2）にします
    //      ただし、防御後もダメージが 1 未満にはなりません（最低 1 ダメージ）
    //   4) hp から最終ダメージを引いた値を返します。ただし HP は 0 より下にはなりません
    // 整理のヒント:
    //   仕様の 1)〜4) をそのまま上から順に書いていくと、条件が絡み合わずに整理できます。
    // 例: ReceiveDamage(100, 30, 10, false, true)  → 100  （無敵）
    //     ReceiveDamage(100, 30, 10, false, false) → 80   （20ダメージ）
    //     ReceiveDamage(100, 30, 10, true, false)  → 90   （防御で半減10ダメージ）
    //     ReceiveDamage(100, 10, 50, true, false)  → 99   （最低1→防御後も最低1）
    //     ReceiveDamage(15, 30, 10, false, false)  → 0    （HP 下限 0）
    public static int ReceiveDamage(int hp, int attack, int defense, bool isGuarding, bool isInvincible)
    {
        if (isInvincible)
        {
            return hp;
        }
        if ((hp - damage) > 0)
        {
            return hp - damage;
        }
        else
        {
            return 0;
        }
    }

    // ===== 演習9 [★★★]: ボス敵の行動決定 =====
    // Unity の敵 AI のように、現在の状態からボスの次の行動名を返します。
    // 優先度が高い順（上から順）に判定してください。
    //   1) hp <= 0 または maxHp <= 0 のとき → "ダウン"
    //   2) 残り HP の割合（(float)hp / maxHp）が 0.3f 以下で、まだ怒り状態ではない（!isEnraged）とき
    //      → "怒り状態へ移行"
    //   3) ターン数 turn が 0 より大きく、かつ 3 の倍数（turn % 3 == 0）のとき:
    //      - 怒り状態（isEnraged）なら → "超必殺技"
    //      - そうでなければ            → "必殺技"
    //   4) プレイヤーとの距離 distance が 2 以下 → "近接攻撃"
    //   5) プレイヤーとの距離 distance が 6 以下 → "遠距離攻撃"
    //   6) それ以外 → "接近"
    // 整理のヒント:
    //   1)〜6) をそのまま上から if で判定して return していくと、優先順位がコードの見た目と一致します。
    //   1) で maxHp <= 0 を先に return するため、2) の割り算で 0 除算は起きません。
    // 例: BossAction(0, 100, 3, 1, false)   → "ダウン"
    //     BossAction(30, 100, 3, 1, false)  → "怒り状態へ移行"
    //     BossAction(30, 100, 3, 1, true)   → "超必殺技"
    //     BossAction(80, 100, 3, 10, false) → "必殺技"
    //     BossAction(80, 100, 2, 2, false)  → "近接攻撃"
    //     BossAction(80, 100, 2, 6, false)  → "遠距離攻撃"
    //     BossAction(80, 100, 2, 7, false)  → "接近"
    public static string BossAction(int hp, int maxHp, int turn, int distance, bool isEnraged)
    {
        return ""; // TODO
    }
}
