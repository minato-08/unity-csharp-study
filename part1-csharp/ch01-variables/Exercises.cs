// 第1章 演習
//
// この章で書き換えるのは、このファイルだけです。
// 各メソッドの「TODO」と書かれた行を消して、正しい計算を書いてください。
// 書き終えたら、このフォルダで `dotnet run` を実行すると採点されます。
//
// 「public static」の意味は第4章で説明するので、今は分からなくても構いません。
// メソッドを書くときの決まった書き出しとして、そのまま書いておいてください。

public static class Exercises
{
    // ===== 演習1: スコア加算 =====
    // 今のスコア currentScore に、獲得ポイント points を足した値を返します。
    // 例: AddScore(100, 50) → 150
    public static int AddScore(int currentScore, int points)
    {
        return currentScore + points; // TODO
    }

    // ===== 演習2: ダメージ計算 =====
    // 攻撃力 attack から防御力 defense を引いた値を返します。
    // （防御力が攻撃力より高い場合の扱いは第2章で学びます。この演習では単純に引くだけです）
    // 例: CalcDamage(30, 12) → 18
    public static int CalcDamage(int attack, int defense)
    {
        return attack - defense; // TODO
    }

    // ===== 演習3: HP をダメージの分だけ減らす =====
    // hp から damage を引いた、新しい HP を返します。
    // 代入の練習なので、変数 hp を使って「hp = hp - damage;」または「hp -= damage;」と書いてから、
    // return hp; で返してください。
    // 例: TakeDamage(100, 30) → 70
    public static int TakeDamage(int hp, int damage)
    {
        hp -= damage;

        return hp;
    }

    // ===== 演習4: HP バーの割合 =====
    // HP バーの長さを決めるのに使う「残り HP の割合」を、0.0〜1.0 の float で返します。
    // 例: HpRatio(50, 100) → 0.5f
    // 注意: int ÷ int の計算では小数部分が切り捨てられます。README の「整数どうしの割り算」を読んでください。
    public static float HpRatio(int currentHp, int maxHp)
    {
        float ratio = (float)currentHp / maxHp;

        return ratio; // TODO
    }

    // ===== 演習5: 秒を分と秒に分ける =====
    // 合計秒数 totalSeconds が何分にあたるかを返します。
    // 例: Minutes(125) → 2
    public static int Minutes(int totalSeconds)
    {
        int minutes = totalSeconds / 60;
        return minutes; // TODO
    }

    // 合計秒数 totalSeconds から、分を除いた残りの秒数を返します。
    // 例: Seconds(125) → 5
    // ヒント: 割り算の余りを求める演算子があります。
    public static int Seconds(int totalSeconds)
    {
        int seconds = totalSeconds % 60;
        return seconds; // TODO
    }

    // ===== 演習6: タイマーの表示文字列 =====
    // 合計秒数を "02:05" のような文字列にして返します。
    // 上で書いた Minutes と Seconds を呼び出して使ってください。
    // 例: TimerText(125) → "02:05"
    // ヒント: README の「文字列補間」と「書式指定」を読んでください。
    public static string TimerText(int totalSeconds)
    {
        int minutes = Minutes(totalSeconds);
        int seconds = Seconds(totalSeconds);

        return $"{minutes:00}:{seconds:00}"; // TODO
    }

    // ===== 演習7: 名前とレベルの表示 =====
    // 名前 name とレベル level から、「名前 Lv.レベル」の形の文字列を作って返します。
    // 例: NameTag("Minato", 3) → "Minato Lv.3"
    public static string NameTag(string name, int level)
    {
        return $"{name} Lv.{level}"; // TODO
    }

    // ===== 演習8: 生きているかどうか =====
    // hp が 0 より大きければ true を、そうでなければ false を返します。
    // 比較の結果そのものが bool の値なので、if を使わずに1行で書けます。
    // 例: IsAlive(10) → true, IsAlive(0) → false
    public static bool IsAlive(int hp)
    {
        return hp > 0; // TODO
    }

    // ===== 演習9: 1フレーム分の移動 =====
    // Unity の Update() で毎フレーム行う計算を、先に練習します。
    // 今の位置 x に、速さ speed（1秒あたりの移動量）× 経過時間 deltaTime を足した位置を返します。
    // 例: MoveX(0f, 5f, 0.5f) → 2.5f
    public static float MoveX(float x, float speed, float deltaTime)
    {
        return x + speed * deltaTime; // TODO
    }
}
