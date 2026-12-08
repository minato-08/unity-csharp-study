// 第3章 演習
//
// この章で書き換えるのは、このファイルだけです。
// 各メソッドの「TODO」と書かれた行を消して、正しい処理を書いてください。
// 書き終えたら、このフォルダで `dotnet run` を実行すると採点されます。
//
// 「return 0; // TODO」のような行は、ビルドを通すために置いてある仮の答えです。消して書き直して構いません。
// この章の演習では、Math.Max や、README に出てこない便利なメソッド（Sum、Max など）は使わず、
// ループで書いてください。メソッドの中で何が起きているかを、自分で書けるようになることが目的です。

using System;
using System.Collections.Generic;
using System.Net.Http;

public static class Exercises
{
    // ===== 演習1: 合計スコア =====
    // 配列 scores のすべての要素を足した合計を返します。
    // 例: Sum(new int[] { 10, 20, 30 }) → 60
    //     Sum(new int[] { })           → 0
    public static int Sum(int[] scores)
    {
        int sum = 0;
        foreach (int score in scores)
        {
            sum += score;
        }
        return sum;
    }

    // ===== 演習2: 生き残っている敵の数 =====
    // 配列 hps には、敵1体ずつの HP が入っています。HP が 0 より大きい敵の数を返します。
    // 例: CountAlive(new int[] { 10, 0, 5, -3 }) → 2
    public static int CountAlive(int[] hps)
    {
        int count = 0;
        foreach (int hp in hps)
        {
            if (hp > 0)
            {
                count++;
            }
        }
        return count;
    }

    // ===== 演習3: 最大ダメージ =====
    // 配列 damages の中で一番大きい値を返します。
    // damages には、必ず1つ以上の値が入っているものとします。
    // 例: MaxDamage(new int[] { 12, 45, 7 }) → 45
    //     MaxDamage(new int[] { -5, -2 })    → -2
    // ヒント: これまでの最大値を覚えておく変数を1つ作ります。その変数の最初の値を何にすればよいかを考えてください。
    public static int MaxDamage(int[] damages)
    {
        int maxDamage = damages[0];
        foreach (int damage in damages)
        {
            if (damage > maxDamage)
            {
                maxDamage = damage;
            }
        }
        return maxDamage;
    }

    // ===== 演習4: アイテムを探す =====
    // 配列 items の中から target と同じ文字列を探し、最初に見つかった位置（インデックス）を返します。
    // 見つからなければ -1 を返します。
    // 例: IndexOf(new string[] { "剣", "盾", "薬" }, "盾") → 1
    //     IndexOf(new string[] { "剣", "盾", "薬" }, "弓") → -1
    public static int IndexOf(string[] items, string target)
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == target)
            {
                return i;
            }
        }
        return -1;
    }

    // ===== 演習5: 全体攻撃 =====
    // 敵全員の HP が入った配列 hps から、それぞれ damage を引いた新しい HP の配列を作って返します。
    // HP は 0 より下にはなりません。
    // 元の配列 hps は書き換えず、新しい配列を作ってください（README の「配列を作って返す」を読んでください）。
    // 例: DamageAll(new int[] { 50, 10, 30 }, 20) → { 30, 0, 10 }
    public static int[] DamageAll(int[] hps, int damage)
    {
        int len = hps.Length;
        int[] damagedHps = new int[len];
        for (int i = 0; i < len; i++)
        {
            int tmp = hps[i] - damage;
            damagedHps[i] = tmp > 0 ? tmp : 0;
        }
        return damagedHps;
    }

    // ===== 演習6: 倒した敵を取り除く =====
    // List hps の中から、HP が 0 より大きい要素だけを集めた新しい List を作って返します。
    // 要素の順番は、元の List と同じにします。
    // 例: AliveOnly([30, 0, 15, -5, 8]) → [30, 15, 8]
    public static List<int> AliveOnly(List<int> hps)
    {
        List<int> aliveHps = new List<int>();
        foreach (int hp in hps)
        {
            if (hp > 0)
            {
                aliveHps.Add(hp);
            }
        }
        return aliveHps;
    }

    // ===== 演習7: お会計 =====
    // prices は「商品名 → 値段」の Dictionary です。cart は買う商品名の配列で、同じ商品名が何度出てきても構いません。
    // cart に入っている商品の値段をすべて足して返します。
    // prices に登録されていない商品名は無視します（0円として扱います）。
    // 例: prices = { "薬": 50, "剣": 300 }
    //     TotalPrice(prices, new string[] { "薬", "薬", "剣" })   → 400
    //     TotalPrice(prices, new string[] { "薬", "謎の石" })     → 50
    public static int TotalPrice(Dictionary<string, int> prices, string[] cart)
    {
        int totalPrice = 0;
        foreach (string itemName in cart)
        {
            if (prices.TryGetValue(itemName, out int price))
            {
                totalPrice += price;
            }
        }
        return totalPrice;
    }

    // ===== 演習8: 最大コンボ数（自分で規則をコードにする練習） =====
    // hits には、攻撃1回ごとの結果が入っています。true は「当たった」、false は「外れた」を表します。
    // 連続で当たった回数のうち、一番長いものを返します。攻撃が外れたら、コンボ数は 0 から数え直します。
    // 例: LongestCombo(new bool[] { true, true, false, true, true, true, false }) → 3
    //     LongestCombo(new bool[] { false, false })                              → 0
    // ヒント: 「今のコンボ数」と「これまでの最大コンボ数」の2つの値を覚えておきます。
    public static int LongestCombo(bool[] hits)
    {
        int currentCombo = 0, maxCombo = 0;
        foreach (bool isHit in hits)
        {
            if (isHit)
            {
                currentCombo++;
            }
            else
            {
                currentCombo = 0;
            }

            if (currentCombo > maxCombo)
            {
                maxCombo = currentCombo;
            }
        }
        return maxCombo;
    }

    // ===== 演習9: 一番近い敵を狙う（自分で規則をコードにする練習） =====
    // distances[i] には i 番目の敵までの距離が、hps[i] には i 番目の敵の HP が入っています（2つの配列の長さは同じです）。
    // 生きている敵（HP が 0 より大きい敵）の中で、一番近い敵のインデックスを返します。
    // 生きている敵が1体もいなければ、-1 を返します。
    // 距離が同じ敵が複数いる場合は、インデックスが小さいほうを返します。
    // 例: NearestAlive(new float[] { 5f, 2f, 8f }, new int[] { 10, 0, 3 }) → 0
    //     （1番の敵は一番近いものの、HP が 0 なので対象外です。残りの0番（5f）と2番（8f）のうち、近いのは0番です）
    //     NearestAlive(new float[] { 5f }, new int[] { 0 })                → -1
    public static int NearestAlive(float[] distances, int[] hps)
    {
        int len = distances.Length;
        float nearestAlive = float.PositiveInfinity;
        int nearestAliveIndex = -1;
        for (int i = 0; i < len; i++)
        {
            if (hps[i] > 0 && distances[i] < nearestAlive)
            {
                nearestAlive = distances[i];
                nearestAliveIndex = i;
            }
        }
        return nearestAliveIndex;
    }
}
