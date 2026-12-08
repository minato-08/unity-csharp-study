// 第6章 節ごとの練習問題
//
// README の各解説節を読み終えたら、その場で対応する練習問題を解いてください。
// 1〜2 分で「仕組みが分かった」と実感できるよう、短く素直な問題にしています。
// 特定の節だけを採点するには、このフォルダで次のように実行します。
//   dotnet run -- p1    （第1節の練習問題だけを採点）
//   dotnet run -- p     （第6章の練習問題をすべて採点）
//
// Types.cs の IDamageable・ITickable・Enemy・Golem・Mimic・Ghost は書き換えずに使ってください。
// クラスの宣言行（public class PracticeSlime : Enemy など）やメソッド名は変えないでください。
// 「return 0; // TODO」や「=> 0; // TODO」のような行は仮の実装です。消して書き直してください。
// override したメソッド内で基底クラスの処理を呼ぶときは、必ず「base.」を付けてください。

using System;
using System.Collections.Generic;

// ===== 練習4で使う抽象クラス（このクラスは書き換えません） =====
public abstract class PracticeWeapon
{
    public abstract string WeaponName { get; }
    public abstract int Damage { get; }

    public string Describe()
    {
        return $"{WeaponName}（攻撃力 {Damage}）";
    }
}

// ===== 練習5で使う派生クラス（このクラスは書き換えません） =====
public class TreasureEnemy : Enemy
{
    public int Gold { get; }

    public TreasureEnemy(string name, int maxHp, int gold) : base(name, maxHp)
    {
        Gold = gold;
    }
}

// ===== 練習1（第1節: 継承の基本・: base(...)・protected） =====
// Enemy を継承したスライムを作ります。
// - コンストラクタで基底クラス Enemy に名前 "スライム"、最大 HP 30 を渡します
// - Heal(amount): 生きている（!IsDead）かつ amount > 0 のときだけ、Hp を amount だけ回復します。
//   Hp が MaxHp を超えるときは MaxHp に収めます（Enemy.Hp は protected set なので派生クラスから書き換えられます）
// 例: new PracticeSlime() → Name "スライム", MaxHp 30, Hp 30
//     TakeDamage(20) のあと Heal(15) → Hp 25    続けて Heal(20) → Hp 30
//     倒れた（Hp 0）あとに Heal(10) → 回復せず Hp 0 のまま
public class PracticeSlime : Enemy
{
    public PracticeSlime() : base("", 0) // TODO: base に渡す引数を書き換えてください
    {
    }

    public void Heal(int amount)
    {
        // TODO
    }
}

// ===== 練習3（第3節: virtual / override / base. / ToString） =====
// Enemy を継承し、攻撃力・被ダメージ・文字列表現（ToString）を override する練習です。
// - AttackPower: 8 を返します
// - TakeDamage(damage): damage が 0 以下なら何もしません。
//   それ以外は弱点のため damage + 2 のダメージを基底クラスの base.TakeDamage(...) に渡します
// - ToString(): Describe() の結果を返します（Unity の Debug.Log(enemy) で中身を見やすくする定番の書き方です）
// 例: new PracticeFireSlime() → AttackPower は 8、ToString() は "ファイアスライム HP 30/30"
//     TakeDamage(10) → Hp が 12 減って 18 になる    TakeDamage(0) → 減らない
public class PracticeFireSlime : Enemy
{
    public PracticeFireSlime() : base("ファイアスライム", 30)
    {
    }

    public override int AttackPower => 0; // TODO

    public override void TakeDamage(int damage)
    {
        // TODO
    }

    public override string ToString()
    {
        return ""; // TODO
    }
}

// ===== 練習4（第4節: abstract クラスと抽象メンバーの実装） =====
// 上に定義されている抽象クラス PracticeWeapon を継承し、2 つの武器を実装します。
// - PracticeSword: WeaponName は "鉄の剣"、Damage は 10
// - PracticeBow:   WeaponName は "木の弓"、Damage は 7
// 抽象メンバーを override すれば、基底クラスの Describe() がそのまま動きます。
public class PracticeSword : PracticeWeapon
{
    public override string WeaponName => ""; // TODO
    public override int Damage => 0; // TODO
}

public class PracticeBow : PracticeWeapon
{
    public override string WeaponName => ""; // TODO
    public override int Damage => 0; // TODO
}

// ===== 練習6（第6節: インターフェースの実装） =====
// 1 回でも有効な攻撃（damage > 0）を受けたら壊れるタルです。
// Enemy を継承せず、IDamageable を実装します。
// - 作った直後の IsDead は false です
// - TakeDamage(damage): damage > 0 なら壊れて IsDead が true になります。damage <= 0 なら何もしません
public class PracticeBarrel : IDamageable
{
    public bool IsDead { get; private set; }

    public void TakeDamage(int damage)
    {
        // TODO
    }
}

// ===== 練習2・練習3（予想）・練習5・練習6 のメソッドと予想問題 =====
public static class Practice
{
    // ----- 練習2（第2節: 基底クラス型の変数とコンパイル時の型） -----
    // 次の (a)〜(c) のコードがコンパイルできるかどうかを考え、"可" または "不可" を入れてください。

    // (a) Enemy e = new Golem();
    public const string P2a = ""; // TODO

    // (b) Enemy e = new Golem();
    //     Golem g = e;
    public const string P2b = ""; // TODO

    // (c) Enemy e = new PracticeSlime();
    //     e.Heal(5);
    public const string P2c = ""; // TODO

    // (d) 種類の異なる敵が入った List<Enemy> の中で、生きている（IsDead が false の）敵の数を返します。
    // enemies が null のときは 0 を返し、null の要素は数えません。
    public static int CountAliveEnemies(List<Enemy> enemies)
    {
        return 0; // TODO
    }

    // ----- 練習3（第3節: override と new 隠ぺいの予想） -----
    // Golem・Mimic・Ghost は Types.cs に定義されています。実行結果を予想してください。

    // (a)
    //   Enemy e = new Golem();
    //   e.TakeDamage(10);
    //   → e.Hp はいくつになりますか
    public const int P3a = 0; // TODO

    // (b)
    //   Enemy m = new Mimic();
    //   → m.Describe() は何を返しますか
    public const string P3b = ""; // TODO

    // (c) Ghost.Describe には override ではなく new が付いています（Types.cs）
    //   Enemy x = new Ghost();
    //   → x.Describe() は何を返しますか（空白や記号も含めてそのまま書いてください）
    public const string P3c = ""; // TODO

    // ----- 練習5（第5節: is / as による実行時の型検査） -----

    // (a) enemies の中で、実行時の型が Golem である要素の数を返します。
    // enemies が null のときは 0 を返します。null の要素は数えません。
    // ヒント: if (e is Golem) を使います。
    public static int CountGolems(List<Enemy> enemies)
    {
        return 0; // TODO
    }

    // (b) enemy が TreasureEnemy であればその Gold を返し、そうでなければ（null や他の敵なら）0 を返します。
    // ヒント: if (enemy is TreasureEnemy t) { return t.Gold; } の宣言パターンを使います。
    public static int GetGoldOrZero(Enemy enemy)
    {
        return 0; // TODO
    }

    // ----- 練習6（第6節: インターフェース型での統一処理） -----

    // targets（敵やタルが混在した List<IDamageable>）に含まれる null でないすべての要素に対して
    // TakeDamage(damage) を呼び出します。targets が null のときは何もしません。
    public static void HitAllOnce(List<IDamageable> targets, int damage)
    {
        // TODO
    }
}
