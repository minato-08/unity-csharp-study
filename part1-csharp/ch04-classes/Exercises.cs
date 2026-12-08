// 第4章 総合演習
//
// 節ごとの練習問題（Practice.cs）を終えたら、このファイルの総合演習に挑戦してください。
// 基礎（★☆☆）・標準（★★☆）・応用・設計（★★★）の3段階で構成されています。
// クラス名・メソッド名の骨組みはあらかじめ書いてあります。各箇所の「TODO」を消して実装してください。
// 演習8と演習9では、必要なフィールドも自分で決めて書きます。
//
// 採点コマンド:
//   dotnet run -- ex1   （演習1だけ採点）
//   dotnet run -- ex    （総合演習をすべて採点）
//   dotnet run          （練習問題と総合演習をすべて採点）
//
// 「return false; // TODO」のような行は、ビルドを通すために置いてある仮の答えです。消して書き直して構いません。
// 演習6 は第3章の復習のため、Math.Min や LINQ を使わずループで書いてください。
//
// Unity では「1つのファイルに1つのクラスを書き、ファイル名とクラス名を同じにする」という決まりがあります。
// この演習では全体を見やすくするため、すべてのクラスを1つのファイルにまとめています。

using System;
using System.Collections.Generic;

// ========================================
// 基礎（★☆☆）
// ========================================

// ===== 演習1（★☆☆）: 財布 =====
// フィールド Gold を使うメソッドを3つ書きます。
// このクラスにはコンストラクタがないため、new Wallet() で生成した直後の Gold は 0 から始まります。
public class Wallet
{
    public int Gold;

    // Gold を amount だけ増やします。
    // 例: Gold が 100 のとき Earn(50) → Gold は 150
    public void Earn(int amount)
    {
        Gold += amount;
    }

    // Gold が price 以上あれば true を、足りなければ false を返します。
    // 例: Gold が 150 のとき CanAfford(150) → true、CanAfford(151) → false
    public bool CanAfford(int price)
    {
        return Gold >= price;
    }

    // 買えるなら Gold から price を引いて true を返します。買えないなら Gold を変えずに false を返します。
    // 例: Gold が 150 のとき Pay(30) → true で Gold は 120。続けて Pay(200) → false で Gold は 120 のまま
    // ヒント: 上の CanAfford をこのメソッドの中から呼んで構いません。
    public bool Pay(int price)
    {
        if (CanAfford(price))
        {
            Gold -= price;
            return true;
        }
        return false;
    }
}

public class Enemy
{
    public string Name;
    public int MaxHp;
    public int Hp;

    // ===== 演習2（★☆☆）: コンストラクタ =====
    // new Enemy("スライム", 30) で作ったときに、
    // Name が "スライム"、MaxHp が 30、Hp も 30（満タン）になるようにします。
    public Enemy(string name, int maxHp)
    {
        Name = name;
        MaxHp = maxHp;
        Hp = maxHp;
    }

    // ===== 演習3（★☆☆）: ダメージを受ける =====
    // Hp から damage を引きます。ただし、Hp は 0 より下にはなりません。
    // マイナスのダメージで HP が回復してしまわないよう、damage が 0 以下のときは何もしません。
    // 例: Hp 30 → TakeDamage(10) → Hp 20 → TakeDamage(50) → Hp 0
    //     Hp 20 → TakeDamage(-5) → Hp 20 のまま
    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }
        int temp = Hp - damage;
        Hp = temp > 0 ? temp : 0;
    }

    // ========================================
    // 標準（★★☆）
    // ========================================

    // ===== 演習4（★★☆）: 式形式のプロパティ =====
    // IsDead: Hp が 0 以下なら true を返します。
    // 例: Hp 0 → true、Hp 1 → false
    public bool IsDead => Hp <= 0; // TODO

    // HpRatio: 残り HP の割合（0.0〜1.0）を float で返します。
    // 例: Hp 15, MaxHp 30 → 0.5f    Hp 10, MaxHp 40 → 0.25f
    // 第1章で学んだ「整数どうしの割り算」の規則に注意してください。
    public float HpRatio => 0f; // TODO
}

// ===== 演習5（★★☆）: クラスの外から書き換えられない HP =====
// Hp と MaxHp は { get; private set; } のプロパティなので、クラスの外からは読めますが書き換えられません。
// 書き換えられるのは、このクラスの中のメソッドだけです。
public class Player
{
    public int MaxHp { get; private set; }
    public int Hp { get; private set; }

