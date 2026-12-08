// 第2章 演習
//
// この章で書き換えるのは、このファイルだけです。
// 各メソッドの「TODO」と書かれた行を消して、正しい処理を書いてください。
// 書き終えたら、このフォルダで `dotnet run` を実行すると採点されます。
//
// 「return 0; // TODO」のような行は、ビルドを通すために置いてある仮の答えです。消して書き直して構いません。
// if を使うと、1つのメソッドの中に return が複数できることがあります。それで問題ありません。

public static class Exercises
{
    // ===== 演習1: 最低ダメージの保証 =====
    // 第1章の CalcDamage の続きです。attack - defense を返します。
    // ただし、防御力が高くても最低1ダメージは与えられるように、結果が 1 より小さくなるときは 1 を返します。
    // 例: CalcDamage(30, 12) → 18
    //     CalcDamage(10, 50) → 1
    public static int CalcDamage(int attack, int defense)
    {
        int damage = (attack - defense) switch
        {
            < 1 => 1,
            _   => attack - defense,
        };
        return damage;
    }

    // ===== 演習2: HP を範囲内に収める =====
    // hp が 0 より小さければ 0 を、maxHp より大きければ maxHp を、それ以外なら hp をそのまま返します。
    // 回復しすぎて最大 HP を超えたり、ダメージを受けてマイナスになったりするのを防ぐための処理です。
    // 例: ClampHp(-20, 100) → 0
    //     ClampHp(130, 100) → 100
    //     ClampHp(70, 100)  → 70
    public static int ClampHp(int hp, int maxHp)
    {
        if (hp > maxHp)
        {
            return maxHp;
        }
        else if (hp < 0)
        {
            return 0;
        }
        else
        {
            return hp;
        }

    }

    // ===== 演習3: 買えるかどうか =====
    // 所持金 gold が値段 price 以上で、しかもバッグがいっぱいでない（isBagFull が false）なら true を返します。
    // それ以外の場合は false を返します。
    // if を使わずに1行で書けます（README の「条件を組み合わせる: && || !」を読んでください）。
    // 例: CanBuy(500, 300, false) → true
    //     CanBuy(500, 300, true)  → false
    //     CanBuy(100, 300, false) → false
    public static bool CanBuy(int gold, int price, bool isBagFull)
    {
        return (gold >= price) && !isBagFull;
    }

    // ===== 演習4: スコアからランクを決める =====
    // score が 1000 以上なら "S"、500 以上なら "A"、100 以上なら "B"、100 未満なら "C" を返します。
    // if / else if / else を使って書いてください。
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

    // ===== 演習5: クリティカル =====
    // isCritical が true ならダメージを 2 倍にして返し、false なら baseDamage をそのまま返します。
    // 条件演算子（条件 ? A : B。三項演算子とも呼びます）を使って1行で書いてください。
    // 例: FinalDamage(15, true)  → 30
    //     FinalDamage(15, false) → 15
    public static int FinalDamage(int baseDamage, bool isCritical)
    {
        return isCritical ? baseDamage * 2 : baseDamage; // TODO
    }

    // ===== 演習6: アイテムID から名前を求める =====
    // switch 文（case と break を使う形）を使って、次の対応どおりに名前を返してください。
    //   1 → "ポーション"
    //   2 → "エーテル"
    //   3 → "エリクサー"
    //   それ以外 → "？？？"
    // 例: ItemName(2) → "エーテル"
    //     ItemName(9) → "？？？"
    public static string ItemName(int itemId)
    {
        switch (itemId)
        {
            case 1: return "ポーション";
            case 2: return "エーテル";
            case 3: return "エリクサー";
            default: return "？？？";
        }
    }

    // ===== 演習7: HP バーの色（第1章の復習を含みます） =====
    // 残り HP の割合（currentHp ÷ maxHp）に応じて、次の色の名前を返します。
    //   0.5 より大きい → "green"
    //   0.2 より大きい → "yellow"
    //   それ以外       → "red"
    // 例: HpBarColor(80, 100) → "green"
    //     HpBarColor(30, 100) → "yellow"
    //     HpBarColor(20, 100) → "red"
    // 注意: 第1章で学んだ「整数どうしの割り算」の規則に気をつけてください。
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

    // ===== 演習8: 二段ジャンプ（自分で規則を条件式にする練習） =====
    // ゲームの仕様は次のとおりです。
    //   - 地面にいる（isGrounded が true）ときは、いつでもジャンプできます
    //   - 空中にいるときは、空中ジャンプを使った回数 airJumpsUsed が
    //     上限 maxAirJumps より少ないときだけジャンプできます
    // ジャンプできるなら true を、できないなら false を返します。
    // 例: CanJump(true, 0, 1)  → true   （地面にいる）
    //     CanJump(false, 0, 1) → true   （空中にいて、まだ1回も空中ジャンプしていない）
    //     CanJump(false, 1, 1) → false  （空中にいて、空中ジャンプをもう使い切った）
    public static bool CanJump(bool isGrounded, int airJumpsUsed, int maxAirJumps)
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

    // ===== 演習9: 無敵時間つきのダメージ（自分で規則をコードにする練習） =====
    // ダメージを受けたあとの、新しい HP を返します。
    // ゲームの仕様は次のとおりです。
    //   - 無敵中（isInvincible が true）のときは、ダメージを受けず、hp をそのまま返します
    //   - 無敵中でなければ、hp から damage を引きます
    //   - ただし、HP は 0 より下にはなりません
    // 例: ReceiveDamage(50, 20, false) → 30
    //     ReceiveDamage(50, 20, true)  → 50
    //     ReceiveDamage(10, 30, false) → 0
    public static int ReceiveDamage(int hp, int damage, bool isInvincible)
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
}
