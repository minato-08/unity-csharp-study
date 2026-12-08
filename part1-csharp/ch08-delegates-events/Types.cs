// 第8章の練習問題・演習で使う型です。このファイルは書き換えません。
// 問題を解くときに、ここに書いてあるクラスや enum の中身を読んで使ってください。

// 敵です（練習1・4、演習1・2・3 で使います）。第6章の Enemy を、この章で使う部分だけにしたものです。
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

// ボス戦のフェーズです（演習9 で使います。第7章の enum の復習です）。
public enum BossPhase
{
    Normal,     // 通常フェーズ
    Enraged,    // 怒りフェーズ（HP が半分以下になった）
    Defeated,   // 撃破済み
}