    // (a) コンストラクタ: MaxHp と Hp の両方を maxHp にします。
    // 例: new Player(100) → MaxHp 100, Hp 100
    public Player(int maxHp)
    {
        MaxHp = maxHp;
        Hp = maxHp;
    }

    // このメソッドは最初から中身が書いてあります。Heal を書くときの参考にしてください。
    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }

        Hp -= damage;
        if (Hp < 0)
        {
            Hp = 0;
        }
    }

    // (b) Heal: Hp を amount だけ回復します。ただし、MaxHp を超えないようにします。
    //     このゲームには蘇生がないため、Hp が 0（倒れている）のときは回復しません。
    //     amount が 0 以下のときも何もしません。
    // 例: MaxHp 100, Hp 70 → Heal(20) → Hp 90 → Heal(50) → Hp 100
    //     Hp 0 → Heal(10) → Hp 0 のまま
    public void Heal(int amount)
    {
        if (Hp <= 0 || amount <= 0)
        {
            return;
        }
        int healedHp = Hp + amount;
        Hp = healedHp <= MaxHp ? healedHp : MaxHp;
    }
}

public static class Exercises
{
    // ===== 演習6（★★☆）: 一番弱っている敵を狙う（第3章の復習） =====
    // enemies の中で、生きている（Hp が 0 より大きい）敵のうち、Hp が一番小さい敵のインデックスを返します。
    // 生きている敵が1体もいなければ -1 を返します。Hp が同じ敵が複数いる場合は、インデックスが小さいほうを返します。
    // 例: [スライム Hp 30, ゴブリン Hp 0, コウモリ Hp 12] → 2
    //     [ゴブリン Hp 0] → -1
    // ヒント: 最小 HP を覚えておく変数の初期値には int.MaxValue が使えます。
    public static int WeakestAliveIndex(List<Enemy> enemies)
    {
        int weakestAliveHp = int.MaxValue;
        int weakestAliveIndex = -1;

        for (int i = 0; i < enemies.Count; i++)
        {
            if (!enemies[i].IsDead)
            {
                if (enemies[i].Hp < weakestAliveHp)
                {
                    weakestAliveHp = enemies[i].Hp;
                    weakestAliveIndex = i;
                }
            }
        }
        
        return weakestAliveIndex;
    }
}

// ===== 演習7（★★☆）: インベントリ =====
// 「アイテム名 → 個数」の対応を Dictionary に保存しておくクラスです。
// フィールド items は private なので、クラスの外からは下の3つのメソッドを通してだけ操作します。
public class Inventory
{
    private Dictionary<string, int> items = new Dictionary<string, int>();

    // name のアイテムを count 個増やします。まだ登録されていないアイテムなら新しく登録します。
    // count が 0 以下のときは何もしません。
    // 例: Add("薬", 3) → 薬が 3 個になる。続けて Add("薬", 2) → 薬が 5 個になる
    public void Add(string name, int count)
    {
        if (items.ContainsKey(name))
        {
            items[name] += count;
        }
        else
        {
            items.Add(name, count);
        }
    }

    // name のアイテムの個数を返します。持っていない（登録されていない）なら 0 を返し、エラーにはしません。
    // 例: 薬が 5 個のとき CountOf("薬") → 5、CountOf("剣") → 0
    public int CountOf(string name)
    {
        if (items.TryGetValue(name, out int count))
        {
            return count;
        }
        return 0;
    }

    // name のアイテムを1個使います。1個以上持っていれば1つ減らして true を返します。
    // 持っていなければ何もせずに false を返します。
    // 例: 薬が 1 個のとき Use("薬") → true（薬は 0 個になる）。続けて Use("薬") → false
    public bool Use(string name)
    {
        if (CountOf(name) > 0)
        {
            items[name]--;
            return true;
        }
        return false;
    }
}

// ========================================
// 応用・設計（★★★）
// ========================================

