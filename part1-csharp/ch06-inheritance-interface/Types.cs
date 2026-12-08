// 第6章の演習で使う型です。このファイルは書き換えません。
// 演習を解くときに、ここに書いてあるインターフェースとクラスの中身を読んで使ってください。

// ダメージを受けられるものが必ず持つメンバーを決めたインターフェースです（README 第6節）。
public interface IDamageable
{
    void TakeDamage(int damage);
    bool IsDead { get; }
}

// 時間の経過に合わせて処理を進めるものが持つメンバーを決めたインターフェースです（演習9で使います）。
// Unity の Update のように、前回呼ばれてから経った時間（秒）を deltaTime に渡して、繰り返し呼ぶことを想定しています。
public interface ITickable
{
    void Tick(float deltaTime);
}

// すべての敵の基底クラスです。IDamageable を実装しています。
public class Enemy : IDamageable
{
    public string Name { get; }
    public int MaxHp { get; }

    // クラスの外からは読むことだけができます。書き換えられるのは、Enemy と、Enemy を継承したクラスの中だけです（README 第1節の protected）。
    public int Hp { get; protected set; }

    public Enemy(string name, int maxHp)
    {
        Name = name;
        MaxHp = maxHp;
        Hp = maxHp;
    }

    // damage が 0 以下なら何もしません。Hp は 0 より下になりません。
    // virtual が付いているので、継承したクラスで override して動きを変えられます（README 第3節）。
    public virtual void TakeDamage(int damage)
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

    public bool IsDead => Hp <= 0;

    // 敵の攻撃力です。継承したクラスで override して変えられます。
    public virtual int AttackPower => 5;

    // 敵の説明文です。継承したクラスで override して変えられます。
    public virtual string Describe()
    {
        return $"{Name} HP {Hp}/{MaxHp}";
    }
}

// ===== 演習1・演習5・演習7 で使う敵 =====

// ゴーレム: 体が硬いので、受けるダメージが半分（端数は切り捨て）になります。攻撃力は 12 です。
public class Golem : Enemy
{
    public Golem() : base("ゴーレム", 60)
    {
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage / 2);
    }

    public override int AttackPower => 12;
}

// ミミック: 宝箱のふりをしている敵です。説明文が「宝箱」になります。攻撃力は 15 です。
public class Mimic : Enemy
{
    public Mimic() : base("ミミック", 40)
    {
    }

    public override string Describe()
    {
        return "宝箱";
    }

    public override int AttackPower => 15;
}

// ゴースト: 説明文を変えようとしていますが、override ではなく new 修飾子を付けて Describe を書いています（README 第3節）。
public class Ghost : Enemy
{
    public Ghost() : base("ゴースト", 20)
    {
    }

    public new string Describe()
    {
        return "（何も見えない）";
    }
}
