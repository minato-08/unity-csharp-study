// 第5章の演習で使う型です。このファイルは書き換えません。
// 演習を解くときに、ここに書いてあるクラスと struct の中身を読んで使ってください。

// 敵を表すクラスです。class なので参照型です。
public class Enemy
{
    public string Name;
    public int MaxHp;
    public int Hp;

    public Enemy(string name, int maxHp)
    {
        Name = name;
        MaxHp = maxHp;
        Hp = maxHp;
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

// 2次元の位置を表す struct です。struct なので値型です。
// Unity の Vector2 と同じ形にしてあります（Unity の Vector2 はフィールド名が小文字の x, y です）。
public struct Vec2
{
    public float X;
    public float Y;

    public Vec2(float x, float y)
    {
        X = x;
        Y = y;
    }

    // 採点結果に "(3, 4)" の形で表示するためのメソッドです。override は第6章で扱います。
    public override string ToString()
    {
        return $"({X}, {Y})";
    }
}

// 位置を持つクラスです。Unity の Transform を簡単にしたものです。
// Position はフィールドではなくプロパティである点に注意してください（README 第4節）。
public class Transform2D
{
    public Vec2 Position { get; set; }
}
