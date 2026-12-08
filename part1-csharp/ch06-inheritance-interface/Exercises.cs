// 第6章 演習
//
// この章で書き換えるのは、このファイルだけです。Types.cs には、演習で使う IDamageable・ITickable・Enemy・Golem・Mimic・Ghost が書いてあります。
// Types.cs は書き換えずに、中身を読んで使ってください。
// 各メソッドの「TODO」と書かれた部分を消して、正しい処理を書いてください。
// 書き終えたら、このフォルダで `dotnet run` を実行すると採点されます。
//
// 演習1・5・7 は、下の Exercises クラスの中にあります。それ以外の演習は、Exercises クラスより下に、演習ごとのクラスとして並んでいます。
// この章では、クラスのメンバー（コンストラクタ、override するメソッドやプロパティ）も自分で書きます。
// ただし、クラスの宣言の行（「public class Bat : Enemy」など）と、メソッドやプロパティの名前・引数・戻り値の型は変えないでください。採点プログラムがその形を使っています。
// クラスにフィールドやメソッドを自分で足すのは構いません。
//
// 「return 0; // TODO」や「=> 0; // TODO」のような行は、ビルドを通すために置いてある仮の答えです。消して書き直して構いません。
// 演習では、README に出てこない便利なメソッド（Math.Max、Math.Min、LINQ の Where や Sum など）は使わず、if とループで書いてください。
// 1つでもコンパイルエラーがあると、全部の演習が採点されません。エラーが出たら、まずエラーの行番号を見て直してください。
// override したメソッドの中で基底クラスの処理を呼ぶときは、必ず「base.」を付けてください。付け忘れると無限再帰（メソッドが自分自身を終わりなく呼び続けること）になり、「Stack overflow.」と表示されて採点が途中で止まります。
// 演習9で while を使う場合、ループの中で条件に使う値を変え忘れると、ループが終わらず採点も止まります。そのときはターミナルで Ctrl+C を押して止めてください。

using System;
using System.Collections.Generic;

public static class Exercises
{
    // ===== 演習1: 実行結果を予想する =====
    // 次の (a)〜(g) のコードを実行したとき、最後に聞いている値を予想して、定数を書き換えてください。
    // Golem・Mimic・Ghost の中身は Types.cs にあります。コードを実際に実行せず、README の第2節・第3節を見ながら考えてください。
    // 文字列の答えは、"" の中に、返される文字列をそのまま書いてください（空白や記号も含めて同じにします）。

    // (a)
    //   Golem g = new Golem();
    //   g.TakeDamage(15);
    //   → g.Hp はいくつですか
    public const int Ex1a = 53; // TODO

    // (b)
    //   Enemy e = new Golem();
    //   e.TakeDamage(15);
    //   → e.Hp はいくつですか
    public const int Ex1b = 53; // TODO

    // (c)
    //   Enemy m = new Mimic();
    //   → m.Describe() は何を返しますか
    public const string Ex1c = "宝箱"; // TODO

    // (d)
    //   Enemy x = new Ghost();
    //   → x.Describe() は何を返しますか
    public const string Ex1d = "ゴースト HP 20/20"; // TODO

    // (e)
    //   Ghost y = new Ghost();
    //   → y.Describe() は何を返しますか
    public const string Ex1e = "（何も見えない）"; // TODO

    // (f)（第5章の復習）
    //   static void Swap(Enemy e) { e = new Mimic(); }
    //
    //   Enemy s = new Golem();
    //   Swap(s);
    //   → s.Describe() は何を返しますか
    public const string Ex1f = "ゴーレム HP 60/60"; // TODO

    // (g)
    //   List<Enemy> list = new List<Enemy> { new Golem(), new Mimic(), new Ghost() };
    //   foreach (Enemy e in list)
    //   {
    //       e.TakeDamage(10);
    //   }
    //   → 3体の Hp の合計はいくつですか
    public const int Ex1g = 55 + 30 + 10; // TODO

