// 第8章の演習で使う型です。このファイルは書き換えません。
// 演習を解くときに、ここに書いてあるクラスの中身を読んで使ってください。

// 敵です（演習1・2・3 で使います）。第6章の Enemy を、この章で使う部分だけにしたものです。
public class Enemy
{
    public string Name { get; }
    public int MaxHp { get; }
    public int Hp { get; private set; }
    public int AttackPower { get; }

    public Enemy(string name, int maxHp, int attackPower)
    {
        Name = name;
        MaxHp = maxHp;
        Hp = maxHp;
        AttackPower = attackPower;
    }

    // damage が 0 以下なら何もしません。Hp は 0 より下になりません。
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

    public bool IsDead => Hp <= 0;
}