// ===== 演習8（★★★）: クールダウン（時間管理のクラス設計） =====
// スキルを使ったあと、duration 秒のあいだはそのスキルを使えなくする仕組みを作ります。
// 採点プログラムは次の順番で呼び出します。
//
//   Cooldown dash = new Cooldown(2f);  // クールダウン 2 秒
//   dash.IsReady    → true   最初は使える
//   dash.TryUse()   → true   使えた。ここからクールダウンが始まる
//   dash.IsReady    → false
//   dash.TryUse()   → false  まだ使えない（使えなかったときは状態を変えない）
//   dash.Tick(1.5f)          1.5 秒経過した
//   dash.IsReady    → false  残りは 0.5 秒
//   dash.Tick(0.5f)          さらに 0.5 秒経過した
//   dash.IsReady    → true   また使える
//
// Tick(deltaTime) は「deltaTime 秒が経過した」ことを伝えるメソッドです。
// Unity では Update から毎フレーム Tick(Time.deltaTime) のように呼びます（第10章）。
//
// 書き始める前の整理ガイド:
//   1. 覚えておく値（フィールド）: 「待ち時間の長さ（duration）」と「残り待ち時間（remaining）」の2つ
//   2. コンストラクタでの初期状態: 最初はすぐ使えるため、残り待ち時間は 0f にする
//   3. 各メソッドの更新: TryUse が成功したら残り待ち時間を duration に設定し、Tick で deltaTime だけ減らす
public class Cooldown
{
    public float Duration;
    public float ElapsedTime;

    public Cooldown(float duration)
    {
        Duration = duration;
        ElapsedTime = float.PositiveInfinity;
    }

    // 今スキルを使えるなら true を返します。
    public bool IsReady => ElapsedTime >= Duration; // TODO

    // 使えるなら使って（クールダウンを開始して）true を返します。使えないなら何もせずに false を返します。
    public bool TryUse()
    {
        if (IsReady)
        {
            ElapsedTime = 0;
            return true;
        }
        return false;
    }

    // deltaTime 秒が経過したことを伝えます。
    public void Tick(float deltaTime)
    {
        ElapsedTime += deltaTime;
    }
}

// ===== 演習9（★★★）: アイテムショップ（オブジェクト連携と在庫管理の設計） =====
// 商品の価格と在庫を管理し、プレイヤーの財布（Wallet）と連携して購入処理を行うショップを作ります。
// ※演習1の Wallet を使うため、演習1を先に解いてから取り組んでください。
//
// 動作の流れの例（詳しくは README の「演習9 の Shop の動作仕様」を参照）:
//   Shop shop = new Shop();
//   shop.RegisterItem("回復薬", 50, 2);    // 価格 50G、在庫 2 個で登録
//   Wallet w = new Wallet();
//   w.Earn(120);
//   shop.TryBuy("回復薬", w)  → true   （w.Gold は 70、在庫は 1、TotalSales は 50）
//   shop.TryBuy("回復薬", w)  → true   （w.Gold は 20、在庫は 0、TotalSales は 100）
//   shop.TryBuy("回復薬", w)  → false  （在庫切れ。w.Gold も TotalSales も変わらない）
//
// 書き始める前の整理ガイド:
//   1. 覚えておく値（フィールド）: 「商品名 → 価格」の Dictionary と「商品名 → 在庫」の Dictionary
//   2. 確認の順番: TryBuy では buyer.Pay(price) を呼ぶ前に、未登録・在庫切れを必ず確認する
//   3. 状態更新: 買えたときだけ在庫を 1 減らし、TotalSales に price を足す
public class Shop
{
    // これまでの合計売上（クラス外からは読むだけ、クラス内から更新できます）
    public int TotalSales { get; private set; }

    // TODO: 価格と在庫を保持する private フィールドを書く（フィールド初期化子で new しておく）

    // 商品 name を価格 price、在庫 stock 個で登録します（すでに登録済みなら上書きします）。
    public void RegisterItem(string name, int price, int stock)
    {
        // TODO
    }

    // 商品 name の現在の在庫数を返します。未登録なら 0 を返します。
    public int StockOf(string name)
    {
        return 0; // TODO
    }

    // buyer が商品 name を1個買います。
    // - name が未登録、または在庫が 0 以下なら何もせず false を返します。
    // - buyer.Pay(price) が false（お金が足りない）なら、在庫も TotalSales も変えず false を返します。
    // - 買えたなら在庫を 1 減らし、TotalSales に price を足して true を返します。
    public bool TryBuy(string name, Wallet buyer)
    {
        return false; // TODO
    }
}
