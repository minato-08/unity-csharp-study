# 第6章 継承・ポリモーフィズム・インターフェース

## 目次

- [この章のゴール](#この章のゴール)
- [0. C との違い](#0-c-との違い)
- [1. 継承の基本と基底クラス・派生クラス](#1-継承の基本と基底クラス派生クラス)
  - [継承の構文とコンストラクタ（: base）](#継承の構文とコンストラクタ-base)
  - [protected アクセス修飾子](#protected-アクセス修飾子)
- [2. 基底クラス型の変数とコンパイル時の型・実行時の型](#2-基底クラス型の変数とコンパイル時の型実行時の型)
  - [コンパイル時の型とメンバーの参照範囲](#コンパイル時の型とメンバーの参照範囲)
  - [派生クラスのオブジェクトを 1 つの List にまとめる](#派生クラスのオブジェクトを-1-つの-list-にまとめる)
- [3. virtual と override によるポリモーフィズム](#3-virtual-と-override-によるポリモーフィズム)
  - [base による呼び出しとプロパティの override](#base-による呼び出しとプロパティの-override)
  - [メンバーの隠ぺいと警告 CS0114（new 修飾子）](#メンバーの隠ぺいと警告-cs0114new-修飾子)
  - [object クラスと ToString の override](#object-クラスと-tostring-の-override)
- [4. 抽象クラスと抽象メンバー（abstract）](#4-抽象クラスと抽象メンバーabstract)
- [5. 実行時の型検査と型変換（is・as・キャスト）](#5-実行時の型検査と型変換isasキャスト)
  - [型分岐（is）とポリモーフィズム（override）の使い分け](#型分岐isとポリモーフィズムoverrideの使い分け)
- [6. インターフェースの定義と実装](#6-インターフェースの定義と実装)
  - [定義・実装と多態的な処理](#定義実装と多態的な処理)
  - [継承との併用・使い分け](#継承との併用使い分け)
- [7. Unity ではこう見える](#7-unity-ではこう見える)
  - [MonoBehaviour の継承階層とイベント関数](#monobehaviour-の継承階層とイベント関数)
  - [派生クラスでの Start の拡張と base.Start()](#派生クラスでの-start-の拡張と-basestart)
  - [衝突相手に対するインターフェースの取得（TryGetComponent）](#衝突相手に対するインターフェースの取得trygetcomponent)
- [8. 総合演習](#8-総合演習)
  - [難易度別の演習一覧](#難易度別の演習一覧)
  - [演習2・演習7 を書く前に](#演習2演習7-を書く前に)
  - [演習8の動作仕様](#演習8の動作仕様)
  - [演習9の動作仕様](#演習9の動作仕様)
- [9. よくあるエラー](#9-よくあるエラー)
- [10. 確認クイズ](#10-確認クイズ)
- [まとめ](#まとめ)

## この章のゴール

この章を終えたとき、次の6点を自力で行えるようになることを目指します。

- `class Golem : Enemy` と書いたとき、`Golem` が `Enemy` から何を引き継ぎ、何を独自に追加しているかを説明できること
- `Enemy e = new Golem();` のように基底クラス型の変数に派生クラスのオブジェクトを入れたとき、メソッド呼び出しでどの実装が実行されるかを予測できること
- `virtual` と `override` で種類ごとの `TakeDamage` を切り替え、`base` で基底クラスの処理を呼べること
- `override` 忘れの警告 CS0114 と `new` 修飾子による隠ぺいが、どのような挙動の差を生むかを説明できること
- インターフェースを使い、敵と木箱のように継承関係のない型を「ダメージを受けられるもの」として1つの `List` でまとめて扱えること
- Unity の `: MonoBehaviour` が継承であることと、`Start`・`Update` がイベント関数として呼ばれる機構を理解し、インターフェースで衝突相手を扱えること

スライム・ゴーレム・ボスなど多様な敵は、名前と HP を持ちダメージを受けて倒れる点は共通しつつ、ダメージ半減や怒り状態といった固有の挙動を持ちます。種類ごとにクラスを丸ごと複製すると、`TakeDamage` を直すたびに全クラスを修正する羽目になります。継承は共通部分を1つのクラスへ集約し、差分だけを個別クラスに書く仕組みであり、Unity の `: MonoBehaviour` もこの仕組みを使っています。

---

## 0. C との違い

C には継承の構文がないため、種類の異なる敵を共通の `Enemy` として扱うには、構造体の埋め込みと関数ポインタを手動で組み合わせます。

```c
// C
typedef struct Enemy Enemy;
struct Enemy {
    int hp;
    int max_hp;
    void (*take_damage)(Enemy *self, int damage);   // 種類ごとに差し替える関数ポインタ
};
typedef struct {
    Enemy base;     // 先頭に埋め込むとオフセット一致により Enemy * へキャスト可能
    int armor;
} ArmoredEnemy;

void armored_take_damage(Enemy *self, int damage) {
    ArmoredEnemy *a = (ArmoredEnemy *)self;
    self->hp -= damage - a->armor;
}
```

先頭に `Enemy` を配置すると `Enemy *` として共通メンバーへアクセスでき、生成時に `take_damage` を差し替えれば `e->take_damage(e, 10)` で実体に応じた関数が実行されます。C# ではこれらが型安全な言語機能として組み込まれています。

| 実現したいこと | C | C# |
|---|---|---|
| 共通のフィールドと処理を持つ | 先頭に基の構造体を埋め込む | `class ArmoredEnemy : Enemy` でメンバーを引き継ぐ |
| 異なる種類を共通の型で扱う | `(Enemy *)&armored` と手動キャスト | `Enemy e = armored;` の**暗黙的な参照変換**で安全に代入 |
| 種類ごとに処理を差し替える | 関数ポインタを生成時に手動設定 | 基底に `virtual`、派生に `override`。対応表（**仮想メソッドテーブル**、vtable）はランタイムが管理 |
| 差し替え先から元の処理を呼ぶ | 元の関数を直接名前で呼ぶ | `base.TakeDamage(damage)` |
| 備えるべき関数の組だけ定める | 関数ポインタだけを並べた構造体 | `interface`（第6節） |

---

## 1. 継承の基本と基底クラス・派生クラス

**継承**は既存クラスのメンバーを引き継いで新クラスを定義する仕組みです。引き継ぎ元を**基底クラス**（親クラス）、引き継いだ側を**派生クラス**（子クラス）と呼びます。

### 継承の構文とコンストラクタ（: base）

`Types.cs` の `Enemy`（`Name`・`MaxHp`・`Hp`・`TakeDamage`・`IsDead` 等）を継承してスライムを定義します。

```csharp
public class Slime : Enemy
{
    public Slime() : base("スライム", 30) { }   // 基底クラス Enemy のコンストラクタを先に呼ぶ
    public bool CanSplit => Hp >= 10;           // 引き継いだ Hp を使って固有メンバーを追加
}

Slime s = new Slime();
s.TakeDamage(25);                               // Enemy の実装が実行される
Console.WriteLine($"{s.Name} {s.Hp} {s.CanSplit}");   // スライム 5 False
```

`TakeDamage` を `Slime` に書かなくても `Enemy` の実装が動き、修正も `Enemy` の1箇所で済みます。なお、C# のクラスは**単一継承**のみであり、直接継承できる基底クラスは1つに限られます（インターフェースは第6節のとおり複数実装可）。

コンストラクタは派生クラスへ引き継がれないため独自に定義します。`new Slime()` では **1. `: base(...)`（基底コンストラクタ）** が先に完了し、**2. 派生コンストラクタ本体** が実行されるため、本体では `Name` や `Hp` が初期化済みの前提で書けます。`: base(...)` を省略すると引数なしの `Enemy()` を暗黙に呼ぼうとし、存在しなければ CS7036 エラーになります。派生側で異なる個数・型の引数を受け取ることもできます（演習2の `ArmoredEnemy`）。

```csharp
public ArmoredEnemy(string name, int maxHp, int armor) : base(name, maxHp)
{
    Armor = armor;      // Enemy 側の初期化完了後に固有メンバーを初期化
}
```

### protected アクセス修飾子

継承では、`public`・`private`（第4章）に加え、宣言したクラス自身とその派生クラス内部からのみアクセスできる **`protected`** を使います。

| 修飾子 | 宣言したクラス内 | 派生クラス内 | クラスの外（無関係なクラス） |
|---|---|---|---|
| `public` | 可 | 可 | 可 |
| `protected` | 可 | 可 | 不可 |
| `private` | 可 | 不可 | 不可 |

`Types.cs` の `Enemy` は `public int Hp { get; protected set; }` としているため、外部からは読み取り専用に保ちつつ派生クラス内部からは回復等で `Hp` を更新できます（練習1・演習9）。

```csharp
public class Slime : Enemy
{
    public void Regenerate(int amount)
    {
        Hp += amount;               // OK: 派生クラス内なので protected set を使える
        if (Hp > MaxHp)
        {
            Hp = MaxHp;
        }
    }
}

Slime s = new Slime();
s.Hp = 99;                          // CS0272: クラスの外からは set 不可
```

> **練習（第1節）**: `Practice.cs` の練習1（継承の基本・`: base(...)`・`protected`）を解き、`dotnet run -- p1` で確認してください。

---

## 2. 基底クラス型の変数とコンパイル時の型・実行時の型

派生クラスのオブジェクトは、暗黙的な参照変換によって基底クラス型の変数へそのまま代入できます（`Enemy e = new Golem();`）。第5章のとおり変数に入るのは参照だけであり、オブジェクト自体が `Enemy` へ作り変えられるわけではありません（C の `Enemy *` に相当）。C と異なり C# のオブジェクトは生成時の型情報を実行時にも保持しており、第3節の `override` はこの情報を使います。

| 用語 | 意味 | `Enemy e = new Golem();` の場合 |
|---|---|---|
| **コンパイル時の型**（変数の型） | 変数宣言に指定した型。コンパイラはこの型で利用可能なメンバーを検証します | `Enemy` |
| **実行時の型**（run-time type） | `new` で生成されたオブジェクトの実際の型。寿命のあいだ変化しません | `Golem` |

### コンパイル時の型とメンバーの参照範囲

基底クラス型の変数からアクセスできるのはコンパイル時の型に定義されたメンバーに限られ、派生クラス型への暗黙代入もできません。

```csharp
Enemy e = new Boss("魔王", 200);
Console.WriteLine(e.Hp);          // OK: Hp は Enemy に定義されている
Console.WriteLine(e.IsEnraged);   // CS1061: Enemy には IsEnraged がない

Enemy e2 = new Golem();
Golem g = e2;                     // CS0266: Enemy を Golem に暗黙変換できない
```

メモリ上の実体は `Boss` や `Golem` でも、コンパイラは変数のコンパイル時の型（`Enemy`）だけから安全性を判定するため、他の派生クラスが入っている可能性を排除できずエラーにします（実行時の型を調べて取り出す方法は第5節）。

### 派生クラスのオブジェクトを 1 つの List にまとめる

派生クラスのオブジェクトを基底クラス型へ格納できるため、`List<Enemy>` に種類の異なる敵を混在させて一括処理でき、敵が増えても管理箇所を1つに保てます。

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

> **練習（第2節）**: `Practice.cs` の練習2（基底クラス型の変数と `List<Enemy>`）を解き、`dotnet run -- p2` で確認してください。

---

## 3. virtual と override によるポリモーフィズム

基底クラスのメソッドを派生クラスで差し替えるには、基底側に **`virtual`**（仮想メソッド）、派生側に **`override`** を付けます（名前・引数・戻り値の型を一致させます）。

```csharp
public class Enemy : IDamageable
{
    public virtual void TakeDamage(int damage)   // 派生クラスでの置き換えを許可
    {
        if (damage <= 0) return;
        Hp -= damage;
        if (Hp < 0) Hp = 0;
    }
}

public class Golem : Enemy
{
    public Golem() : base("ゴーレム", 60)
    {
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage / 2);             // 半減した値を Enemy.TakeDamage へ委ねる
    }
}

Enemy e = new Golem();
e.TakeDamage(20);
Console.WriteLine(e.Hp);   // 50
```

| 段階 | 処理の内容 |
|---|---|
| `e.TakeDamage(20);`（コンパイル時） | コンパイル時の型 `Enemy` に仮想メソッド `TakeDamage(int)` があることを確認し、実行時に呼び出し先を解決するコードを生成 |
| `e.TakeDamage(20);`（実行時） | 実行時の型（`Golem`）の仮想メソッドテーブルを参照し、`Golem.TakeDamage` を呼び出す |
| `base.TakeDamage(damage / 2);` | `20 / 2` の結果 `10` で `Enemy.TakeDamage` を実行し、`Hp` が 60 から 50 になる |

仮想メソッドでは実行時の型に応じて実装が選ばれます（**動的ディスパッチ**）。同じ `e.TakeDamage(20)` でも実体に応じて異なる振る舞いが選ばれる性質を**ポリモーフィズム**（多態性）と呼びます。弾の命中処理は `enemy.TakeDamage(damage);` の1行で完結し、新しい敵を追加しても弾側の修正は不要です。

### base による呼び出しとプロパティの override

**`base.メソッド名(...)`** は派生クラスから基底実装を呼ぶ構文です。`override` 内で `base.` を省いて `TakeDamage(...)` と書くと自分自身を呼び続ける**無限再帰**になり、`StackOverflowException` で強制終了します（第8節）。`base.TakeDamage(...)` へ委譲することで、`damage <= 0` の無視や下限 0 クランプ、将来の被弾演出追加を `Enemy` の1箇所に保てます（逆に呼び忘れてもエラーにならず HP が減らない実行時バグになります）。

プロパティも同様に `virtual` / `override` できます。`Enemy` に `public virtual int AttackPower => 5;`、`Golem` に `public override int AttackPower => 12;` とすれば、`Enemy e = new Golem();` の `e.AttackPower` は `12` を返します（演習3）。

### メンバーの隠ぺいと警告 CS0114（new 修飾子）

基底の `virtual` メンバーと同名のメンバーを、`override` なしで派生クラスに書くと**警告 CS0114** が出ます。

```csharp
public class Bandit : Enemy
{
    public Bandit() : base("盗賊", 25) { }
    public int AttackPower => 30;   // 警告 CS0114: override がないため「隠ぺい」になる
}

Bandit b = new Bandit();
Enemy e = b;
Console.WriteLine(b.AttackPower);   // 30（コンパイル時の型 Bandit 側）
Console.WriteLine(e.AttackPower);   // 5（コンパイル時の型 Enemy 側）
```

`override` がないと仮想メソッドテーブルが書き換わらず、派生側に独立した別メンバーが定義されます（**隠ぺい**／hide）。隠ぺいでは変数のコンパイル時の型で呼び出し先が決まるため、`List<Enemy>` 経由では意図せず基底の実装（`5`）が呼ばれます。CS0114 は警告のためビルドは通るので見落とさないよう注意します（非仮想メンバーの隠ぺいは警告 CS0108）。

意図的な隠ぺいには **`new` 修飾子**（`public new string Describe()`）を付けて警告を消せます。`Types.cs` の `Ghost.Describe` が教材用の例であり、コンパイル時の型で切り替わる動作は `Bandit` と同じです（練習3(c)）。オブジェクト生成の `new` 演算子とは別物で、この教材で書く必要はありません。

### object クラスと ToString の override

基底を明示しないクラスは暗黙に **`System.Object`**（**`object`**）を継承し、値型も `System.ValueType` 経由で `object` 階層に属します。`object` の `public virtual string ToString()` は `Console.WriteLine(enemy)`・`$"{enemy}"`・Unity の `Debug.Log(enemy)` の内部で呼ばれます。`public override string ToString() => Describe();` のように `override` すれば任意の書式で表示できます（第5章 `Vec2` と同じ仕組みです）。

> **練習（第3節）**: `Practice.cs` の練習3（`virtual` / `override` / `base.`・`ToString()`・`new` 隠ぺいの確認）を解き、`dotnet run -- p3` で確認してください。

---

## 4. 抽象クラスと抽象メンバー（abstract）

剣や弓の共通基底 `Weapon` のように、単体でインスタンス化する意味がなく派生クラスの土台としてのみ使う基底クラスには **`abstract`** を付けます。

```csharp
public abstract class Weapon
{
    public abstract int Damage { get; }             // 本体なし。非抽象の派生クラスで override が必須
    public string Describe() => $"攻撃力 {Damage}"; // 実装を持つ通常のメンバーも書ける
}

public class Sword : Weapon
{
    public override int Damage => 10;               // 書き忘れると CS0534 エラー
}
```

**抽象クラス**（`abstract class`）は `new Weapon()` と直接インスタンス化できません（CS0144）。**抽象メンバー**は暗黙に `virtual` で、非抽象の派生クラスでの `override` をコンパイル時に強制します（未実装は CS0534）。`virtual` が「任意の置き換え」であるのに対し、`abstract` は「必須の実装」であり、実装漏れをコンパイル時に検出できます（練習4の `PracticeWeapon`）。

> **練習（第4節）**: `Practice.cs` の練習4（`abstract` クラスと抽象メンバーの実装）を解き、`dotnet run -- p4` で確認してください。

---

## 5. 実行時の型検査と型変換（is・as・キャスト）

基底クラス型の変数から特定の派生クラス固有のメンバーを使いたいときは、**`is` 演算子**で実行時の型を検査します。

```csharp
foreach (Enemy e in enemies)
{
    if (e is Boss boss)
    {
        Console.WriteLine($"{boss.Name} 怒り: {boss.IsEnraged}");
    }
}
```

| 構文 | 動作と注意点 |
|---|---|
| `e is Boss` | `e` が `null` でなく、実行時の型が `Boss` またはその派生なら `true` |
| `e is Boss boss` | **宣言パターン**。`true` のとき同じ参照を `Boss` 型変数 `boss` に束縛 |
| `Boss boss = e as Boss;` | **`as` 演算子**。変換不可または `null` なら例外を投げず `null` を返す（使用前に `null` チェック必須） |
| `Boss boss = (Boss)e;` | **キャスト**。変換不可なら実行時に `InvalidCastException`（`null` は `null` のまま） |

### 型分岐（is）とポリモーフィズム（override）の使い分け

```csharp
int total = 0;
foreach (Enemy e in enemies)
{
    if (e is Golem) total += 12;
    else if (e is Mimic) total += 15;
    else total += 5;
}
```

このように種類ごとの計算を `is` の連鎖で書くと、新しい敵を増やすたびに全箇所の分岐を足す必要があり、1箇所でも漏れるとエラーも警告も出ず `else` で誤計算されます。種類ごとの値や処理の切り替えは `virtual`/`override` を使って `total += e.AttackPower;` の1行で書くほうが安全です（演習4）。`is` は「ボス戦のときだけ専用 HP バーを出す」のように特定の1種類へ特別な UI・演出を行う場面に絞ります。

> **練習（第5節）**: `Practice.cs` の練習5（`is` / `as` による実行時の型検査）を解き、`dotnet run -- p5` で確認してください。

---

## 6. インターフェースの定義と実装

爆弾の範囲攻撃で、敵だけでなく木箱や壁にもまとめてダメージを与えたいとします。木箱に `Enemy` を継承させると `AttackPower` など敵専用メンバーが混入し、単一継承の制約により別の基底を持つクラスは継承自体ができません。継承関係のない異なる型どうしに共通の能力（操作のまとまり）を持たせるときに使うのが**インターフェース**（`interface`）です。

### 定義・実装と多態的な処理

インターフェースは実装する型が備えるべきメンバーの契約（シグネチャ）だけを定めます（C で関数ポインタ型だけを並べた構造体に近い役割です）。先頭に `I` を付けるのが C# の命名規約です。

```csharp
public interface IDamageable              // Types.cs での定義
{
    void TakeDamage(int damage);          // 本体なし・既定で public のため修飾子は省略
    bool IsDead { get; }                  // 読み取り可能な bool プロパティを要求
}

public class BreakableWall : IDamageable  // クラスでの実装（継承と同じ : を使用）
{
    public bool IsDead { get; private set; }             // get の契約を満たしつつ private set を追加

    public void TakeDamage(int damage)                   // インターフェース実装に override は付けない
    {
        if (damage >= 50)
        {
            IsDead = true;
        }
    }
}

List<IDamageable> targets = new List<IDamageable>();
targets.Add(new Golem());                 // Enemy 経由で IDamageable を実装
targets.Add(new BreakableWall());         // Enemy と無関係だが IDamageable を実装
foreach (IDamageable t in targets)
{
    t.TakeDamage(60);                     // 実行時の型に応じた実装が動的ディスパッチで呼ばれる
    Console.WriteLine(t.IsDead);          // ゴーレムは False（Hp 30）、壁は True
}
```

インターフェースはインスタンスフィールドを持てず、`new IDamageable()` のように直接生成もできません（CS0144）。実装漏れはエラー CS0535 でコンパイル時に検出されます。`IDamageable` 型変数からアクセスできるのは `TakeDamage` と `IsDead` に限られ、`t.Name` は CS1061 になります（演習6・7。C# 8 以降のデフォルト実装はこの教材では扱いません）。

### 継承との併用・使い分け

クラスは単一の基底クラスを継承しながら、インターフェースをいくつでも同時実装できます（**多重実装**）。`:` の直後に基底クラスを1つ書き、続けてインターフェースを `,` 区切りで並べます（例: 演習9の `public class Troll : Enemy, ITickable` は `List<Enemy>` にも `List<ITickable>` にも入れられます）。

| 比較項目 | 基底クラス（継承） | インターフェース |
|---|---|---|
| 1つのクラスが持てる数 | 最大1つ（単一継承） | いくつでも可能（多重実装） |
| フィールド・共通実装 | 持てる（派生へ引き継ぎ） | 基本形では持たない（各クラスで実装） |
| 適した関係 | 同じ種類（敵）の共通部分を集約し差分を変える場面 | 異なる種類に共通の能力（ダメージを受ける等）を持たせる場面 |
| ゲームでの例 | `Enemy` と `Golem`・`Boss` | `IDamageable`、`IInteractable`、`ITickable` |

> **練習（第6節）**: `Practice.cs` の練習6（インターフェースの実装と統一処理）を解き、`dotnet run -- p6` で確認してください。

---

## 7. Unity ではこう見える

### MonoBehaviour の継承階層とイベント関数

Unity の `public class Player : MonoBehaviour` は継承そのものです。`transform` や `gameObject` を宣言なしで使えるのは基底クラス `Component` から引き継いでいるためです。

| クラス | 主なメンバー |
|---|---|
| `UnityEngine.Object` | `name` など |
| `Component`（`Object` を継承） | `transform`、`gameObject`、`GetComponent` |
| `Behaviour`（`Component` を継承） | `enabled`（コンポーネントの有効・無効） |
| `MonoBehaviour`（`Behaviour` を継承） | `StartCoroutine`（第15章）など |
| 自作の `Player`（`MonoBehaviour` を継承） | 自分で定義したフィールドとメソッド |

一方、`void Start()` や `void Update()` は `MonoBehaviour` の仮想メソッドの `override` ではありません（`override` を付けると CS0115 になります）。Unity エンジンはスクリプト読み込み時に所定の名前（`Start`・`Update`・`OnTriggerEnter2D` 等）と引数構成を持つメソッドを探し、ライフサイクルのタイミングでメッセージとして呼び出します（修飾子を省いた `private` でも呼ばれる理由です）。これらを**イベント関数**（リファレンス上の「Messages」）と呼びます。`override` のコンパイラ照合が働かないため、`void update()` や `void Updata()` のつづり間違いはエラーも警告も出ず一度も呼ばれません。

### 派生クラスでの Start の拡張と base.Start()

敵の共通基底クラスを作り派生側で `Start` を拡張するときは、基底の `Start` に `virtual`、派生に `override` を付けます。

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
        base.Start();       // 呼び忘れると hp が 0 のまま始まる
        // 飛ぶ敵だけの初期化
    }
}
```

`base.Start();` を呼び忘れると `hp = maxHp;` が走らず `hp` が `0` のまま始まります。また、`override` を省いて `void Start()` と書いた場合も警告 CS0114 が出て Unity は `FlyingEnemy` の `Start` しか呼ばないため、`EnemyBase.Start()` は実行されません。

### 衝突相手に対するインターフェースの取得（TryGetComponent）

弾の命中時に相手が `IDamageable` ならダメージを与える処理は、`TryGetComponent` と組み合わせます（衝突イベントの詳細は第12章）。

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

`TryGetComponent(out IDamageable target)` は第3章の `TryGetValue`・第5章の `out` と同型です。敵も木箱も `: MonoBehaviour, IDamageable` として実装しておけば、`Bullet` は相手の種類を意識せず、後から壊せる壁を追加しても `Bullet` の修正は不要です。

---

## 8. 総合演習

第1節〜第6節の練習問題（`Practice.cs`）を終えたら、総合演習（`Exercises.cs`）に取り組みます。クラス宣言行とメンバーのシグネチャ、および共通型を収めた `Types.cs`（`IDamageable`・`ITickable`・`Enemy`・`Golem`・`Mimic`・`Ghost`）は変更しないでください。

採点プログラムは通常の例外を捕捉して続行しますが、①`override` 内で `base.` を省いた無限再帰による `Stack overflow.`、②演習9の `while` ループで蓄積時間を減らし忘れた無限ループ（`Ctrl+C` で停止）の2つは採点プロセス自体を止めます。

このフォルダ（`part1-csharp/ch06-inheritance-interface/`）で次のコマンドを実行します。全問 ✅ で完了です。

```bash
dotnet run -- p1    # 第1節の練習問題のみ（p1〜p6）
dotnet run -- p     # 練習問題すべて（practice でも可）
dotnet run -- ex1   # 演習1のみ（ex1〜ex9）
dotnet run -- ex    # 総合演習すべて（exercises でも可）
dotnet run          # 練習問題＋総合演習のすべて
```

### 難易度別の演習一覧

| 演習 | 難易度 | 内容 | 主に使う知識 |
|---|---|---|---|
| 1 | ★☆☆ | コウモリのクラス（`Bat`） | 第1節（継承と `: base(...)`） |
| 2 | ★☆☆ | 鎧を着た敵（`ArmoredEnemy`） | 第3節（`TakeDamage` の `override` と `base.`、第4章ガード条件） |
| 3 | ★☆☆ | 怒るボス（`Boss`） | 第3節（プロパティ `AttackPower` の `override` と `IsEnraged`） |
| 4 | ★★☆ | 敵全体の攻撃力の合計（`TotalAttack`） | 第3節・第5節（ポリモーフィズム集計と第5章 `null` チェック） |
| 5 | ★★☆ | 怒り状態のボスを数える（`CountEnragedBosses`） | 第5節（`is Boss boss` 宣言パターンと `null` チェック） |
| 6 | ★★☆ | 壊せる木箱（`Crate`） | 第6節（`IDamageable` の実装） |
| 7 | ★★☆ | 爆弾の範囲攻撃（`HitAll`） | 第6節（`List<IDamageable>` 一括処理と攻撃前後の状態比較） |
| 8 | ★★★ | 盾を持った敵（`ShieldEnemy`） | 第3節の `override` と `base.`、初期状態の設計（第4章復習） |
| 9 | ★★★ | 自然に回復するトロール（`Troll`） | この章全体（継承＋複数インターフェース、`protected` な `Hp` 更新） |

### 演習2・演習7 を書く前に

- **演習2（第4章の復習）**: 「`damage <= 0` なら何もしない」と「`damage - Armor` が 1 未満なら 1 にする」の順を逆にすると `TakeDamage(0)` でも 1 ダメージ入ります。`Armor = 3` で `TakeDamage(0)` と `TakeDamage(2)` を手計算してから書いてください（「1 未満なら 1」は `Math.Max` を使わず `if` 文で記述）。
- **演習7**: 戻り値は「この攻撃で新しく倒れた（壊れた）対象の数」です。攻撃前から `IsDead` だった対象は数えないため、攻撃前後どの時点で `IsDead` を確認すべきか整理してから実装します。

### 演習8の動作仕様

演習8の `ShieldEnemy` は最初の1回の有効な攻撃だけを盾で完全に防ぐ敵です。`HasShield` はインスタンスごとに独立しているため、盾兵Aの盾が割れても盾兵Bの `HasShield` は `true` のまま保たれます。

| 時間 | 起きたこと | 起きるべきこと | 理由 |
|---|---|---|---|
| 0 秒 | 盾兵が出現（`new ShieldEnemy("盾兵", 30)`） | `HasShield` は `true`、`Hp` は 30 | 出現時点で盾を構えている仕様のためです |
| 1 秒 | 攻撃力 0 の攻撃（`TakeDamage(0)`） | 何も起きない（`HasShield` は `true`、`Hp` は 30） | 0 以下は無効な攻撃だからです（`Enemy.TakeDamage` と同規則） |
| 2 秒 | 10 ダメージの攻撃（`TakeDamage(10)`） | 盾が壊れて `HasShield` は `false`、`Hp` は 30 のまま | 最初の有効な攻撃を盾が受け止めたためです |
| 3 秒 | もう一度 10 ダメージの攻撃 | `Hp` が 20 になる | 盾を失っているため通常の `Enemy` と同様に減ります |
| 4 秒 | 25 ダメージの攻撃 | `Hp` が 0 になり倒れる | 下限クランプは基底の `Enemy.TakeDamage` に任せます |

書く前に（第4章の復習: 初期状態）、`HasShield` を初期化しなかった場合の既定値が「0 秒」の仕様と一致するかを確認し、どこで初期化すべきかを決めてから実装します。

### 演習9の動作仕様

演習9の `Troll` は時間経過で HP が自動回復する敵です。`ITickable.Tick(float deltaTime)` は前回からの経過時間（秒）を受け取って繰り返し呼ばれます。仕様は①生存中に `deltaTime` を蓄積して 1 秒ごとに `Hp` を 1 回復（端数は持ち越し、上限は `MaxHp` の 40）、②1 以上のダメージで `Hp` が減り蓄積時間も 0 にリセット、③倒れたあとは回復しない、の3点です。

| 時間 | 起きたこと | `Hp` | 蓄積時間 | 理由 |
|---|---|---|---|---|
| 0 秒 | トロール出現（`new Troll()`） | 40 | 0 | 初期状態です |
| 3 秒 | `Tick(3)` | 40 | （満タンで影響なし） | `Hp` は `MaxHp` を超えないため回復しません |
| 3 秒 | `TakeDamage(10)` | 30 | 0 | ダメージを受けたため蓄積時間を 0 に戻します |
| 3.75 秒 | `Tick(0.75)` | 30 | 0.75 | まだ 1 秒未満のため回復しません |
| 4.5 秒 | `Tick(0.75)` | 31 | 0.5 | 合計 1.5 秒に達し 1 回復、端数 0.5 秒を持ち越します |
| 7 秒 | `Tick(2.5)` | 34 | 0 | 合計 3.0 秒に達し 1回の `Tick` で 3 回復します |
| 7.5 秒 | `Tick(0.5)` | 34 | 0.5 | 0.5 秒を蓄積します |
| 7.5 秒 | `TakeDamage(0)` | 34 | 0.5 | 0 以下のダメージは無効扱いのため維持します |
| 8 秒 | `Tick(0.5)` | 35 | 0 | 合計 1.0 秒に達し 1 回復します |
| 8.75 秒 | `Tick(0.75)` | 35 | 0.75 | 0.75 秒を蓄積します |
| 8.75 秒 | `TakeDamage(5)` | 30 | 0 | 1 以上のダメージにより蓄積時間 0.75 秒がリセットされます |
| 9.25 秒 | `Tick(0.5)` | 30 | 0.5 | 0 からやり直しているため回復しません |
| 9.75 秒 | `Tick(0.5)` | 31 | 0 | 合計 1.0 秒に達し 1 回復します |
| 29.75 秒 | `Tick(20)` | 40 | （満タンで影響なし） | `Hp` は `MaxHp` の 40 で止まります |
| 30 秒 | `TakeDamage(100)` | 0 | 0 | `Hp` が 0 になり倒れます |
| 35 秒 | `Tick(5)` | 0 | （回復しない） | 倒れているトロールは回復しません |

実装前に、蓄積時間用の `private float` フィールド、複数回回復用のループ（または商の計算）、`protected set` な `Hp` の更新、`base.TakeDamage` への委譲の4点を整理しておきます。

詰まったときは、①❌ の「あなたの答え」と「正解」を比べ（演習8・9は動作表と照合）、②第3節の仕組みで基底側・派生側のどちらが呼ばれているか追い、③解決しなければ `/hint ch06 練習N` または `/hint ch06 演習N` を使ってください。

---

## 9. よくあるエラー

| エラー・警告 | 意味 | 主な原因と対処 |
|---|---|---|
| `CS7036` | 基底コンストラクタの引数が不足 | 派生コンストラクタに `: base(...)` を書き忘れています |
| `CS0115` | `override` 対象が基底に見つからない | 名前・引数・戻り値の不一致（`MonoBehaviour` の `Start`・`Update` への `override` も該当） |
| `CS0506` | 非仮想メンバーを `override` した | 基底側に `virtual` がありません（例: `Enemy.IsDead`） |
| `CS0114`（警告） | 基底の `virtual` メンバーを `override` なしで隠ぺい | `override` 忘れ。ビルドは通りますが基底型変数から基底実装が呼ばれます（第3節） |
| `CS0108`（警告） | 基底の非仮想メンバーを同名で隠ぺい | 基底の同名メンバーに気づいていません。改名するか基底を `virtual` にします |
| `CS0534` | 抽象メンバーを `override` していない | `abstract` クラス継承時の実装漏れです |
| `CS0535` | インターフェースメンバーを未実装 | 実装漏れ、またはシグネチャ・`public` 指定の不一致です |
| `CS0144` | 抽象クラスやインターフェースを `new` した | 具象クラスをインスタンス化します |
| `CS1061` | コンパイル時の型にメンバーが存在しない | `Enemy e` から `e.IsEnraged` 等を直接参照しています。`is` で検査します（第5節） |
| `CS0266` | 基底型から派生型へ暗黙変換できない | `Enemy e` をそのまま `Golem g = e;` と代入しています |
| `CS0272` | アクセス不可の `set` へ代入した | 外部から `protected set` の `enemy.Hp` を書き換えています |
| `CS0122` | アクセス制限でメンバーを参照できない | クラス外から `protected`・`private` メンバーを使っています |
| `InvalidCastException`（実行時） | キャスト先と実行時の型が非互換 | `(Boss)e` で `e` が別型を指していました。事前に `is` で検査します |

エラーが出ていないのに動作がおかしい場合は、①`base.TakeDamage(...)` や `base.Start()` の呼び忘れ、②警告 CS0114 の見落とし、③`is` 分岐での新敵の書き漏れ、④Unity のイベント関数名（`void update()` 等）のつづり間違いを確認します。

---

## 10. 確認クイズ

演習がすべて ✅ になったら、実行せずに答えを考えてから解答を開いてください（`Golem`・`Mimic` は `Types.cs` のクラスです）。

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

`108` です。スライムは `30 - 9 = 21`、ゴーレムは `Golem.TakeDamage` の動的ディスパッチと `int` 除算 `9 / 2 = 4` で `60 - 4 = 56`、ミミックは未オーバーライドで `40 - 9 = 31` となり、`21 + 56 + 31 = 108` です。
</details>

**Q2.** 次のドラゴン1体だけが入った `List<Enemy>` を演習4の `TotalAttack` に渡すと、いくつが返るでしょうか。意図どおり 50 を返す修正方法も答えてください。

```csharp
public class Dragon : Enemy
{
    public Dragon() : base("ドラゴン", 300) { }
    public int AttackPower => 50;
}
```

<details><summary>答え</summary>

`5` が返ります。`override` がないため隠ぺい（警告 CS0114）になり、`Enemy` 型変数 `e` 経由では `Enemy.AttackPower`（`5`）が選ばれるためです。`public override int AttackPower => 50;` に直すと実行時の型で `50` が返ります。
</details>

**Q3.**（第5章の復習）最後に何が表示されますか。`Boss` は演習3のクラスです。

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

`30 5` です。`e = new Boss(...)` で書き換わるのは仮引数 `e` だけで呼び出し元の `s` はスライム（`Enemy`）を指したままのため、`e.TakeDamage(150)` も新しいボスにしか影響しません（第5章 第3節）。
</details>

**Q4.** 爆弾の爆発で、敵・木箱・プレイヤーすべてにダメージを与えたいとします。共通の基底クラス `Damageable` を継承させる方法と、インターフェース `IDamageable` を実装させる方法では、どちらが適しているでしょうか。理由も答えてください。

<details><summary>答え</summary>

インターフェース `IDamageable` の実装が適しています。①敵・木箱・プレイヤーは同じ種類ではなく「ダメージを受けられる」能力だけが共通、②単一継承のため既に `MonoBehaviour` や敵の基底を継承していると追加継承できない、③耐久回数や無敵時間など内部実装が大きく異なるため契約だけの共有が適しているためです（第6節）。
</details>

**Q5.** 敵ごとのスコアを返す次のコードについて、設計上の問題点と書き直し方を答えてください。

```csharp
public static int ScoreOf(Enemy e)
{
    if (e is Golem) return 300;
    if (e is Mimic) return 500;
    return 100;
}
```

<details><summary>答え</summary>

新しい敵を増やすたびに `if` 分岐を足す必要があり、足し忘れてもエラーや警告にならず既定値 100 になる点が問題です。`Enemy` に `public virtual int Score => 100;` を定義して派生クラスで `override` し、呼び出し側で `e.Score` を直接読む形にします（第5節）。
</details>

**Q6.**（Unity）第7節の `EnemyBase` を継承して次のクラスを書いたとき、ゲーム開始時に何が起きますか。修正方法も答えてください。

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

`hp` が `0` のまま始まり、出現直後に倒れた扱いになるか1発で倒れます。Unity が呼ぶのは `TankEnemy.Start` だけで `base.Start();` を呼んでいないため、`EnemyBase.Start` の `hp = maxHp;` が実行されないからです。`maxHp = maxHp * 3;` の**あとに** `base.Start();` を呼びます（先に呼ぶと 3 倍前の値が `hp` に入ります）。
</details>

---

## まとめ

- `class Golem : Enemy` で基底のメンバーを引き継ぎます（単一継承）。コンストラクタは引き継がれないため、派生側で `: base(...)` を書いて基底側を先に初期化します
- `protected` メンバーは宣言クラス自身と派生クラス内部からのみアクセスできます
- 派生オブジェクトは基底型変数や `List<Enemy>` に入れられますが、アクセス可能なメンバーはコンパイル時の型で決まります
- `virtual` と `override` で実行時の型に応じた実装が呼ばれます（ポリモーフィズム／動的ディスパッチ）。基底側の呼び出しには `base.メソッド名(...)` を使います
- `override` なしの同名メンバーは隠ぺい（警告 CS0114）となり、コンパイル時の型で選ばれるため基底型変数から派生実装が呼ばれません
- `abstract` クラスは直接 `new` できず、抽象メンバーは非抽象の派生クラスで `override` が強制されます
- `is`（`e is Boss boss`）で実行時の型を検査できますが、種類ごとの値や処理の切り替えには `virtual`/`override` を使います
- インターフェースはメンバーの契約を定める型で、継承関係のないクラス群をまとめる場面に適し、単一の基底クラスと複数併用できます
- Unity の `: MonoBehaviour` は継承ですが、`Start`・`Update` は `override` ではなくイベント関数です。敵の基底クラスで拡張するときは基底を `virtual` にし、派生で `override` と `base.Start()` を組み合わせます

次の第7章では、**enum と状態の管理**を扱います。敵が「待機」「追跡」「攻撃」を切り替える仕組みを、`enum` と `switch`（第2章）の組み合わせで実装します。演習9でトロールが蓄積時間をフィールドに保持して `Tick` ごとに状態を進めたのと同じように、「現在の状態」をフィールドで持って条件遷移させる設計を学びます。
