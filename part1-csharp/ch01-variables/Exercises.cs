// 第1章 演習
//
// 書き換えるのはこのファイルだけ。
// 各メソッドの「TODO」の行を消して、正しい計算を書く。
// 書いたら、このフォルダで `dotnet run` を実行すると採点される。
//
// 今はまだ「public static」の意味は分からなくてOK（第4章で説明する）。
// 「メソッドを作るときのお決まりの書き出し」と思っておく。

public static class Exercises
{
    // ===== 演習1: スコア加算 =====
    // 今のスコア currentScore に、獲得ポイント points を足した値を返す。
    // 例: AddScore(100, 50) → 150
    public static int AddScore(int currentScore, int points)
    {
        return 0; // TODO
    }

    // ===== 演習2: ダメージ計算 =====
    // 攻撃力 attack から防御力 defense を引いた値を返す。
    // （防御が攻撃より高い場合のことは第2章で扱う。今は単純に引くだけ）
    // 例: CalcDamage(30, 12) → 18
    public static int CalcDamage(int attack, int defense)
    {
        return 0; // TODO
    }

    // ===== 演習3: HP をダメージぶん減らす =====
    // hp から damage を引いた「新しいHP」を返す。
    // ただし変数 hp を使って「hp = hp - damage;」または「hp -= damage;」の形で書いてから、
    // return hp; で返すこと（代入の練習）。
    // 例: TakeDamage(100, 30) → 70
    public static int TakeDamage(int hp, int damage)
    {
        // TODO: ここで hp を減らす

        return hp;
    }

    // ===== 演習4: HP バーの割合 =====
    // HP バーの長さに使う「残りHPの割合」を 0.0〜1.0 の float で返す。
    // 例: HpRatio(50, 100) → 0.5f
    // 注意: int ÷ int は小数が切り捨てられる。README の「割り算の罠」を読むこと。
    public static float HpRatio(int currentHp, int maxHp)
    {
        return 0f; // TODO
    }

    // ===== 演習5: 秒 → 分と秒 =====
    // 合計秒数 totalSeconds から「何分」かを返す。
    // 例: Minutes(125) → 2
    public static int Minutes(int totalSeconds)
    {
        return 0; // TODO
    }

    // 合計秒数 totalSeconds から「分を除いた残りの秒」を返す。
    // 例: Seconds(125) → 5
    // ヒント: 割り算の「余り」を出す演算子がある。
    public static int Seconds(int totalSeconds)
    {
        return 0; // TODO
    }

    // ===== 演習6: タイマーの表示文字列 =====
    // 合計秒数を "02:05" のような文字列にして返す。
    // 上で作った Minutes と Seconds を呼び出して使うこと。
    // 例: TimerText(125) → "02:05"
    // ヒント: README の「文字列補間」と「書式指定」を読む。
    public static string TimerText(int totalSeconds)
    {
        return ""; // TODO
    }

    // ===== 演習7: 名前とレベルの表示 =====
    // 例: NameTag("Minato", 3) → "Minato Lv.3"
    public static string NameTag(string name, int level)
    {
        return ""; // TODO
    }

    // ===== 演習8: 生きているか =====
    // hp が 0 より大きければ true、そうでなければ false を返す。
    // if を使わずに1行で書ける（比較の結果そのものが bool だから）。
    // 例: IsAlive(10) → true, IsAlive(0) → false
    public static bool IsAlive(int hp)
    {
        return false; // TODO
    }

    // ===== 演習9: 1フレームぶんの移動 =====
    // Unity の Update() で毎フレームやる計算の先取り。
    // 今の位置 x に、速さ speed（1秒あたりの移動量）× 経過時間 deltaTime を足した位置を返す。
    // 例: MoveX(0f, 5f, 0.5f) → 2.5f
    public static float MoveX(float x, float speed, float deltaTime)
    {
        return 0f; // TODO
    }
}
