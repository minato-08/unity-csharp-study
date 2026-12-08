// 第4章 演習
//
// この章で書き換えるのは、このファイルだけです。
// この章では、クラス名・フィールド・メソッドの名前といったクラスの骨組みは、あらかじめ書いてあります。
// 各メソッドの「TODO」と書かれた部分を消して、正しい処理を書いてください。演習8だけは、フィールドも自分で決めて書きます。
// 書き終えたら、このフォルダで `dotnet run` を実行すると採点されます。
//
// 「return false; // TODO」のような行は、ビルドを通すために置いてある仮の答えです。消して書き直して構いません。
// 演習6 は第3章の復習なので、Math.Min や README に出てこない便利なメソッドは使わず、ループで書いてください。
//
// Unity では「1つのファイルに1つのクラスを書き、ファイル名とクラス名を同じにする」という決まりがあります。
// この演習では、全体を見やすくするために、すべてのクラスを1つのファイルにまとめて書いています。

using System;
using System.Collections.Generic;

// ===== 演習1: 財布 =====
// フィールド Gold を使うメソッドを3つ書きます。
// このクラスにはコンストラクタがないので、new Wallet() で作ったときの Gold は 0 から始まります。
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
    // ヒント: 上の CanAfford を、このメソッドの中から呼んで構いません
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

    // ===== 演習2: コンストラクタ =====
    // new Enemy("スライム", 30) で作ったときに、
    // Name が "スライム"、MaxHp が 30、Hp も 30（満タン）になるようにします。
    public Enemy(string name, int maxHp)
    {
        Name = name;
        MaxHp = maxHp;
        Hp = maxHp;
    }

    // ===== 演習3: ダメージを受ける =====
    // Hp から damage を引きます。ただし、Hp は 0 より下にはなりません。
    // マイナスのダメージで HP が回復してしまわないように、damage が 0 以下のときは何もしません。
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

    // ===== 演習4: 式形式のプロパティ（読むたびに計算して返す） =====
    // IsDead: Hp が 0 以下なら true を返します。
    // 例: Hp 0 → true、Hp 1 → false
    public bool IsDead => Hp <= 0; // TODO

    // HpRatio: 残り HP の割合（0.0〜1.0）を float で返します。
    // 例: Hp 15, MaxHp 30 → 0.5f    Hp 10, MaxHp 40 → 0.25f
    // 第1章で学んだ「整数どうしの割り算」の規則に注意してください
    public float HpRatio => (float)Hp / MaxHp; // TODO
}

// ===== 演習5: クラスの外から書き換えられない HP =====
// Hp と MaxHp は { get; private set; } のプロパティなので、クラスの外からは読めますが、書き換えられません。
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

    // このメソッドは、最初から中身が書いてあります。Heal を書くときの参考に読んでください。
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
    //     このゲームには蘇生がないので、Hp が 0（倒れている）のときは回復しません。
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
    // ===== 演習6: 一番弱っている敵を狙う（第3章の復習） =====
    // enemies の中で、生きている（Hp が 0 より大きい）敵のうち、Hp が一番小さい敵のインデックスを返します。
    // 生きている敵が1体もいなければ -1 を返します。Hp が同じ敵が複数いる場合は、インデックスが小さいほうを返します。
    // 例: [スライム Hp 30, ゴブリン Hp 0, コウモリ Hp 12] → 2
    //     （ゴブリンは Hp 0 で倒れているので対象外です。残りの 30 と 12 のうち、小さいのはコウモリです）
    //     [ゴブリン Hp 0] → -1
    // 書き始める前に、これまでで一番小さい Hp を覚えておく変数の、最初の値を何にするかを決めてください（第3章でつまずいた点です）。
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

// ===== 演習7: インベントリ =====
// 「アイテム名 → 個数」の対応を Dictionary に保存しておくクラスです。
// フィールド items は private なので、クラスの外からは使えません。クラスの外からは、下の3つのメソッドを通してだけ操作します。
public class Inventory
{
    private Dictionary<string, int> items = new Dictionary<string, int>();

    // name のアイテムを count 個増やします。まだ登録されていないアイテムなら、新しく登録します。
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

// ===== 演習8: クールダウン（自分で設計する練習） =====
// スキルを使ったあと、duration 秒のあいだはそのスキルを使えなくする仕組みを作ります。
// 採点プログラムは、次の順番でメソッドやプロパティを呼びます。
//
//   Cooldown dash = new Cooldown(2f);  // クールダウン 2 秒
//   dash.IsReady    → true   最初は使える
//   dash.TryUse()   → true   使えた。ここからクールダウンが始まる
//   dash.IsReady    → false
//   dash.TryUse()   → false  まだ使えない（使えなかったときは、どのフィールドも変わらない）
//   dash.Tick(1.5f)          1.5 秒たった
//   dash.IsReady    → false  残りは 0.5 秒
//   dash.Tick(0.5f)          さらに 0.5 秒たった
//   dash.IsReady    → true   また使える
//
// Tick(deltaTime) は、「deltaTime 秒が経過した」ことをこのオブジェクトに伝えるメソッドです。
// Unity では、Update から毎フレーム Tick(Time.deltaTime) のように呼ぶことになります（第10章）。
//
// 必要なフィールドは自分で決めて、下の「ここにフィールドを書く」の位置に書いてください。
// 書き始める前に、「このオブジェクトは何を覚えておく必要があるか」を日本語で書き出してください。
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