    // ===== 演習5: 敵全体の攻撃力の合計（ポリモーフィズム） =====
    // enemies の中で、倒れていない敵の AttackPower を合計して返します。
    // null の要素と、倒れている（IsDead が true の）敵は数えません。enemies そのものが null なら 0 を返します。
    // 敵の種類ごとに if で分ける必要はありません。どう書けば種類ごとの攻撃力が使われるかは、README 第3節を見てください。
    // 例: [Enemy("スライム", 30), Golem, null, Mimic, 倒れた Enemy] → 5 + 12 + 15 = 32
    //     [] → 0    null → 0
    public static int TotalAttack(List<Enemy> enemies)
    {
        if (enemies == null)
        {
            return 0;
        }

        int totalAttack = 0;

        foreach (Enemy e in enemies)
        {
            if (e == null || e.IsDead)
            {
                continue;
            }

            totalAttack += e.AttackPower;
        }

        return totalAttack;
    }

    // ===== 演習7: 範囲攻撃（インターフェースの型で List を扱う） =====
    // 爆弾が爆発して、範囲内にあるもの（targets）すべてに damage のダメージを与えます。
    // targets には、敵（Enemy と、Enemy を継承したクラス）と木箱（演習6の Crate）が混ざって入っています。
    // - targets そのものが null なら、何もせずに 0 を返します
    // - null の要素と、すでに倒れている・壊れている（IsDead が true の）ものには、ダメージを与えません
    // - 戻り値は、「この攻撃で新しく倒れた・壊れたものの数」です。攻撃する前から倒れていたものは数えません
    // 例: damage 30 で [スライム Hp 30, 木箱 耐久 1, null, ゴーレム Hp 60, 倒れた敵] → スライムと木箱が倒れるので 2
    //     （ゴーレムはダメージが半分になるので 15 だけ減り、Hp 45 で残ります）
    // 木箱が壊れたかどうか（IsDead）は、演習6で書く Crate の TakeDamage と IsDead で決まります。
    // HitAll の中で木箱だけを別に扱う必要はありません。Crate が未完成だと木箱の結果が正しくならないので、演習6を先に解いてください。
    public static int HitAll(List<IDamageable> targets, int damage)
    {
        if (targets == null)
        {
            return 0;
        }

        int killCount = 0;
        foreach (IDamageable t in targets)
        {
            if (t == null || t.IsDead)
            {
                continue;
            }

            t.TakeDamage(damage);
            if (t.IsDead)
            {
                killCount++;
            }
        }
        return killCount;
    }
}

// ===== 演習2: コウモリのクラスを作る（コンストラクタと : base） =====
// 名前が "コウモリ"、最大 HP が 12 の敵です。new Bat() で作れるようにします。
// それ以外の動き（TakeDamage、IsDead、AttackPower、Describe）は、Enemy のものをそのまま使います。
// 例: new Bat() → Name は "コウモリ"、MaxHp は 12、Hp は 12。TakeDamage(5) のあと Hp は 7
public class Bat : Enemy
{
    public Bat() : base("コウモリ", 12) // TODO: base に渡す引数を書き換えてください
    {
    }
}

// ===== 演習3: 鎧を着た敵（override と base） =====
// Armor（防御力）のぶんだけ、受けるダメージが減る敵です。
// - damage が 0 以下なら何もしません（Hp は変わりません）
// - それ以外は、damage から Armor を引いた値をダメージにします。ただし、引いた結果が 1 より小さくなるときは 1 にします
//   （防御力が高くても、攻撃が当たれば最低 1 は減る、というゲームでよくある決まりです）
// - Hp を実際に減らす処理と、Hp を 0 より下にしない処理は、自分で書かずに Enemy の TakeDamage（base.TakeDamage）に任せてください
// 例: Armor 3 の敵に TakeDamage(10) → Hp が 7 減る    TakeDamage(2) → 1 減る    TakeDamage(0) → 減らない
public class ArmoredEnemy : Enemy
{
    public int Armor { get; }

    public ArmoredEnemy(string name, int maxHp, int armor) : base(name, maxHp)
    {
        Armor = armor;
    }

    public override void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }
        int reducedDamage = damage - Armor;
        if (reducedDamage < 1)
        {
            reducedDamage = 1;
        }
        base.TakeDamage(reducedDamage);
    }
}

