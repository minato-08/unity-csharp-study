# 第6章 継承・ポリモーフィズム・インターフェース

## 目次

- [この章のゴール](#この章のゴール)
- [0. C との違い（先にまとめ）](#0-c-との違い先にまとめ)
- [1. 継承: 共通の部分を基底クラスにまとめる](#1-継承-共通の部分を基底クラスにまとめる)
  - [class Slime : Enemy の書き方](#class-slime--enemy-の書き方)
  - [コンストラクタと : base(...)](#コンストラクタと--base)
  - [protected: 派生クラスの中からだけ使える](#protected-派生クラスの中からだけ使える)
- [2. 基底クラスの型の変数に、派生クラスのオブジェクトを入れる](#2-基底クラスの型の変数に派生クラスのオブジェクトを入れる)
  - [変数の型で、書けるメンバーが決まる](#変数の型で書けるメンバーが決まる)
  - [種類の違う敵を1つの List に入れる](#種類の違う敵を1つの-list-に入れる)
- [3. virtual と override: 実行時の型でメソッドが選ばれる](#3-virtual-と-override-実行時の型でメソッドが選ばれる)
  - [base で、基底クラスの処理を呼ぶ](#base-で基底クラスの処理を呼ぶ)
  - [プロパティも override できる](#プロパティも-override-できる)
  - [override を書き忘れたとき（CS0114 の警告）](#override-を書き忘れたときcs0114-の警告)
  - [すべてのクラスは object を継承している: ToString](#すべてのクラスは-object-を継承している-tostring)
- [4. abstract: それだけでは作れない基底クラス](#4-abstract-それだけでは作れない基底クラス)
- [5. is で、実行時の型を検査する](#5-is-で実行時の型を検査する)
  - [is を並べる前に、override で書けないかを考える](#is-を並べる前にoverride-で書けないかを考える)
- [6. インターフェース: 実装するクラスが持つメンバーを決める型](#6-インターフェース-実装するクラスが持つメンバーを決める型)
  - [継承だけでは足りない場面](#継承だけでは足りない場面)
  - [インターフェースの書き方](#インターフェースの書き方)
  - [インターフェースを実装する](#インターフェースを実装する)
  - [インターフェースの型で扱う](#インターフェースの型で扱う)
  - [継承とインターフェースを同時に使う](#継承とインターフェースを同時に使う)
  - [基底クラスとインターフェースの使い分け](#基底クラスとインターフェースの使い分け)
- [7. Unity ではこう見える](#7-unity-ではこう見える)
  - [: MonoBehaviour は継承](#-monobehaviour-は継承)
  - [Start や Update は override ではない](#start-や-update-は-override-ではない)
  - [敵の基底クラスと Start](#敵の基底クラスと-start)
  - [インターフェースで、当たった相手を調べる](#インターフェースで当たった相手を調べる)
- [8. 演習](#8-演習)
  - [演習3 を書く前に（第4章の復習）](#演習3-を書く前に第4章の復習)
  - [演習7 を書く前に](#演習7-を書く前に)
  - [演習8 で作るものが、ゲームの中でどう動くか](#演習8-で作るものがゲームの中でどう動くか)
  - [演習8 を書く前に（第4章の復習: 初期状態）](#演習8-を書く前に第4章の復習-初期状態)
  - [演習9 で作るものが、ゲームの中でどう動くか](#演習9-で作るものがゲームの中でどう動くか)
- [9. よくあるエラー](#9-よくあるエラー)
- [10. 確認クイズ](#10-確認クイズ)
- [まとめ](#まとめ)

## この章のゴール

この章を終えたとき、次のことができるようになっていることを目指します。

- `class Golem : Enemy` と書いたときに、Golem が Enemy から何を受け継いでいて、何を自分で足しているのかを説明できる
- `Enemy e = new Golem();` のように、基底クラスの型の変数に派生クラスのオブジェクトを入れたとき、メソッドを呼ぶとどのクラスの処理が実行されるかを予想できる
- `virtual` と `override` を使って敵の種類ごとに TakeDamage の動きを変え、`base` で元の処理を呼び出せる
- `override` を書き忘れたときに出る警告 CS0114 を見て、それがどんな不具合につながるかを説明できる
- インターフェースを使って、敵と木箱のように継承の関係がないものを「ダメージを受けられるもの」として1つの List で扱える
- Unity の `: MonoBehaviour` が継承であることを理解し、インターフェースを使って当たった相手を調べるコードを読める

ゲームには、スライム、ゴーレム、ボスのように種類の違う敵がたくさん出てきます。どの敵も名前と HP を持ち、ダメージを受けて倒れるという点は同じです。一方で、ゴーレムは受けるダメージが半分になる、ボスは HP が減ると攻撃力が上がる、といった違いもあります。第4章の書き方だけでこれを作ろうとすると、敵の種類ごとにほとんど同じクラスを書き写すことになります。書き写したクラスは、TakeDamage の不具合を1つ直すときに全部のクラスを直す必要があり、直し忘れたクラスだけが古い動きのまま残ります。第5章の演習8で、同じ判定を2か所に書くと片方だけ直してしまうおそれがある、という話をしました。継承は、この問題をクラス単位で解決する仕組みです。

この章では、共通の部分を1つのクラスにまとめて、違う部分だけを種類ごとに書く方法を学びます。第1章から何度も出てきた `: MonoBehaviour` も、この仕組みを使っています。

---

## 0. C との違い（先にまとめ）

C には継承がありません。C で「種類の違う敵を、同じ Enemy として扱う」ことをしようとすると、次の2つの工夫を自分で書くことになります。

```c
// C
typedef struct Enemy Enemy;
struct Enemy {
    int hp;
    int max_hp;
    void (*take_damage)(Enemy *self, int damage);   // 種類ごとに差し替える関数へのポインタ
};

typedef struct {
    Enemy base;     // 先頭に Enemy の構造体をまるごと入れる
    int armor;
} ArmoredEnemy;

void armored_take_damage(Enemy *self, int damage) {
    ArmoredEnemy *a = (ArmoredEnemy *)self;   // 先頭が Enemy なので、この型変換ができる
    self->hp -= damage - a->armor;
}
```

1つ目の工夫は、ArmoredEnemy の先頭に Enemy の構造体を入れることです。こうすると、`ArmoredEnemy *` を `Enemy *` に型変換しても、hp や max_hp を同じ位置から読めます。2つ目の工夫は、種類ごとに違う処理を関数ポインタにしておくことです。ArmoredEnemy を作るときに `take_damage` に `armored_take_damage` を入れておけば、`e->take_damage(e, 10)` と書いたときに、e が指している敵の種類に合った関数が呼ばれます。

C# では、この2つをどちらも言語が用意しています。

| やりたいこと | C | C# |
|---|---|---|
| 共通のフィールドを持たせる | 構造体の先頭に、基になる構造体を入れます | `class ArmoredEnemy : Enemy` と書くと、Enemy のフィールド・プロパティ・メソッドがすべて ArmoredEnemy にも入ります |
| 種類の違う敵を Enemy として扱う | `(Enemy *)&armored` のように、自分で型変換を書きます | `Enemy e = armored;` と代入するだけです。派生クラスから基底クラスへの変換は **暗黙的な参照変換** として自動で行われ、間違った型に変換される心配もありません |
| 種類ごとに処理を変える | 関数ポインタを用意し、作るたびに正しい関数を入れます。入れ忘れると、違う関数が呼ばれるか、NULL を呼んで落ちます | 基になるクラスのメソッドに `virtual`、種類ごとのクラスのメソッドに `override` を付けます。どの関数を呼ぶかの表（**仮想メソッドテーブル**、vtable と呼ばれます）はコンパイラと実行環境が作るので、入れ忘れは起きません |
| 種類ごとの処理の中から、元の処理を呼ぶ | 元の関数を名前で呼びます | `base.TakeDamage(damage)` と書きます |
| 「この関数を持っていること」だけを決める | 関数ポインタだけを並べた構造体を決めます | `interface` を書きます（第6節） |

C で関数ポインタを使って書いていたことを、C# では `virtual` と `override` で書く、と考えると、この章の大部分はそのまま理解できます。

---

## 1. 継承: 共通の部分を基底クラスにまとめる

**継承** は、あるクラスのメンバーをすべて引き継いだ新しいクラスを作る仕組みです。引き継がれる元のクラスを **基底クラス**、引き継いで作った新しいクラスを **派生クラス** と呼びます。AI のコードの説明では、基底クラスを「親クラス」、派生クラスを「子クラス」と書くこともあります。

### class Slime : Enemy の書き方

この章の Types.cs には、すべての敵の基底クラスとして `Enemy` が書いてあります。第5章の Enemy とほぼ同じで、Name・MaxHp・Hp・TakeDamage・IsDead を持っています。この Enemy を継承して、スライムのクラスを作ります。

```csharp
public class Slime : Enemy
{
    public Slime() : base("スライム", 30)
    {
    }

    public bool CanSplit => Hp >= 10;
}
```

| 行 | 意味 |
|---|---|
| `public class Slime : Enemy` | Slime クラスを定義します。`: Enemy` は「Enemy を継承する」という指定です。これにより、Enemy の Name・MaxHp・Hp・TakeDamage・IsDead などが、Slime にもそのまま入ります |
| `public Slime() : base("スライム", 30)` | Slime のコンストラクタです。`: base(...)` は、基底クラス（Enemy）のコンストラクタを、この引数で先に呼ぶという指定です。詳しくは次の小節で説明します |
| `public bool CanSplit => Hp >= 10;` | Slime だけが持つプロパティを足しています。分裂できるかどうかを、Hp が 10 以上かどうかで返します。Hp は Slime の中に書いていませんが、Enemy から引き継いでいるので使えます |

このクラスは、次のように使えます。

```csharp
Slime s = new Slime();
s.TakeDamage(25);
Console.WriteLine($"{s.Name} {s.Hp} {s.CanSplit}");   // スライム 5 False
```

`s.TakeDamage(25)` は、Slime の中には書かれていないメソッドです。Slime が Enemy を継承しているので、Enemy に書かれた TakeDamage が実行されます。もし TakeDamage の不具合を直すことになっても、直すのは Enemy の1か所だけで、Slime を含むすべての派生クラスに直した内容が反映されます。

C# のクラスが継承できる基底クラスは、1つだけです。`class A : B, C` のように2つのクラスを継承することはできません（第6節のインターフェースは別で、いくつでも付けられます）。

### コンストラクタと : base(...)

コンストラクタは、ほかのメンバーと違い、派生クラスに引き継がれません。そのため、派生クラスには自分のコンストラクタを書きます。

Enemy のコンストラクタは `Enemy(string name, int maxHp)` の1つだけで、名前と最大 HP を必ず受け取ります。Slime のオブジェクトの中にも Enemy の Name・MaxHp・Hp が入っているので、Slime を作るときにも、Enemy のコンストラクタを呼んでこれらに値を入れる必要があります。`: base("スライム", 30)` は、そのための書き方です。

```csharp
Slime s = new Slime();
```

この1行を実行すると、次の順番で処理が進みます。

| 順番 | 実行されるもの | 起きること |
|---|---|---|
| 1 | `: base("スライム", 30)` | Enemy のコンストラクタが、name = "スライム"、maxHp = 30 で実行されます。Name・MaxHp・Hp に値が入ります |
| 2 | Slime のコンストラクタの `{ }` の中 | Slime の初期化を書いていればここで実行されます。この例では空なので、何も実行されません |

基底クラスのコンストラクタが先に実行されるので、派生クラスのコンストラクタの中では、Name や Hp にもう値が入っています。

`: base(...)` を書き忘れると、C# は引数なしの `Enemy()` を呼ぼうとします。Enemy には引数なしのコンストラクタがないので、CS7036 エラーになります。

派生クラスのコンストラクタは、基底クラスと違う引数を受け取ってもかまいません。演習3の ArmoredEnemy は、名前・最大 HP・防御力の3つを受け取り、そのうち2つを base に渡しています。

```csharp
public ArmoredEnemy(string name, int maxHp, int armor) : base(name, maxHp)
{
    Armor = armor;
}
```

| 行 | 意味 |
|---|---|
| `public ArmoredEnemy(string name, int maxHp, int armor)` | ArmoredEnemy を作るときは、3つの値を渡します |
| `: base(name, maxHp)` | 受け取った name と maxHp を、Enemy のコンストラクタに渡します |
| `Armor = armor;` | Enemy のコンストラクタが終わったあとで、ArmoredEnemy だけが持つ Armor に値を入れます |

### protected: 派生クラスの中からだけ使える

第4章で、`public` はどこからでも使えて、`private` はそのクラスの中からしか使えないと説明しました。継承を使うときには、もう1つ `protected` という指定を使います。

| 指定 | そのクラスの中 | 派生クラスの中 | それ以外（クラスの外） |
|---|---|---|---|
| `public` | 使えます | 使えます | 使えます |
| `protected` | 使えます | 使えます | 使えません |
| `private` | 使えます | 使えません | 使えません |

Types.cs の Enemy では、Hp を次のように宣言しています。

```csharp
public int Hp { get; protected set; }
```

読むこと（get）はどこからでもできます。書き換えること（set）は、Enemy と、Enemy を継承したクラスの中からだけできます。そのため、Slime に HP を回復するメソッドを足すことはできますが、Slime の外のコードから Hp を書き換えることはできません。

```csharp
public class Slime : Enemy
{
    // （コンストラクタは省略）

    public void Regenerate(int amount)
    {
        Hp += amount;           // OK: 派生クラスの中なので書き換えられる
        if (Hp > MaxHp)
        {
            Hp = MaxHp;
        }
    }
}

Slime s = new Slime();
s.Hp = 99;                      // CS0272: クラスの外からは set を使えない
```

ゲームでは、「HP を変えてよいのは、ダメージや回復を処理する敵自身のコードだけ」と決めておくと、どこかのコードが HP を直接書き換えて計算が合わなくなる、という不具合を防げます。第4章の `{ get; private set; }` と同じ目的ですが、`private set` にすると派生クラスからも書き換えられなくなります。演習9のトロールは自分で HP を回復するので、Enemy の Hp は `protected set` にしてあります。

---

## 2. 基底クラスの型の変数に、派生クラスのオブジェクトを入れる

継承のいちばん大事な性質は、派生クラスのオブジェクトを、基底クラスの型の変数に入れられることです。

```csharp
Enemy e = new Golem();
```

| 部分 | 意味 |
|---|---|
| `new Golem()` | Golem のオブジェクトを作り、その参照を返します。作られたオブジェクトは、最後まで Golem のままです |
| `Enemy e = ...;` | Enemy 型の変数 e に、その参照を入れます。Golem は Enemy を継承しているので、Golem のオブジェクトは Enemy としても扱えます |

第5章で学んだとおり、クラス型の変数に入っているのはオブジェクトの参照です。この代入で、オブジェクトが Enemy に作り変えられることはありません。C で言えば、`ArmoredEnemy` の構造体を `Enemy *` のポインタで指している状態です。ただし C と違い、C# のオブジェクトは、自分がどの型として作られたか（ここでは Golem）という情報を持っています。第3節で説明する override は、この情報を使って動きます。

この章では、2つの「型」を区別して話を進めます。C# の言語仕様では、前者を **コンパイル時の型**（compile-time type）、後者を **実行時の型**（run-time type）と呼びます。

| 呼び方 | 何のことか | `Enemy e = new Golem();` の場合 |
|---|---|---|
| 変数の型（コンパイル時の型） | 変数を宣言したときに書いた型です。コンパイラはこの型を見て、書けるメンバーを決めます | Enemy |
| 実行時の型 | 変数が指しているオブジェクトを `new` で作ったときの型です。オブジェクトの実行時の型が、あとから変わることはありません | Golem |

AI のコードの説明やエラーの解説を検索するときも、「実行時の型」「runtime type」という言葉が使われます。

### 変数の型で、書けるメンバーが決まる

基底クラスの型の変数を通しては、基底クラスにあるメンバーしか使えません。演習4の Boss は、Enemy にはない IsEnraged というプロパティを持っています。

```csharp
Enemy e = new Boss("魔王", 200);
Console.WriteLine(e.Hp);          // OK: Hp は Enemy にある
Console.WriteLine(e.IsEnraged);   // CS1061: Enemy に IsEnraged はない
```

オブジェクトの実行時の型は Boss なので、オブジェクトの中には IsEnraged があります。それでもエラーになるのは、コンパイラが変数の型しか見ないからです。コンパイラが知っているのは「e には Enemy か、Enemy を継承した何かが入っている」ということだけで、それが Boss なのか Slime なのかは、実行するまで分かりません。Slime には IsEnraged がないので、コンパイラは e.IsEnraged を書くことを許しません。

逆向きの代入もできません。

```csharp
Enemy e = new Golem();
Golem g = e;        // CS0266: Enemy を Golem に変換できない
```

e に Golem が入っていることは、人間が読めば分かります。しかしコンパイラには、e に Golem 以外の敵が入っている可能性を否定できないので、エラーにします。e が指しているオブジェクトの実行時の型が Golem かどうかを調べて取り出す方法は、第5節で説明します。

### 種類の違う敵を1つの List に入れる

基底クラスの型の変数に派生クラスのオブジェクトを入れられるので、`List<Enemy>` には、Enemy を継承したどのクラスのオブジェクトも混ぜて入れられます。

```csharp
List<Enemy> enemies = new List<Enemy>();
enemies.Add(new Slime());
enemies.Add(new Golem());
enemies.Add(new Mimic());

foreach (Enemy e in enemies)
{
    e.TakeDamage(10);
}
```

ゲームでは、ステージにいる敵を種類に関係なく1つの List で管理し、毎フレーム全員を動かしたり、範囲攻撃で全員にダメージを与えたりします。この List の要素の型が Slime や Golem に分かれていたら、敵の種類と同じ数だけ List と foreach が必要になります。

---

## 3. virtual と override: 実行時の型でメソッドが選ばれる

ここまでの継承では、派生クラスは基底クラスのメソッドをそのまま使っていました。この節では、派生クラスでメソッドの実装（メソッドの本体に書いた処理）を置き換える方法を説明します。

Types.cs の Enemy と Golem には、次のように書いてあります。

```csharp
public class Enemy : IDamageable
{
    // （ほかのメンバーは省略）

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
}

public class Golem : Enemy
{
    public Golem() : base("ゴーレム", 60)
    {
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage / 2);
    }
}
```

| 行 | 意味 |
|---|---|
| `public virtual void TakeDamage(int damage)` | `virtual` は、「派生クラスがこのメソッドの実装を置き換えてもよい」という指定です。virtual を付けたメソッドを **仮想メソッド** と呼びます。C で言えば、このメソッドを関数ポインタにしておくことに当たります |
| `public override void TakeDamage(int damage)` | `override` は、「基底クラスの virtual なメソッドの実装を、このクラスではこの実装に置き換える」という指定です。名前・引数・戻り値の型は、基底クラスのものと同じにします |
| `base.TakeDamage(damage / 2);` | 基底クラス（Enemy）の TakeDamage を呼びます。ゴーレムは受けたダメージを半分にしてから、Hp を減らす処理を Enemy に任せています |

この2つのクラスを使って、次のコードを実行します。

```csharp
Enemy e = new Golem();
e.TakeDamage(20);
Console.WriteLine(e.Hp);   // 50
```

| 行 | 起きること |
|---|---|
| `Enemy e = new Golem();` | Golem のオブジェクトを作り、その参照を Enemy 型の変数 e に入れます |
| `e.TakeDamage(20);`（コンパイルするとき） | コンパイラは変数の型 Enemy を見て、Enemy に TakeDamage があることを確かめます。TakeDamage は virtual なので、「どの TakeDamage を実行するかは、実行するときにオブジェクトを見て決める」というコードを作ります |
| `e.TakeDamage(20);`（実行するとき） | e が指しているオブジェクトの実行時の型は Golem です。Golem は TakeDamage を override しているので、Golem の TakeDamage が実行されます |
| `base.TakeDamage(damage / 2);` | 20 / 2 = 10 で、Enemy の TakeDamage が呼ばれ、Hp が 60 から 50 に減ります |

まとめると、virtual なメソッドを呼んだときは、変数の型ではなく、オブジェクトの実行時の型に書かれたメソッドが実行されます。同じ `e.TakeDamage(20)` という呼び出しでも、e がスライムを指していればスライムの処理が、ゴーレムを指していればゴーレムの処理が実行されます。この性質を **ポリモーフィズム**（多態性）と呼びます。

ゲームでは、弾が敵に当たったときのコードに `enemy.TakeDamage(damage);` と1行書くだけで、ゴーレムならダメージが半分になり、盾を持った敵なら盾で防ぐ、という違いがそれぞれのクラスの中で処理されます。弾のコードは、当たった敵の種類を知らなくてかまいません。新しい種類の敵を追加するときも、その敵のクラスを1つ書くだけで済み、弾のコードは変える必要がありません。

### base で、基底クラスの処理を呼ぶ

`base.メソッド名(...)` は、基底クラスに書かれたほうのメソッドを呼ぶ書き方です。override したメソッドの中で `TakeDamage(...)` とだけ書くと、自分自身（Golem の TakeDamage）をもう一度呼ぶことになります。メソッドが自分自身を呼ぶことを **再帰呼び出し** と呼び、この場合は終了する条件がないので **無限再帰** になります。無限再帰は、呼び出しのたびに使うスタック領域を使い切るまで続き、スタックオーバーフローでプログラムが止まります（第8節）。基底クラスの処理を呼びたいときは、必ず `base.` を付けます。

Golem の TakeDamage は、Hp を減らす処理を自分で書かずに `base.TakeDamage(...)` に任せています。こうする理由は2つあります。1つ目は、「damage が 0 以下なら何もしない」「Hp を 0 より下にしない」という決まりが Enemy の1か所だけに書かれた状態を保てることです。2つ目は、あとで Enemy の TakeDamage に「ダメージを受けたら効果音を鳴らす」のような処理を足したときに、ゴーレムにも自動で反映されることです。

逆に、override したメソッドで base を呼び忘れると、基底クラスの処理は実行されません。Golem の TakeDamage から `base.TakeDamage(...)` の行を消すと、ゴーレムはどれだけ攻撃しても Hp が減らなくなります。コンパイルエラーにはならないので、テストして初めて気づく不具合です。

### プロパティも override できる

メソッドだけでなく、プロパティにも virtual と override を付けられます。Types.cs では、攻撃力を次のように書いています。

```csharp
// Enemy
public virtual int AttackPower => 5;

// Golem
public override int AttackPower => 12;
```

`Enemy e = new Golem();` のとき、`e.AttackPower` は 12 を返します。メソッドと同じく、オブジェクトの実行時の型のプロパティが使われるからです。演習4では、ボスの AttackPower を override して、HP によって攻撃力が変わるようにします。

### override を書き忘れたとき（CS0114 の警告）

派生クラスで、基底クラスと同じ名前のメンバーを `override` を付けずに書くと、コンパイラは警告 CS0114 を出します。

```csharp
public class Bandit : Enemy
{
    public Bandit() : base("盗賊", 25)
    {
    }

    public int AttackPower => 30;   // 警告 CS0114: override が付いていない
}

Bandit b = new Bandit();
Enemy e = b;
Console.WriteLine(b.AttackPower);   // 30
Console.WriteLine(e.AttackPower);   // 5
```

| 行 | 起きること |
|---|---|
| `public int AttackPower => 30;` | override が付いていないので、Enemy の AttackPower の実装を置き換えたことになりません。代わりに、Bandit の中に「同じ名前の別のプロパティ」が新しくできます。この状態を、派生クラスのメンバーが基底クラスのメンバーを **隠ぺいする**（hide）と言います |
| `b.AttackPower` | b の変数の型は Bandit なので、Bandit に書いた新しい AttackPower が使われ、30 になります |
| `e.AttackPower` | e の変数の型は Enemy です。Enemy の AttackPower は Bandit で override されていないので、Enemy の AttackPower が使われ、5 になります |

同じオブジェクトなのに、どの型の変数を通して読むかで結果が変わってしまいます。ゲームでは、敵は `List<Enemy>` で管理することが多いので、盗賊の攻撃力はほとんどの場面で 5 として扱われます。

CS0114 は **エラーではなく警告** なので、ビルドは成功し、プログラムも動きます。`dotnet run` の出力や Unity のコンソールに黄色い文字で表示されるだけなので、見落としやすい点に注意してください。AI のコードで CS0114 が出ていたら、ほとんどの場合は override の書き忘れです。

基底クラスのメンバーを隠ぺいすることが意図どおりである場合は、メンバーの宣言に `new` を付けると警告が消えます。この `new` を **new 修飾子** と呼びます。Types.cs の Ghost の Describe には、new 修飾子が付いています。new 修飾子を付けても動きは上の Bandit と同じで、変数の型によって呼ばれるメソッドが変わります。演習1の (d) と (e) では、この違いを予想します。new 修飾子は、オブジェクトを作る `new Ghost()` の `new`（new 演算子）とは別の意味なので、混同しないようにしてください。この教材で new 修飾子を使う場面はなく、AI のコードで見かけたら、override のつもりではないかを疑ってください。

### すべてのクラスは object を継承している: ToString

基底クラスを書かずに定義したクラスも、実は `object` というクラスを自動で継承しています。C# のすべての型は、object の派生クラスです。

object には `public virtual string ToString()` というメソッドがあり、オブジェクトを文字列に変換するときに呼ばれます。`Console.WriteLine(enemy)` や `$"{enemy}"` と書いたときも、裏で ToString が呼ばれます。object の ToString はクラス名を返すだけなので、override しないと `Slime` のようにクラス名が表示されます。

```csharp
public class Slime : Enemy
{
    // （コンストラクタは省略）

    public override string ToString()
    {
        return Describe();      // "スライム HP 30/30" のように返す
    }
}
```

第5章の Types.cs で、Vec2 に `public override string ToString()` を書いて "(3, 4)" と表示させていたのは、この仕組みです。Unity の `Debug.Log(enemy)` も ToString を使って表示するので、ToString を override しておくと、デバッグのときにオブジェクトの中身が読みやすくなります。

---

## 4. abstract: それだけでは作れない基底クラス

基底クラスの中には、それだけでオブジェクトを作っても意味がないものがあります。たとえば、剣や弓の基底クラスとして「武器」のクラスを作ったとき、「ただの武器」の攻撃力は決められません。このような基底クラスには `abstract` を付けます。

```csharp
public abstract class Weapon
{
    public abstract int Damage { get; }

    public string Describe()
    {
        return $"攻撃力 {Damage}";
    }
}

public class Sword : Weapon
{
    public override int Damage => 10;
}
```

| 行 | 意味 |
|---|---|
| `public abstract class Weapon` | **抽象クラス** を定義します。抽象クラスは `new Weapon()` でオブジェクトを作れません（CS0144）。派生クラスの基底クラスとして使うためだけのクラスです |
| `public abstract int Damage { get; }` | **抽象メンバー** です。実装を書かず、「派生クラスは必ずこのプロパティを override すること」とだけ決めます。virtual は「変えてもよい」でしたが、abstract は「必ず変えなければならない」という指定です |
| `public string Describe()` | 抽象クラスにも、実装を持つ普通のメソッドを書けます。Damage は派生クラスで決まるので、Sword なら "攻撃力 10" を返します |
| `public override int Damage => 10;` | Sword で Damage の実装を書いています。これを書き忘れると、CS0534 エラーになります |

abstract を使うと、派生クラスで override を書き忘れたときにコンパイルエラーで気づけます。virtual の場合は、書き忘れても基底クラスの処理がそのまま使われるだけで、エラーにはなりません。この章の演習で abstract を自分で書くことはありませんが、AI が作る敵や武器の基底クラスによく使われるので、読めるようにしておいてください。

---

## 5. is で、実行時の型を検査する

第2節で、基底クラスの型の変数からは、派生クラスだけにあるメンバーを使えないと説明しました。どうしても使いたいときは、`is` 演算子でオブジェクトの実行時の型を検査してから使います。

```csharp
foreach (Enemy e in enemies)
{
    if (e is Boss boss)
    {
        Console.WriteLine($"{boss.Name} 怒り: {boss.IsEnraged}");
    }
}
```

| 部分 | 意味 |
|---|---|
| `e is Boss` | e が指しているオブジェクトの実行時の型が Boss か、Boss を継承したクラスなら true、そうでなければ false です。e が null のときも false になります。実行時の型がちょうど Boss であることを調べるのではなく、Boss として扱えるかどうかを調べている点に注意してください |
| `e is Boss boss` | true のときに、同じオブジェクトの参照を Boss 型の新しい変数 boss に入れます。boss は if の `{ }` の中で使えます。このように型と変数名を続けて書く形を **宣言パターン**（declaration pattern）と呼びます |
| `boss.IsEnraged` | boss の変数の型は Boss なので、Boss だけが持つ IsEnraged を使えます |

AI のコードでは、同じことを次の書き方ですることもあります。

| 書き方 | 意味 |
|---|---|
| `Boss boss = e as Boss;` | **as 演算子** です。e の実行時の型が Boss か、Boss を継承したクラスなら、その参照を boss に入れます。違う型なら、boss には null が入ります。使う前に null かどうかを確かめる必要があります |
| `Boss boss = (Boss)e;` | **キャスト** と呼ばれる書き方で、C の型変換と同じ形です。基底クラスから派生クラスへの変換なので、**明示的な参照変換** と呼ばれます。e の実行時の型が Boss か、Boss を継承したクラスでなければ、実行したときに InvalidCastException が出て止まります |

### is を並べる前に、override で書けないかを考える

is は便利ですが、使いすぎると継承の利点がなくなります。次のコードは、敵の攻撃力の合計を is で計算しています。

```csharp
int total = 0;
foreach (Enemy e in enemies)
{
    if (e is Golem)
    {
        total += 12;
    }
    else if (e is Mimic)
    {
        total += 15;
    }
    else
    {
        total += 5;
    }
}
```

このコードは、新しい種類の敵を追加するたびに、else if を1つ足す必要があります。同じような is の並びがゲームのあちこちにあると、どれか1か所で足し忘れたときに、その場所だけ攻撃力が 5 として計算されます。エラーにはならないので、気づきにくい不具合です。

攻撃力のように「敵の種類ごとに値や処理が違う」ものは、基底クラスに virtual のメンバーを用意して、それぞれのクラスで override するほうが安全です。そうすれば、呼ぶ側は `total += e.AttackPower;` と1行書くだけで済み、新しい敵を追加するときに直すのはその敵のクラスだけになります。演習5では、この書き方で攻撃力の合計を計算します。

AI のコードで `is` や `as` の if が何段も並んでいたら、「この処理を基底クラスの virtual メソッドにして、各クラスで override する形に直して」と指示することを検討してください。is が向いているのは、Boss のときだけ HP バーを画面上部に大きく表示する、のように、特定の1種類だけを特別に扱う場面です。

---

## 6. インターフェース: 実装するクラスが持つメンバーを決める型

### 継承だけでは足りない場面

爆弾の範囲攻撃を考えます。爆発に巻き込まれてダメージを受けるのは、敵だけではありません。木箱が壊れたり、ひびの入った壁が崩れたりします。これらをまとめて「ダメージを受けられるもの」として1つの List に入れたいとします。

木箱を `class Crate : Enemy` として作れば、`List<Enemy>` に入れられます。しかしそうすると、木箱が AttackPower や Describe のような、敵にしか意味のないメンバーまで持つことになります。また、C# のクラスは基底クラスを1つしか持てないので、木箱がすでに別のクラス（たとえば「拾えるアイテムを落とすもの」のクラス）を継承していたら、Enemy を継承することはできません。

このような場面で使うのが **インターフェース** です。

### インターフェースの書き方

Types.cs には、次のインターフェースが書いてあります。

```csharp
public interface IDamageable
{
    void TakeDamage(int damage);
    bool IsDead { get; }
}
```

| 行 | 意味 |
|---|---|
| `public interface IDamageable` | IDamageable という名前のインターフェースを定義します。インターフェースの名前は、`I` で始める習慣があります |
| `void TakeDamage(int damage);` | 「TakeDamage(int) というメソッドを持っていること」を決めています。本体の `{ }` は書かず、`;` で終わります。public も書きません。インターフェースのメンバーは、すべて public として扱われるからです |
| `bool IsDead { get; }` | 「get アクセサーを持つ（読み取りのできる）IsDead という bool のプロパティを持っていること」を決めています |

インターフェースは、メンバーの名前と型だけを並べたものです。クラスと違い、フィールドを持てず、`new IDamageable()` でオブジェクトを作ることもできません（CS0144）。C で言えば、関数ポインタの型だけを並べた構造体の定義に近いものです。

### インターフェースを実装する

クラスの宣言で `: IDamageable` と書き、インターフェースが決めたメンバーをすべて public で書くことを、インターフェースを **実装する** と言います。

```csharp
public class BreakableWall : IDamageable
{
    public bool IsDead { get; private set; }

    public void TakeDamage(int damage)
    {
        if (damage >= 50)
        {
            IsDead = true;      // 1回で 50 以上のダメージを受けたら崩れる
        }
    }
}
```

| 行 | 意味 |
|---|---|
| `public class BreakableWall : IDamageable` | BreakableWall クラスが IDamageable を実装することを宣言します。継承と同じ `:` を使います |
| `public bool IsDead { get; private set; }` | インターフェースが決めた IsDead です。インターフェースは「get があること」しか決めていないので、クラスの中で書き換えるための `private set` を足してもかまいません |
| `public void TakeDamage(int damage)` | インターフェースが決めた TakeDamage です。名前・引数・戻り値の型を、インターフェースと同じにします。override は付けません |

インターフェースが決めたメンバーを1つでも書き忘れると、CS0535 エラーになります。そのため、IDamageable を実装したクラスは、TakeDamage と IsDead を必ず持っていることが保証されます。

Types.cs の Enemy も、`public class Enemy : IDamageable` と書いて IDamageable を実装しています。Enemy を継承した Golem や Mimic も、Enemy から TakeDamage と IsDead を引き継いでいるので、IDamageable として扱えます。

### インターフェースの型で扱う

インターフェースは、変数や List の型として使えます。IDamageable 型の変数には、IDamageable を実装したどのクラスのオブジェクトも入れられます。

```csharp
List<IDamageable> targets = new List<IDamageable>();
targets.Add(new Golem());
targets.Add(new BreakableWall());

foreach (IDamageable t in targets)
{
    t.TakeDamage(60);
    Console.WriteLine(t.IsDead);   // ゴーレムは False（Hp 30 が残る）、壁は True
}
```

| 行 | 起きること |
|---|---|
| `targets.Add(new Golem());` | Golem は Enemy を通して IDamageable を実装しているので、入れられます |
| `targets.Add(new BreakableWall());` | BreakableWall は Enemy と関係がありませんが、IDamageable を実装しているので入れられます |
| `t.TakeDamage(60);` | 第3節と同じく、オブジェクトの実行時の型に書かれた TakeDamage が実行されます。ゴーレムでは Golem の TakeDamage（30 だけ減る）、壁では BreakableWall の TakeDamage が実行されます |

IDamageable 型の変数からは、インターフェースが決めた TakeDamage と IsDead しか使えません。`t.Name` と書くと、ゴーレムには Name がありますが、壁にはないので CS1061 エラーになります。第2節の「変数の型で、書けるメンバーが決まる」と同じ規則です。

演習6では木箱に IDamageable を実装し、演習7では敵と木箱が混ざった `List<IDamageable>` に範囲攻撃をします。

### 継承とインターフェースを同時に使う

クラスは、基底クラスを1つ継承しながら、インターフェースをいくつでも実装できます。基底クラスを先に書き、そのあとにインターフェースを `,` で区切って並べます。

```csharp
public class Troll : Enemy, ITickable
```

この Troll は、Enemy を継承しているので敵として `List<Enemy>` に入れられ、ITickable も実装しているので、時間の経過で処理を進めるものとして `List<ITickable>` にも入れられます。演習9で、このクラスを書きます。

### 基底クラスとインターフェースの使い分け

| 比べる点 | 基底クラス（継承） | インターフェース |
|---|---|---|
| 1つのクラスがいくつ持てるか | 1つだけです | いくつでも実装できます |
| 実装を持つメソッドやフィールドを持てるか | 持てます。派生クラスは、それをそのまま引き継ぎます | 持ちません（この教材の範囲では）。実装するクラスが全部自分で書きます |
| 向いている場面 | スライム・ゴーレム・ボスのように、同じ種類のもの（敵）の中での違いを書くとき。共通の処理を1か所にまとめたいとき | 敵・木箱・壁のように、種類はまったく違うが、ある1つの能力（ダメージを受けられる）だけが共通しているものを、まとめて扱いたいとき |
| ゲームでの例 | `Enemy` と、その派生クラスの `Golem` `Boss` | `IDamageable`（ダメージを受けられる）、`IInteractable`（調べたり話しかけたりできる）、`ITickable`（時間で処理が進む） |

迷ったときは、「この2つは同じ種類のものか、それとも1つの能力が共通しているだけか」を考えてください。前者なら継承、後者ならインターフェースが向いています。

---

## 7. Unity ではこう見える

### : MonoBehaviour は継承

Unity のスクリプトの `public class Player : MonoBehaviour` は、この章で学んだ継承です。MonoBehaviour 自身も別のクラスを継承していて、次の順につながっています。

| クラス | 主なメンバー |
|---|---|
| `UnityEngine.Object` | `name`（オブジェクトの名前） |
| `Component`（Object を継承） | `transform`、`gameObject`、`GetComponent` |
| `Behaviour`（Component を継承） | `enabled`（スクリプトが有効かどうか） |
| `MonoBehaviour`（Behaviour を継承） | `StartCoroutine`（第15章）など |
| 自分で書いた `Player`（MonoBehaviour を継承） | 自分で書いたフィールドとメソッド |

自分のスクリプトで宣言していない `transform` や `gameObject` を使えるのは、これらを基底クラスから引き継いでいるからです。

### Start や Update は override ではない

`void Start()` や `void Update()` は、MonoBehaviour のメソッドを override しているわけではありません。Unity は、ゲームの実行中に、スクリプトのクラスに Start や Update という **名前の** メソッドがあるかを調べて、あれば呼びます。そのため、`override` は付けません。Unity のマニュアルでは、このように Unity が名前で探して呼ぶメソッドを **イベント関数**（event function）と呼びます。スクリプトリファレンスでは、MonoBehaviour のページの「Messages」の欄に並んでいます。

この仕組みには、注意すべき点があります。`void update()` や `void Updata()` のように名前を書き間違えても、コンパイルエラーにも警告にもなりません。Unity はその名前のメソッドを探さないので、一度も呼ばれないだけです。AI のコードで「Update に書いた処理が動かない」ときは、まずメソッド名の大文字・小文字とつづりを確かめてください。

### 敵の基底クラスと Start

AI に複数の種類の敵を作ってもらうと、次のような基底クラスがよく出てきます。

```csharp
public class EnemyBase : MonoBehaviour
{
    [SerializeField] protected int maxHp = 10;
    protected int hp;

    protected virtual void Start()
    {
        hp = maxHp;
    }
}

public class FlyingEnemy : EnemyBase
{
    protected override void Start()
    {
        base.Start();
        // 飛ぶ敵だけの初期化を、ここに書く
    }
}
```

| 行 | この章の知識で読むと |
|---|---|
| `public class EnemyBase : MonoBehaviour` | すべての敵の基底クラスです。MonoBehaviour を継承しているので、GameObject に付けられます |
| `[SerializeField] protected int maxHp = 10;` | Inspector で設定できる最大 HP です（第9章）。protected なので、派生クラスの中から読めます |
| `protected virtual void Start()` | Start を virtual にして、派生クラスで実装を置き換えられるようにしています |
| `protected override void Start()` | FlyingEnemy で Start を override しています。Unity は FlyingEnemy の Start を呼びます |
| `base.Start();` | EnemyBase の Start を呼び、`hp = maxHp;` を実行します |

この形で `base.Start();` を書き忘れると、`hp = maxHp;` が実行されず、hp は int の初期値 0 のままゲームが始まります。その結果、飛ぶ敵だけが最初の攻撃で倒れる、あるいは出現した時点で倒れている扱いになる、という不具合になります。また、FlyingEnemy で `override` を付けずに `void Start()` と書いた場合も、警告 CS0114 が出て、Unity は FlyingEnemy の Start だけを呼びます。どちらの場合も EnemyBase の Start は実行されません。派生クラスの敵だけ様子がおかしいときは、base の呼び出しと override の有無を確かめてください。

### インターフェースで、当たった相手を調べる

弾が何かに当たったときに、当たった相手がダメージを受けられるものならダメージを与える、というコードは、Unity ではインターフェースを使って次のように書きます（衝突の仕組みは第12章で扱います）。

```csharp
public class Bullet : MonoBehaviour
{
    [SerializeField] int damage = 10;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out IDamageable target))
        {
            target.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}
```

| 行 | この章の知識で読むと |
|---|---|
| `void OnTriggerEnter2D(Collider2D other)` | 弾が何かに触れたときに Unity が呼ぶイベント関数です。other は触れた相手です |
| `other.TryGetComponent(out IDamageable target)` | 触れた相手の GameObject に、IDamageable を実装したコンポーネントが付いているかを調べます。付いていれば、その参照を target に入れて true を返します。第3章の TryGetValue や第5章の out と同じ形です |
| `target.TakeDamage(damage);` | target の実行時の型が敵のスクリプトなら敵の TakeDamage が、木箱のスクリプトなら木箱の TakeDamage が実行されます |

敵のスクリプトは `public class Enemy : MonoBehaviour, IDamageable`、木箱のスクリプトは `public class Crate : MonoBehaviour, IDamageable` のように、MonoBehaviour を継承しながら IDamageable を実装します。弾のスクリプトは、当たった相手が敵なのか木箱なのかを知る必要がありません。あとから「壊せる壁」を追加しても、壁のスクリプトに IDamageable を実装するだけで、弾のスクリプトを変えずに壁を壊せるようになります。

---

## 8. 演習

```bash
dotnet run
```

最初に実行すると、ほとんどの演習が ❌ になります。仮に書いてある答えがたまたま正解と一致する問題だけは ✅ になります。`Exercises.cs` の `TODO` の部分を書き換えてから、もう一度 `dotnet run` を実行してください。全部 ✅ になれば、この章の演習は完了です。

この章では、`Exercises.cs` にメソッドだけでなく、クラスのメンバー（コンストラクタ、override するメソッドやプロパティ）も書きます。演習1・5・7 は Exercises クラスの中にあり、それ以外の演習は、その下に演習ごとのクラスとして並んでいます。クラスの宣言の行（`public class Bat : Enemy` など）と、メソッドやプロパティの名前・引数・戻り値の型は変えないでください。採点プログラムがその形を使っているので、変えるとコンパイルエラーになり、全部の演習が採点されなくなります。

演習で使う `IDamageable`・`ITickable`・`Enemy`・`Golem`・`Mimic`・`Ghost` は、第5章と同じく `Types.cs` に書いてあります。Types.cs は書き換えず、中身を読んで使ってください。

第4章・第5章と同じく、採点プログラムは演習のコードが例外を出しても止まらずに最後まで採点します。ただし、次の2つの間違いだけは、採点プログラムそのものが途中で止まります。

| 症状 | 原因 |
|---|---|
| `Stack overflow.` と表示されて、採点結果が途中で終わる | override したメソッドの中で、`base.` を付けずに `TakeDamage(...)` と書いている。無限再帰になり、スタックオーバーフローが起きます（第3節） |
| 何も表示されないまま、採点が終わらない | 演習9の while で、ループの中で条件に使う値を変えていない。ターミナルで Ctrl+C を押して止めてください |

| 演習 | 内容 | 使う知識 |
|---|---|---|
| 1 | 実行結果の予想 | 第2節・第3節。変数の型と実行時の型、override と new 修飾子の違い。(f) は第5章の復習 |
| 2 | コウモリのクラス | 第1節。継承と、コンストラクタの `: base(...)` |
| 3 | 鎧を着た敵 | 第3節。TakeDamage の override と `base.TakeDamage`。第4章の「何もしない」条件の復習 |
| 4 | 怒るボス | 第3節。プロパティの override |
| 5 | 敵全体の攻撃力の合計 | 第3節・第5節。ポリモーフィズムを使い、敵の種類で if を分けずに書く。第5章の null の確認 |
| 6 | 壊せる木箱 | 第6節。インターフェースの実装 |
| 7 | 範囲攻撃 | 第6節。インターフェースの型の List。攻撃の前後で状態を比べる |
| 8 | 盾を持った敵 | 第3節の override と base。初期状態を自分で決める（第4章の復習） |
| 9 | 自然に回復するトロール | この章の全体。継承とインターフェースを両方使い、protected の Hp を書き換える |

### 演習3 を書く前に（第4章の復習）

第4章の演習3・5で、「0 以下なら何もしない」という条件を書き漏らしたことがありました。演習3の ArmoredEnemy にも、「damage が 0 以下なら何もしない」と「引いた結果が 1 より小さければ 1 にする」という2つの決まりがあります。この2つを確かめる順番を間違えると、TakeDamage(0) で Hp が減ってしまいます。書く前に、TakeDamage(0) と TakeDamage(2) を呼んだときに、自分のコードの各行で damage や計算結果がいくつになるかを、Armor 3 として紙に書き出してください。

また、「1 より小さければ 1 にする」処理に Math.Max は使わず、if で書いてください。

### 演習7 を書く前に

演習7の戻り値は、「この攻撃で新しく倒れたものの数」です。攻撃する前から倒れていたものは数えません。ある対象がこの攻撃で倒れたかどうかを判断するには、いつの時点の IsDead を見ればよいかを考えてください。

### 演習8 で作るものが、ゲームの中でどう動くか

演習8の ShieldEnemy は、盾を構えた兵士の敵です。最初の1回の攻撃だけを盾で受け止めます。プレイヤーは、まず弱い攻撃を当てて盾を壊し、そのあとで強い攻撃を当てる、という順番を考えることになります。

| 時間 | 起きたこと | 起きるべきこと | 理由 |
|---|---|---|---|
| 0 秒 | 盾兵が出現した（`new ShieldEnemy("盾兵", 30)`） | HasShield は true、Hp は 30 です | 盾兵は、出現した時点で盾を構えているからです |
| 1 秒 | 攻撃力 0 の攻撃が当たった（`TakeDamage(0)`） | 何も起きません。HasShield は true のまま、Hp も 30 のままです | ダメージのない攻撃は、当たっていないのと同じ扱いにするためです。Enemy の TakeDamage も、0 以下では何もしません |
| 2 秒 | 剣で 10 ダメージの攻撃が当たった（`TakeDamage(10)`） | 盾が壊れて、HasShield が false になります。Hp は 30 のままです | 盾がこの攻撃を受け止めたからです |
| 3 秒 | もう一度、剣で 10 ダメージの攻撃が当たった | Hp が 20 になります | 盾がもうないので、普通の敵と同じようにダメージを受けます |
| 4 秒 | 25 ダメージの攻撃が当たった | Hp が 0 になり、倒れます | Hp は 0 より下になりません。これは Enemy の TakeDamage の決まりです |

盾兵が2体いる場面も考えます。

| 起きたこと | 起きるべきこと | 理由 |
|---|---|---|
| 盾兵A と盾兵B が出現した | 2体とも HasShield が true です | |
| 盾兵A だけを剣で攻撃した | 盾兵A の HasShield は false になります。盾兵B の HasShield は true のままです | HasShield は、オブジェクトごとに別々に持っている値だからです（第4章） |

### 演習8 を書く前に（第4章の復習: 初期状態）

第4章の演習8（Cooldown）では、初期状態（new した直後のオブジェクトの状態）がゲームの仕様と合っておらず、2回続けて間違えました。演習8では、次の2点を書く前に確かめてください。

1. `public bool HasShield { get; private set; }` に何も代入しなかった場合、`new ShieldEnemy(...)` で作った直後の HasShield はいくつになるか。第4章で説明した、フィールドの既定値を思い出してください
2. その値は、上の表の「0 秒」の行と合っているか。合っていなければ、どこで何を代入すればよいか

### 演習9 で作るものが、ゲームの中でどう動くか

演習9の Troll は、時間が経つと HP が回復する敵です。プレイヤーは、攻撃の手を止めるとトロールに回復されてしまうので、続けて攻撃する必要があります。

ITickable の Tick は、Unity の Update のように、ゲームの中で繰り返し呼ばれることを想定したメソッドです。引数の deltaTime には、前回の Tick から経った時間（秒）が入ります。Unity では毎フレーム（1 秒に 60 回など）呼ばれますが、表では分かりやすくするために、もっと大きな間隔で呼んでいます。

トロールの決まりは次の3つです。

- 倒れていなければ、Tick で渡された時間をためていき、ちょうど 1 秒たまるごとに Hp を 1 回復します。1 秒に満たない端数は、次の Tick に持ち越します。Hp は MaxHp（40）より大きくしません
- 1 以上のダメージを受けると、Hp が減るだけでなく、それまでにためていた時間が 0 に戻ります
- 倒れたあとは回復しません

| 時間 | 起きたこと | Hp | ためた時間 | 理由 |
|---|---|---|---|---|
| 0 秒 | トロールが出現した（`new Troll()`） | 40 | 0 | |
| 3 秒 | `Tick(3)` | 40 | （満タンなので関係ありません） | Hp は MaxHp より大きくならないので、満タンのときは回復しません |
| 3 秒 | 10 ダメージの攻撃を受けた（`TakeDamage(10)`） | 30 | 0 | 攻撃を受けたので、ためた時間が 0 に戻ります |
| 3.75 秒 | `Tick(0.75)` | 30 | 0.75 | まだ 1 秒たまっていないので、回復しません |
| 4.5 秒 | `Tick(0.75)` | 31 | 0.5 | 0.75 + 0.75 = 1.5 秒たまったので 1 回復し、残りの 0.5 秒を持ち越します |
| 7 秒 | `Tick(2.5)` | 34 | 0 | 0.5 + 2.5 = 3 秒たまったので、1回の Tick の中で 3 回復します |
| 7.5 秒 | `Tick(0.5)` | 34 | 0.5 | |
| 7.5 秒 | 攻撃力 0 の攻撃が当たった（`TakeDamage(0)`） | 34 | 0.5 | ダメージのない攻撃は当たっていない扱いなので、ためた時間はそのままです |
| 8 秒 | `Tick(0.5)` | 35 | 0 | 0.5 + 0.5 = 1 秒たまったので 1 回復します |
| 8.75 秒 | `Tick(0.75)` | 35 | 0.75 | |
| 8.75 秒 | 5 ダメージの攻撃を受けた（`TakeDamage(5)`） | 30 | 0 | 攻撃を受けたので、ためていた 0.75 秒が消えます |
| 9.25 秒 | `Tick(0.5)` | 30 | 0.5 | 攻撃を受けていなければ 0.75 + 0.5 = 1.25 秒で回復していましたが、ためた時間が 0 に戻ったので回復しません |
| 9.75 秒 | `Tick(0.5)` | 31 | 0 | |
| 29.75 秒 | `Tick(20)` | 40 | （満タンなので関係ありません） | 20 秒ぶんたまっても、Hp は 40 で止まります |
| 30 秒 | 100 ダメージの攻撃を受けた | 0 | 0 | 倒れました |
| 35 秒 | `Tick(5)` | 0 | | 倒れたトロールは回復しません |

書き始める前に、次の4点を書き出しておいてください。

1. 「ためた時間」を覚えておくために、Troll にどんな型のフィールドが必要か。Tick が終わったあとも値が残っている必要があるので、ローカル変数では足りません
2. 1回の Tick で何回回復するかは、ためた時間によって 0 回のことも 3 回のこともあります。これを書くには、if とループのどちらが向いているか
3. Hp を書き換えるコードを Troll の中に書けるのはなぜか（第1節の protected）
4. TakeDamage の override の中で、Hp を減らす処理はどこに任せればよいか（演習3と同じ）

詰まったときは、次の順に試してください。

1. ❌ の行に表示される「あなたの答え」と「正解」を見比べて、どの値がずれているかを確認します。演習8・9では、上の表のどの行と食い違っているかを探します
2. 第3節の表を見ながら、自分のコードで呼ばれるメソッドが、基底クラスのものなのか派生クラスのものなのかを1行ずつ確かめます
3. それでも分からなければ、Claude Code で `/hint ch06 演習○` と入力します

---

## 9. よくあるエラー

| エラー | 意味 | よくある原因 |
|---|---|---|
| CS7036 | 基底クラスのコンストラクタに渡す引数がない | 派生クラスのコンストラクタに `: base(...)` を書き忘れた。基底クラスに引数なしのコンストラクタがないと、このエラーになります |
| CS0115 | override しようとしたメソッドが、基底クラスに見つからない | メソッド名のつづりや、引数の型・数が基底クラスと違っている |
| CS0506 | virtual ではないメンバーを override しようとした | 基底クラスのメソッドに `virtual` が付いていない。Types.cs の Enemy の IsDead は virtual ではないので、override できません |
| CS0114（警告） | 基底クラスの virtual なメンバーを、override を付けずに同じ名前で書いた | `override` の付け忘れです。ビルドは通りますが、基底クラスの型の変数から呼ぶと基底クラスの処理が実行されます（第3節） |
| CS0108（警告） | 基底クラスの virtual ではないメンバーと同じ名前のメンバーを書いた | 基底クラスに同じ名前があることに気づいていない。名前を変えるか、基底クラスのメンバーを virtual にして override するかを決めます |
| CS0534 | 抽象メンバーを override していない | abstract クラスを継承したのに、abstract のメンバーを書き忘れた |
| CS0535 | インターフェースのメンバーを実装していない | `: IDamageable` と書いたのに、TakeDamage か IsDead を書き忘れた。または、名前や引数の型が違う |
| CS0144 | 抽象クラスやインターフェースを new しようとした | `new IDamageable()` や `new Weapon()` と書いた。new できるのは、それを実装・継承した普通のクラスです |
| CS1061 | 変数の型に、そのメンバーがない | `Enemy e` を通して、派生クラスだけにある `e.IsEnraged` を使おうとした。`is` で実行時の型を検査してから使います（第5節） |
| CS0266 | 基底クラスの型を、派生クラスの型に暗黙に変換できない | `Golem g = e;` と書いた（e は Enemy 型の変数） |
| CS0272 | set を使えないプロパティに代入した | クラスの外から `enemy.Hp = 99;` と書いた。Enemy の Hp は protected set です |
| CS0122 | アクセスできないメンバーを使った | クラスの外から protected や private のメンバーを使った |
| InvalidCastException（実行時） | キャストした先の型として、オブジェクトを扱えなかった（実行時の型が、キャスト先の型でもその派生クラスでもなかった） | `(Boss)e` と書いたが、e がスライムを指していた。`is` で確かめてから使います |

コンパイルエラーは出ないのに結果がおかしいときは、次の原因がよくあります。

- override したメソッドで、`base.TakeDamage(...)` などの基底クラスの処理を呼び忘れている。そのため、Hp が減らない、初期化されない、といった不具合になる
- override を付け忘れて、CS0114 の警告を見落としている。そのため、`List<Enemy>` を通して呼ぶと、派生クラスで書いた処理が使われない
- 敵の種類を `is` の if で分けていて、新しく追加した敵の分岐を書き忘れている
- Unity で `void update()` のように、イベント関数の名前を間違えている

---

## 10. 確認クイズ

演習が全部 ✅ になったら、コードを実行せずに頭の中で答えを出してから、答えを開いてください。Golem・Mimic は Types.cs のクラスです。

**Q1.** 最後に何が表示されますか。

```csharp
Enemy[] party = { new Enemy("スライム", 30), new Golem(), new Mimic() };
int total = 0;
foreach (Enemy e in party)
{
    e.TakeDamage(9);
    total += e.Hp;
}
Console.WriteLine(total);
```

<details><summary>答え</summary>

`108` と表示されます。

- スライムは Enemy のオブジェクトなので、Enemy の TakeDamage がそのまま実行され、30 - 9 = 21 になります
- ゴーレムは、変数 e の型が Enemy でも、オブジェクトの実行時の型が Golem なので、Golem の TakeDamage が実行されます。9 / 2 は int どうしの割り算で 4 になり（第1章）、60 - 4 = 56 です
- ミミックは TakeDamage を override していないので、Enemy の TakeDamage が実行され、40 - 9 = 31 です

21 + 56 + 31 = 108 です。

</details>

**Q2.** AI に「攻撃力 50 のドラゴン」を追加してもらったところ、次のクラスができました。演習5の TotalAttack に、このドラゴン1体だけが入った List を渡すと、いくつが返りますか。また、どう直せばよいですか。

```csharp
public class Dragon : Enemy
{
    public Dragon() : base("ドラゴン", 300)
    {
    }

    public int AttackPower => 50;
}
```

<details><summary>答え</summary>

5 が返ります。Dragon の AttackPower に override が付いていないので、Enemy の AttackPower を隠ぺいする、別のプロパティになっています（ビルドすると警告 CS0114 が出ます）。TotalAttack の中では、要素を Enemy 型の変数 e で受け取って `e.AttackPower` を読むので、Enemy の AttackPower の 5 が使われます。

直すには、`public override int AttackPower => 50;` のように override を付けます。そうすれば、Enemy 型の変数を通して読んでも、オブジェクトの実行時の型である Dragon の AttackPower が使われ、50 が返ります。

</details>

**Q3.**（第5章の復習）最後に何が表示されますか。Boss は演習4のクラスです。

```csharp
static void Promote(Enemy e)
{
    e = new Boss("魔王", 200);
    e.TakeDamage(150);
}

Enemy s = new Enemy("スライム", 30);
Promote(s);
Console.WriteLine($"{s.Hp} {s.AttackPower}");
```

<details><summary>答え</summary>

`30 5` と表示されます。

- `Promote(s);` で、s に入っているスライムの参照が引数 e にコピーされます
- `e = new Boss("魔王", 200);` で、e にボスの参照が入ります。書き換わるのは引数 e だけで、呼び出し元の s はスライムを指したままです（第5章 第3節）
- `e.TakeDamage(150);` で Hp が減るのはボスです。スライムには何も起きません
- s はスライムを指しているので、Hp は 30 です。スライムは Enemy のオブジェクトなので、AttackPower は Enemy の 5 です

継承を使っても、「メソッドの中で引数に別のオブジェクトを代入しても、呼び出し元の変数は変わらない」という第5章の規則は同じです。

</details>

**Q4.** アクションゲームで、爆弾の爆発に巻き込まれたものすべてにダメージを与えたいとします。ダメージを受けるのは、敵（スライム・ゴーレムなど）、木箱、プレイヤーです。これらを1つの List に入れるために、共通の基底クラス `Damageable` を作って全部に継承させる方法と、インターフェース `IDamageable` を全部に実装させる方法のどちらが向いていますか。理由も答えてください。

<details><summary>答え</summary>

インターフェースのほうが向いています。

- 敵・木箱・プレイヤーは、同じ種類のものではなく、「ダメージを受けられる」という能力だけが共通しています。第6節の表のとおり、このような場合はインターフェースが向いています
- C# のクラスは基底クラスを1つしか持てません。プレイヤーや敵がすでに別のクラス（Unity なら MonoBehaviour や、敵の基底クラス）を継承していると、Damageable を継承することはできません。インターフェースは、基底クラスを持ったままいくつでも実装できます
- 基底クラスにすると、HP の持ち方やダメージの計算方法まで共通にしたくなります。しかし、木箱は「回数で壊れる」、プレイヤーは「無敵時間がある」のように、ダメージの受け方はそれぞれ違います。インターフェースなら、TakeDamage の中身を各クラスが自由に書けます

</details>

**Q5.** AI に「敵の種類ごとに、倒したときのスコアを変えて」と頼んだところ、次のコードができました。このコードの問題点と、AI にどう直してもらえばよいかを答えてください。

```csharp
public static int ScoreOf(Enemy e)
{
    if (e is Golem)
    {
        return 300;
    }
    if (e is Mimic)
    {
        return 500;
    }
    return 100;
}
```

<details><summary>答え</summary>

新しい種類の敵を追加するたびに、ScoreOf に if を足す必要があります。足し忘れても、コンパイルエラーにも警告にもならず、その敵のスコアが 100 になるだけなので、不具合に気づきにくくなります。スコア以外にも同じような is の並びがあると、敵を1種類追加するたびに、あちこちのコードを直すことになります。

AI には、「Enemy に `public virtual int Score => 100;` を追加して、Golem と Mimic で override する形に直して。ScoreOf を呼んでいる所は e.Score を読むように変えて」と指示します。こうすると、敵を追加するときに直すのは、その敵のクラスだけになります（第5節）。

</details>

**Q6.**（Unity）第7節の EnemyBase を継承して、AI が次の敵を作りました。この敵をシーンに置いてゲームを始めると、どうなりますか。

```csharp
public class TankEnemy : EnemyBase
{
    protected override void Start()
    {
        maxHp = maxHp * 3;   // 体力の多い敵にする
    }
}
```

<details><summary>答え</summary>

TankEnemy の hp は 0 のままゲームが始まります。そのため、hp が 0 以下かどうかで倒れたことを判定していれば、出現した時点で倒れている扱いになるか、最初の攻撃で倒れます。

Unity が呼ぶのは TankEnemy の Start だけです。その中で `base.Start();` を呼んでいないので、EnemyBase の Start にある `hp = maxHp;` が実行されません。hp は int のフィールドで、何も代入しなければ 0 です。

直すには、`maxHp = maxHp * 3;` のあとで `base.Start();` を呼びます。この順番にすると、3 倍にした maxHp が hp に入ります。逆に `base.Start();` を先に呼ぶと、hp には 3 倍にする前の maxHp が入ってしまいます。base をいつ呼ぶかによって結果が変わる点にも注意してください。

</details>

---

## まとめ

- `class Golem : Enemy` と書くと、Golem は Enemy のメンバーをすべて引き継ぎます。Enemy を基底クラス、Golem を派生クラスと呼びます。C# のクラスが継承できる基底クラスは1つだけです
- コンストラクタは引き継がれないので、派生クラスのコンストラクタで `: base(...)` を書き、基底クラスのコンストラクタに必要な値を渡します。基底クラスのコンストラクタが先に実行されます
- `protected` を付けたメンバーは、そのクラスと派生クラスの中からだけ使えます
- 派生クラスのオブジェクトは、基底クラスの型の変数や `List<Enemy>` に入れられます。その変数を通して使えるメンバーは、変数の型で決まります
- 基底クラスのメンバーに `virtual`、派生クラスのメンバーに `override` を付けると、変数の型ではなくオブジェクトの実行時の型のメンバーが実行されます。これをポリモーフィズムと呼びます。`base.メソッド名(...)` で、基底クラスの処理を呼べます
- `override` を付け忘れると警告 CS0114 が出ます。ビルドは通りますが、基底クラスの型の変数から呼んだときに、派生クラスの処理が使われません
- `abstract` を付けたクラスは new できず、abstract のメンバーは派生クラスで必ず override する必要があります
- `is` でオブジェクトの実行時の型を検査できます。`e is Boss` は、実行時の型が Boss か、Boss を継承したクラスのときに true になります。ただし、敵の種類ごとに値や処理を変えたいときは、is を並べるより、virtual のメンバーを override するほうが安全です
- インターフェースは、「このメンバーを持っていること」だけを決めます。種類の違うもの（敵と木箱など）に共通の能力を持たせて、1つの List で扱いたいときに使います。1つのクラスは、基底クラスを1つ継承しながら、インターフェースをいくつでも実装できます
- Unity のスクリプトの `: MonoBehaviour` は継承です。Start や Update は override ではなく、Unity が名前で探して呼ぶイベント関数です。敵の基底クラスを作るときは、派生クラスで `base.Start()` を呼び忘れないようにします

次の第7章では、**enum と状態の管理** を扱います。敵が「待機」「追跡」「攻撃」のように行動を切り替える仕組みを、enum という型と、第2章の switch を使って書きます。この章の演習9で、トロールが「ためた時間」というフィールドを覚えておき、Tick のたびに状態を進めたように、第7章では「今どの状態にいるか」をフィールドで覚えておき、条件に応じて次の状態に切り替える書き方を学びます。
