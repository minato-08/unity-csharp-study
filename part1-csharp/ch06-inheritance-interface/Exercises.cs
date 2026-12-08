// 第6章 章末の総合演習
//
// 基礎（★☆☆: 演習1〜3）・標準（★★☆: 演習4〜7）・応用・設計（★★★: 演習8〜9）の3段階で構成されています。
// 書き終えたら、このフォルダで次のように実行して採点します。
//   dotnet run -- ex1   （演習1だけを採点）
//   dotnet run -- ex    （総合演習すべてを採点）
//   dotnet run          （練習問題＋総合演習のすべてを採点）
//
// Types.cs の IDamageable・ITickable・Enemy・Golem・Mimic・Ghost は書き換えずに使ってください。
// クラス宣言の行（「public class Bat : Enemy」など）と、メソッド・プロパティの名前・引数・戻り値の型は変えないでください。
// クラスに必要なフィールドや private メソッドを追加するのは自由です。
// 「return 0; // TODO」や「=> 0; // TODO」のような行は仮の実装です。消して書き直してください。
// LINQ や Math.Max / Math.Min などの未習のメソッドは使わず、if とループで書いてください。
// override したメソッド内で基底クラスの処理を呼ぶときは、必ず「base.」を付けてください（付け忘れると無限再帰になります）。

using System;
using System.Collections.Generic;

public static class Exercises
{
    // ===== 演習4（★★☆）: 敵全体の攻撃力の合計（ポリモーフィズム＋null ガード） =====
    // enemies の中で、倒れていない（IsDead が false の）敵の AttackPower を合計して返します。
    // - enemies が null のときは 0 を返します
    // - null の要素と、倒れている敵は数えません
    // - 敵の種類ごとに if で分岐する必要はありません。e.AttackPower を読むだけで実行時の型の値が返ります
    // 例: [Enemy("スライム", 30), Golem, null, Mimic, 倒れた敵] → 5 + 12 + 15 = 32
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

    // ===== 演習5（★★☆）: 怒り状態のボスを数える（is 宣言パターン＋null ガード） =====
    // enemies の中で、実行時の型が Boss（演習3）であり、かつ「倒れておらず（!IsDead）」「怒り状態（IsEnraged）」の敵の数を返します。
    // - enemies が null のときは 0 を返します
    // - null の要素や Boss 以外の敵は数えません
    // ヒント: foreach の中で if (e is Boss boss && !boss.IsDead && boss.IsEnraged) のように書けます。
    // 演習3（Boss）が未完成だと正しく判定できないため、演習3を先に解いてください。
    public static int CountEnragedBosses(List<Enemy> enemies)
    {
        return 0; // TODO
    }