// ===== 演習4: 怒るボス（プロパティの override） =====
// Hp が MaxHp の半分以下になると怒り状態になり、攻撃力が上がるボスです。
// - IsEnraged: Hp が MaxHp の半分以下なら true、そうでなければ false を返します
// - AttackPower: 通常は 20、怒り状態なら 40 を返します
// 例: MaxHp 200 のボス → Hp 200 なら IsEnraged は false・AttackPower は 20
//                         Hp 101 なら false・20    Hp 100 なら true・40
public class Boss : Enemy
{
    public Boss(string name, int maxHp) : base(name, maxHp)
    {
    }

    public bool IsEnraged => 2*Hp <= MaxHp;
    public override int AttackPower => IsEnraged ? 40 : 20; // TODO
}

// ===== 演習6: 壊せる木箱（インターフェースを実装する） =====
// 敵ではないけれど、攻撃すると壊れる木箱です。Enemy を継承せずに、IDamageable を実装します。
// - 作るときに、Durability（あと何回攻撃を受けたら壊れるか）を受け取ります
// - TakeDamage(damage): damage が 0 以下なら何もしません。それ以外は、damage の大きさに関係なく Durability を 1 減らします。
//   Durability は 0 より下にしません
// - IsDead: Durability が 0 以下なら true を返します（壊れていることを表します）
// 例: new Crate(2) → TakeDamage(100) で Durability は 1、IsDead は false
//     もう一度 TakeDamage(1) で Durability は 0、IsDead は true
public class Crate : IDamageable
{
    public int Durability { get; private set; }

    public Crate(int durability)
    {
        Durability = durability;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }
        Durability--;
        if (Durability < 0)
        {
            Durability = 0;
        }
    }

    public bool IsDead => Durability <= 0; // TODO
}

// ===== 演習8: 盾を持った敵（初期状態を自分で決める） =====
// 最初の1回の攻撃を盾で防ぐ敵です。
// ゲームの中でどう動くべきかは、README の「演習8 で作るものが、ゲームの中でどう動くか」に表があります。先に読んでください。
// - 作った直後は、盾を持っています（HasShield が true）
// - TakeDamage(damage): damage が 0 以下なら何もしません（盾も壊れません）
//   盾を持っているときは、盾が壊れて HasShield が false になります。このとき Hp は減りません
//   盾を持っていないときは、Enemy と同じように Hp が減ります
public class ShieldEnemy : Enemy
{
    public bool HasShield { get; private set; }

    public ShieldEnemy(string name, int maxHp) : base(name, maxHp)
    {
        HasShield = true;
    }

    public override void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }
        if (HasShield)
        {
            HasShield = false;
            return;
        }
        base.TakeDamage(damage);
        
    }
}

// ===== 演習9: 自然に回復するトロール（継承とインターフェースを両方使う） =====
// 時間が経つと Hp が回復する敵です。Enemy を継承し、ITickable を実装します。
// ゲームの中でどう動くべきかは、README の「演習9 で作るものが、ゲームの中でどう動くか」に表があります。先に読んでください。
// - new Troll() で、名前 "トロール"、最大 HP 40 の敵として作られます（コンストラクタは書いてあります）
// - Tick(deltaTime): 倒れているときは何もしません。
//   倒れていなければ、渡された時間をためていき、ちょうど 1 秒たまるごとに Hp を 1 回復します。1 秒に満たない端数は、次の Tick に持ち越します
//   Hp は MaxHp より大きくしません
//   deltaTime には、0 より大きい値が渡されるものとします
// - TakeDamage(damage): Enemy と同じように Hp を減らします。
//   さらに、damage が 1 以上なら、それまでにためていた時間を 0 に戻します（攻撃を受けると、回復がやり直しになります）
//   damage が 0 以下なら何もしません（ためていた時間もそのままです）
// 必要なフィールドは、自分でこのクラスに足してください。
public class Troll : Enemy, ITickable
{
    private float ElapsedTime;
    public Troll() : base("トロール", 40)
    {
    }

    public override void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }
        ElapsedTime = 0;
        base.TakeDamage(damage);
    }

    public void Tick(float deltaTime)
    {
        if (IsDead)
        {
            return;
        }

        ElapsedTime += deltaTime;
        int healAmount = (int)ElapsedTime;
        Hp += healAmount;
        if (Hp > MaxHp)
        {
            Hp = MaxHp;
        }
        ElapsedTime -= healAmount;
    }
}
