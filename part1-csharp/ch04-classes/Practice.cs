// 第4章 節ごとの練習問題
//
// README の各節を読み終えたら、その節に対応する練習問題を解いてください。
// 演習（Exercises.cs）のクラス名と衝突しないよう、練習用クラスには Practice の接頭辞を付けています。
// 各メソッドやプロパティの「TODO」と書かれた部分を消して、正しい処理を書いてください。
//
// 採点コマンド:
//   dotnet run -- p1   （第1節の練習だけ採点）
//   dotnet run -- p    （練習問題をすべて採点）
//
// 「return null; // TODO」や「return 0; // TODO」は、ビルドを通すための仮の答えです。

using System;
using System.Collections.Generic;

// ===== 練習1（第1節: クラスの定義と new・フィールドの読み書き） =====

public class PracticeItem
{
    public string Name;
    public int Price;
}

// ===== 練習2（第2節: インスタンスメソッドとメソッド間呼び出し） =====

public class PracticeSlime
{
    public int Hp;

    // (2a) ダメージを受ける
    // 自分の Hp から damage を引きます。Hp が 0 未満になった場合は 0 にします。
    // 例: Hp 20 → TakeHit(8) → Hp 12 → TakeHit(30) → Hp 0
    public void TakeHit(int damage)
    {
        // TODO
    }

    // (2b) 生きているか判定する
    // Hp が 0 より大きければ true、そうでなければ false を返します。
    public bool IsAlive()
    {
        return false; // TODO
    }

    // (2c) 別のスライムを攻撃する（メソッド内から別のメソッドを呼ぶ）
    // 自分が生きているとき（IsAlive() が true）だけ、相手 target の TakeHit(power) を呼びます。
    // 自分が倒れているときは何もしません。
    // 例: 自分の Hp 10 で target(Hp 30) に Attack(target, 7) → target.Hp は 23
    //     自分の Hp 0 で target(Hp 23) に Attack(target, 7)  → target.Hp は 23 のまま
    public void Attack(PracticeSlime target, int power)
    {
        // TODO
    }
}

// ===== 練習3（第3節: フィールドの既定値と初期状態） =====

public class PracticeHero
{
    public string Name;
    public int Level;
    public bool IsPoisoned;
}

// ===== 練習4（第4節: コンストラクタと this） =====

public class PracticeSpell
{
    private string name = "";
    private int mpCost = 0;
    private int remainingUses = 0;

    // (4a) コンストラクタ
    // 引数名とフィールド名が同じため、this. を使ってフィールドへ代入してください。
    // remainingUses には maxUses を入れ、生成直後は使用回数が満タンの状態にします。
    // 例: new PracticeSpell("ファイア", 10, 5)
    //     → GetName() は "ファイア"、GetMpCost() は 10、GetRemainingUses() は 5
    // ヒント: this.name = name; のように this. を付けてフィールドを明示します。
    public PracticeSpell(string name, int mpCost, int maxUses)
    {
        // TODO
    }

    // 以下の3つは採点用の読み取りメソッドです（書き換え不要）
    public string GetName() => name;
    public int GetMpCost() => mpCost;
    public int GetRemainingUses() => remainingUses;
}

// ===== 練習5（第5節: アクセス修飾子 public / private） =====

public class PracticeVault
{
    // 外部から直接書き換えられないよう private にしています
    private int gold = 0;

    // 現在の所持金を返す読み取りメソッド（実装済み・書き換え不要）
    public int GetGold() => gold;

    // (5a) お金を預ける
    // amount が 0 より大きいときだけ gold に足します。0 以下のときは何もしません。
    // 例: Deposit(100) → 100、続けて Deposit(-50) → 100 のまま
    public void Deposit(int amount)
    {
        // TODO
    }

    // (5b) お金を引き出す
    // amount が 0 より大きく、かつ gold が amount 以上あるときだけ gold から引いて true を返します。
    // 条件を満たさないときは gold を変えず false を返します。
    // 例: gold 100 で TryWithdraw(40) → true（残り 60）、続けて TryWithdraw(100) → false（残り 60）
    public bool TryWithdraw(int amount)
    {
        return false; // TODO
    }
}

// ===== 練習6（第6節: プロパティ） =====

public class PracticeStatus
{
    public int MaxHp { get; private set; }
    public int Hp { get; private set; }

    // (6a) コンストラクタ: MaxHp と Hp の両方を maxHp に設定します。
    public PracticeStatus(int maxHp)
    {
        // TODO
    }

