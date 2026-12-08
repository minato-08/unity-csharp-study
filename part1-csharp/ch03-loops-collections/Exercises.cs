// 第3章 総合演習
//
// この章の節ごとの練習問題（Practice.cs）を終えたら、このファイルの総合演習に挑戦してください。
// 基礎（★☆☆）・標準（★★☆）・応用・設計（★★★）の3段階で構成されています。
// 各メソッドの「TODO」と書かれた行を消して、正しい処理を書いてください。
//
// 採点コマンド:
//   dotnet run -- ex1   （演習1だけ採点）
//   dotnet run -- ex    （総合演習をすべて採点）
//   dotnet run          （練習問題と総合演習をすべて採点）
//
// 「return 0; // TODO」のような行は、ビルドを通すために置いてある仮の答えです。消して書き直して構いません。
// この章の演習では Math.Max / Math.Min や LINQ（Sum / Max など）は使わず、ループで書いてください。

using System;
using System.Collections.Generic;
using System.Net.Http;

public static class Exercises
{
    // ========================================
    // 基礎（★☆☆）
    // ========================================

    // ===== 演習1（★☆☆）: 生き残っている敵の数 =====
    // 配列 hps には敵1体ずつの HP が入っています。HP が 0 より大きい敵の数を返します。
    // 例: CountAlive(new int[] { 10, 0, 5, -3 }) → 2
    //     CountAlive(new int[] { })              → 0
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

    // ===== 演習2（★☆☆）: 最大ダメージ =====
    // 配列 damages の中で一番大きい値を返します。
    // damages には必ず1つ以上の値が入っているものとします。
    // 例: MaxDamage(new int[] { 12, 45, 7 }) → 45
    //     MaxDamage(new int[] { -5, -2 })    → -2
    // ヒント: 最大値を覚えておく変数の初期値を何にすれば負の数にも対応できるか確認してください。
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

    // ===== 演習3（★☆☆）: アイテムを探す =====
    // 配列 items の中から target と同じ文字列を探し、最初に見つかった位置（インデックス）を返します。
    // 見つからなければ -1 を返します。
    // 例: IndexOf(new string[] { "剣", "盾", "薬", "盾" }, "盾") → 1
    //     IndexOf(new string[] { "剣", "盾", "薬" }, "弓")       → -1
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

    // ========================================
    // 標準（★★☆）
    // ========================================

    // ===== 演習4（★★☆）: 全体攻撃 =====
    // 敵全員の HP が入った配列 hps から、それぞれ damage を引いた新しい HP の配列を作って返します。
    // HP は 0 未満にはなりません。また、damage が 0 以下のときは元の HP のままにします。
    // 元の配列 hps は書き換えず、新しい配列を作ってください（第6節参照）。
    // 例: DamageAll(new int[] { 50, 10, 30 }, 20) → { 30, 0, 10 }
    //     DamageAll(new int[] { 50, 10 }, -5)     → { 50, 10 }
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

    // ===== 演習5（★★☆）: 倒した敵を取り除く =====
    // List hps の中から、HP が 0 より大きい要素だけを集めた新しい List を作って返します。
    // 元の List hps は書き換えず、要素の順番は元の List と同じにします。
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

    // ===== 演習6（★★☆）: 敵一覧のステータス表示（第1・2章との組み合わせ） =====
    // names[i] には i 番目の敵の名前、hps[i] には i 番目の敵の HP が入っています（2つの配列の長さは同じです）。
    // 各敵の状態を次の規則で文字列に整形し、同じ順番で List<string> に格納して返します。
    //   - HP が 0 以下  → "{名前}: 戦闘不能"
    //   - HP が 1〜20   → "{名前}: ピンチ({HP})"
    //   - HP が 21 以上 → "{名前}: 元気({HP})"
    // 例: names = { "スライム", "ゴブリン", "ドラゴン" }, hps = { 0, 15, 80 }
    //     → ["スライム: 戦闘不能", "ゴブリン: ピンチ(15)", "ドラゴン: 元気(80)"]
    public static List<string> FormatEnemyStatus(string[] names, int[] hps)
    {
        return new List<string>(); // TODO
    }

    // ===== 演習7（★★☆）: お会計 =====
    // prices は「商品名 → 値段」の Dictionary です。cart は買う商品名の配列で、同じ商品名が何度出てきても構いません。
    // cart に入っている商品の値段をすべて足して返します。
    // prices に登録されていない商品名は無視します（0円として扱います）。
    // 例: prices = { "薬": 50, "剣": 300 }
    //     TotalPrice(prices, new string[] { "薬", "薬", "剣" }) → 400
    //     TotalPrice(prices, new string[] { "薬", "謎の石" })   → 50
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

    // ========================================
    // 応用・設計（★★★）
    // ========================================

    // ===== 演習8（★★★）: 最大コンボ数 =====
    // hits には攻撃1回ごとの結果が入っています。true は「当たった」、false は「外れた」を表します。
    // 連続で当たった回数のうち、一番長いものを返します。攻撃が外れたら、コンボ数は 0 から数え直します。
    // 例: LongestCombo(new bool[] { true, true, false, true, true, true, false }) → 3
    //     LongestCombo(new bool[] { false, false })                              → 0
    //
    // 書き始める前の整理ガイド:
    //   1. ループの前に用意する変数: 「今の連続ヒット数」と「これまでの最大コンボ数」の2つ
    //   2. 1周ごとの更新: true なら今の連続数を 1 増やし、最大を超えていれば更新。false なら今の連続数を 0 に戻す
    //   3. 戻り値: これまでの最大コンボ数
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

    // ===== 演習9（★★★）: 一番近い敵を狙う =====
    // distances[i] には i 番目の敵までの距離、hps[i] には i 番目の敵の HP が入っています（2つの配列の長さは同じです）。
    // 生きている敵（HP が 0 より大きい敵）の中で、一番近い敵のインデックスを返します。
    // 生きている敵が1体もいなければ -1 を返します。距離が同じ敵が複数いる場合は、インデックスが小さいほうを返します。
    // 例: NearestAlive(new float[] { 5f, 2f, 8f }, new int[] { 10, 0, 3 }) → 0
    //     （1番は距離 2f で一番近いものの HP が 0 なので対象外。残りの 0番(5f) と 2番(8f) では 0番が近い）
    //     NearestAlive(new float[] { 5f }, new int[] { 0 })                → -1
    //
    // 書き始める前の整理ガイド:
    //   1. ループの前に用意する変数: 「これまでに見つけた一番近い敵のインデックス（初期値 -1）」と
    //      「その敵までの距離（初期値 float.PositiveInfinity）」の2つ
    //   2. 1周ごとの更新: hps[i] > 0 かつ distances[i] < bestDistance のときだけ2つの変数を更新
    //   3. 戻り値: 見つけたインデックス（1体も生き残っていなければ -1 のまま返る）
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