    // ===== 演習7（★★☆）: 爆弾の範囲攻撃（インターフェース型での一括処理） =====
    // 範囲内にある対象（targets）すべてに damage のダメージを与えます。
    // targets には、敵（Enemy とその派生クラス）と木箱（演習6の Crate）が混ざって入っています。
    // - targets が null、または damage が 0 以下のときは何もしないで 0 を返します
    // - null の要素と、すでに倒れている・壊れている（IsDead が true の）対象にはダメージを与えません
    // - 戻り値は「この攻撃で新しく倒れた・壊れた対象の数」です（攻撃前から倒れていたものは数えません）
    // ヒント: 攻撃前に !t.IsDead を確かめてから t.TakeDamage(damage) を呼び、その直後に t.IsDead になっていたらカウントします。
    // 例: damage 30 で [スライム Hp 30, 木箱 耐久 1, null, ゴーレム Hp 60, 倒れた敵] → スライムと木箱の 2
    // 演習6（Crate）を先に解いてから取り組んでください。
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

// ===== 演習1（★☆☆）: コウモリのクラス（継承と : base） =====
// 名前が "コウモリ"、最大 HP が 12 の敵です。new Bat() で作れるようにします。
// TakeDamage・IsDead・AttackPower・Describe は Enemy の実装をそのまま引き継ぎます。
// 例: new Bat() → Name は "コウモリ"、MaxHp は 12、Hp は 12。TakeDamage(5) のあと Hp は 7
public class Bat : Enemy
{
    public Bat() : base("コウモリ", 12) // TODO: base に渡す引数を書き換えてください
    {
    }
}

// ===== 演習2（★☆☆）: 鎧を着た敵（TakeDamage の override と base） =====
// Armor（防御力）のぶんだけ、受けるダメージが減る敵です。
// 次の手順で TakeDamage を実装します。
// 1. damage が 0 以下なら何もしません（return; で抜けます）
// 2. int reduced = damage - Armor; を計算し、1 未満なら reduced = 1; にします（最低 1 ダメージ）
// 3. base.TakeDamage(reduced); を呼んで HP の減算と下限クランプを Enemy に任せます
// 例: Armor 3 の敵に TakeDamage(10) → 7 減る    TakeDamage(2) → 1 減る    TakeDamage(0) → 減らない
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

// ===== 演習3（★☆☆）: 怒るボス（プロパティの override） =====
// Hp が MaxHp の半分以下（Hp <= MaxHp / 2）になると怒り状態になり、攻撃力が上がるボスです。
// - IsEnraged: Hp が MaxHp / 2 以下なら true、そうでなければ false
// - AttackPower: 通常は 20、怒り状態なら 40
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

// ===== 演習6（★★☆）: 壊せる木箱（インターフェースの実装） =====
// 敵ではないけれど、攻撃を受けると壊れる木箱です。Enemy を継承せず、IDamageable を実装します。
// - コンストラクタで Durability（あと何回攻撃を受けたら壊れるか）を受け取ります（0 未満なら 0 にします）
// - TakeDamage(damage): damage が 0 以下なら何もしません。
//   それ以外は、damage の大きさに関係なく Durability を 1 減らします（0 より下にはしません）
// - IsDead: Durability が 0 以下なら true を返します
// 例: new Crate(2) → TakeDamage(100) で Durability は 1・IsDead は false
//     もう一度 TakeDamage(1) で Durability は 0・IsDead は true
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

// ===== 演習8（★★★）: 盾を持った敵（初期状態と override の設計） =====
// 最初の1回の有効な攻撃を盾で防ぐ敵です。
// ゲーム内での動作仕様は README の「演習8の動作仕様」に表があります。先に読んでください。
// - 生成直後は盾を持っています（HasShield が true になるようコンストラクタで初期化します）
// - TakeDamage(damage):
//   1. damage が 0 以下なら何もしません（盾も壊れません）
//   2. HasShield が true なら HasShield を false にして、Hp を減らさずに戻ります
//   3. HasShield が false なら base.TakeDamage(damage) を呼びます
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

// ===== 演習9（★★★）: 自然に回復するトロール（継承＋複数インターフェース） =====
// 時間が経つと HP が自動回復する敵です。Enemy（IDamageable を実装）を継承し、さらに ITickable を実装します。
// ゲーム内での動作仕様は README の「演習9の動作仕様」に表があります。先に読んでください。
// - new Troll() で名前 "トロール"、最大 HP 40 の敵として作られます（コンストラクタは記入済みです）
// - 蓄積時間を覚えておく private float フィールドをこのクラスに追加してください
// - Tick(deltaTime):
//   1. 倒れている（IsDead）とき、または deltaTime <= 0f のときは何もしません
//   2. 蓄積時間に deltaTime を足し、1f 以上たまっている間は蓄積時間から 1f を引いて Hp を 1 増やします
//      （while を使う場合は必ずループ内で蓄積時間を 1f 減らしてください）
//   3. Hp が MaxHp を超えないように収めます（満タンのときはそれ以上増えません）
// - TakeDamage(damage):
//   1. damage が 0 以下なら何もしません（蓄積時間もそのまま）
//   2. damage が 1 以上なら蓄積時間を 0f に戻し、base.TakeDamage(damage) を呼びます
public class Troll : Enemy, ITickable
{
    // TODO: 蓄積時間を保持する private float フィールドを追加してください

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