    // このメソッドは実装済みです（書き換え不要）
    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;
        Hp -= damage;
        if (Hp < 0) Hp = 0;
    }

    // (6b) 式形式のプロパティ: Hp が 0 以下なら true を返します。
    public bool IsDead => false; // TODO

    // (6c) 式形式のプロパティ: Hp が MaxHp 以上なら true を返します。
    public bool IsFullHp => false; // TODO
}

public class PracticeAudioVolume
{
    private float volume = 0f;

    // (6d) バッキングフィールド検証付きプロパティ（Unity の音量 0.0f〜1.0f）
    // get は volume を返します（実装済み）。
    // set は代入された value が 0f 未満なら 0f、1f より大きければ 1f に丸めて volume へ保存します。
    // 例: Volume = 0.7f → 0.7f、Volume = -0.5f → 0f、Volume = 2.0f → 1f
    public float Volume
    {
        get { return volume; }
        set
        {
            // TODO
        }
    }
}

// ===== 練習7（第7節: List<クラス> の操作） =====

public class PracticeUnit
{
    public string Name;
    public int Hp;

    public PracticeUnit(string name, int hp)
    {
        Name = name;
        Hp = hp;
    }

    public bool IsAlive => Hp > 0;

    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;
        Hp -= damage;
        if (Hp < 0) Hp = 0;
    }
}

// ===== 練習8（第8節: コレクション型フィールドを持つクラス） =====

public class PracticeBattleLog
{
    private List<string> logs = new List<string>();

    // (8a) 記録されているログの件数を返す式形式プロパティ
    public int Count => 0; // TODO

    // (8b) ログを1件末尾へ追加する
    public void Add(string message)
    {
        // TODO
    }

    // (8c) 最後に追加されたログを返す
    // ログが1件もなければ空文字 "" を返します。
    // ヒント: 末尾の要素は logs[logs.Count - 1] で取得できます。
    public string GetLast()
    {
        return ""; // TODO
    }
}

// ===== 練習9（第9節: static メンバー） =====

public class PracticeEnemyCounter
{
    // クラス全体で1つ共有される static フィールド
    public static int TotalSpawned;

    public string Name { get; private set; }

    // (9a) コンストラクタ
    // Name に name を設定し、さらに TotalSpawned を 1 増やします。
    public PracticeEnemyCounter(string name)
    {
        // TODO
    }

    // (9b) static メソッド: TotalSpawned を 0 にリセットします。
    public static void ResetCount()
    {
        // TODO
    }

    // (9c) static メソッド: 敵の体数 count と1体あたりの HP hpPerEnemy から合計 HP を返します。
    // 例: CalcTotalHp(4, 30) → 120
    public static int CalcTotalHp(int count, int hpPerEnemy)
    {
        return 0; // TODO
    }
}

// ===== 練習1・練習3・練習7 用の static メソッド =====

public static class Practice
{
    // (1a) new でオブジェクトを作ってフィールドを設定する
    // PracticeItem を new で生成し、Name に "回復薬"、Price に 50 を代入して返します。
    public static PracticeItem CreatePotion()
    {
        return null; // TODO
    }

    // (1b) オブジェクトのフィールドを読み書きする
    // 渡された item の Price を 2 倍に書き換えます。
    // 例: Price が 50 の item を渡すと、item.Price が 100 になる
    public static void DoublePrice(PracticeItem item)
    {
        // TODO
    }

    // (3a) 初期状態を設定した勇者を作る
    // PracticeHero を new で生成し、Name に name、Level に 1、IsPoisoned に false を設定して返します。
    // ヒント: Level を代入し忘れると int の既定値 0 のままになります。オブジェクト初期化子も使えます。
    public static PracticeHero CreateStarterHero(string name)
    {
        return null; // TODO
    }

    // (3b) 状態を初期値へ戻す
    // 渡された hero の Level を 1 に、IsPoisoned を false に書き換えます（Name は変えません）。
    public static void ResetHero(PracticeHero hero)
    {
        // TODO
    }

    // (7a) List<PracticeUnit> の全員にダメージを与える
    // foreach で units 内のすべてのユニットに対して TakeDamage(damage) を呼び出します。
    public static void DamageAllUnits(List<PracticeUnit> units, int damage)
    {
        // TODO
    }

    // (7b) 生きているユニットの数を数える
    // units の中で IsAlive が true のユニット数を返します。
    public static int CountAliveUnits(List<PracticeUnit> units)
    {
        return 0; // TODO
    }
}
