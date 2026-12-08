# 第4章 クラスとオブジェクト（フィールド・メソッド・コンストラクタ・プロパティ）

## 目次

- [この章のゴール](#この章のゴール)
- [0. C との違い](#0-c-との違い)
- [1. クラスとオブジェクト](#1-クラスとオブジェクト)
- [2. インスタンスメソッド](#2-インスタンスメソッド)
  - [メソッド内からの別のメソッド呼び出し](#メソッド内からの別のメソッド呼び出し)
- [3. フィールドの既定値と初期状態](#3-フィールドの既定値と初期状態)
- [4. コンストラクタ](#4-コンストラクタ)
  - [this キーワードによるフィールドの明示](#this-キーワードによるフィールドの明示)
- [5. アクセス修飾子（public と private）](#5-アクセス修飾子public-と-private)
- [6. プロパティ](#6-プロパティ)
  - [自動実装プロパティ](#自動実装プロパティ)
  - [式形式のプロパティ](#式形式のプロパティ)
  - [バッキングフィールドと get・set の実装](#バッキングフィールドと-getset-の実装)
- [7. List によるオブジェクトの管理](#7-list-によるオブジェクトの管理)
  - [foreach の反復変数とオブジェクトの状態変更](#foreach-の反復変数とオブジェクトの状態変更)
  - [最小値を探すときの初期値（第3章の復習）](#最小値を探すときの初期値第3章の復習)
- [8. コレクション型のフィールド](#8-コレクション型のフィールド)
- [9. static メンバー（static とは何だったのか）](#9-static-メンバーstatic-とは何だったのか)
- [10. 命名規則](#10-命名規則)
- [11. Unity ではこう見える（先取り）](#11-unity-ではこう見える先取り)
  - [MonoBehaviour の生成と初期化](#monobehaviour-の生成と初期化)
- [12. 総合演習](#12-総合演習)
  - [演習8 の Cooldown の動作仕様](#演習8-の-cooldown-の動作仕様)
  - [演習9 の Shop の動作仕様](#演習9-の-shop-の動作仕様)
- [13. よくあるエラー](#13-よくあるエラー)
- [14. 確認クイズ](#14-確認クイズ)
- [まとめ](#まとめ)

## この章のゴール

第3章の演習9では敵の距離と HP を別配列で管理していたため、片方だけ並べ替えたり削除したりすると対応がずれてしまいます。データと処理を1つの型にまとめるクラス（Unity の全スクリプトの基本単位）を扱うため、次の6点を目指します。

- クラスを定義し、`new` を使ってそのクラスのオブジェクトを複数生成できる
- フィールド（オブジェクトごとに保持する変数）と、インスタンスメソッド（そのフィールドを読み書きする処理）を書ける
- コンストラクタを定義し、`new` した直後のフィールドの値（オブジェクトの初期状態）を保証できる
- `public`・`private` とプロパティ（`{ get; private set; }` など）を使い、クラス外からの直接書き換えを防げる
- `List<Enemy>` のように、自作クラスのオブジェクトを `List` に格納してまとめて処理できる
- ゲームの仕様から、クラスがどの値をフィールドとして持つべきかを自分で設計できる

---

## 0. C との違い

C の構造体（`struct`）と操作関数を C# のクラスと比べると、構造の対応が見えてきます。

```c
// C
typedef struct { char name[32]; int hp; } Enemy;
void take_damage(Enemy *e, int damage) { e->hp -= damage; }

Enemy slime = { "スライム", 30 };
take_damage(&slime, 10);
```

```csharp
// C#
public class Enemy
{
    public string Name;
    public int Hp;
    public void TakeDamage(int damage) { Hp -= damage; }
}

Enemy slime = new Enemy();
slime.Name = "スライム";
slime.Hp = 30;
slime.TakeDamage(10);
```

| 比べる点 | C | C# |
|---|---|---|
| データをまとめる型 | `struct` | `class`（C# の `struct` との違いは第5章） |
| 操作関数の置き場所 | `struct` 外に書き、ポインタを渡す（`take_damage(&slime, 10)`） | クラスの `{ }` 内に書き、`slime.TakeDamage(10)` で呼ぶ |
| メンバー参照 | `e->hp` のようにポインタ経由で指定 | `Hp` と書くだけで `.` の前のオブジェクトの `Hp` を指す |
| 生成 | 変数宣言または `malloc` | `new Enemy()` で確保し、既定値やコンストラクタで初期化 |
| メモリ解放 | 自分で `free` を呼ぶ | 記述不要。辿れなくなったオブジェクトはガベージコレクションが自動回収 |
| アクセス制御 | 全メンバーにどこからでもアクセス可 | メンバーごとに `public` / `private` で制限可 |

`slime.TakeDamage(10)` は C の `take_damage(&slime, 10)` に相当します。C では対象ポインタを第1引数で明示していましたが、C# では `.` の前の `slime` が暗黙的に渡されます。

---

## 1. クラスとオブジェクト

**クラス**は、関連するデータ（**フィールド**）とそれを扱う処理（メソッド）を1つの型にまとめた定義です。C の `typedef struct { ... } Enemy;` と同様、クラスを定義しただけではメモリ上に実体は作られず、`new` 演算子で生成した実体を**オブジェクト**（または**インスタンス**）と呼びます。

```csharp
public class Enemy
{
    public string Name;   // オブジェクトごとに1つずつ持つ変数（フィールド）
    public int Hp;
}

Enemy slime = new Enemy();
slime.Name = "スライム";
slime.Hp = 30;
Enemy goblin = new Enemy();
goblin.Name = "ゴブリン";
goblin.Hp = 50;

slime.Hp -= 10;
Console.WriteLine($"{slime.Hp} {goblin.Hp}");   // 20 50（別々のメモリ領域）
```

クラス定義により `Enemy` を `int` や `string` と同じく型名として使えるようになります（`public` は第5節）。メンバーへは C の構造体と同じ `.` 演算子でアクセスします。1つのクラスからオブジェクトはいくつでも生成でき、それぞれ独立したフィールド領域を持つため、`slime.Hp` を減らしても `goblin.Hp` は変わりません。

> **練習（第1節）**: `Practice.cs` の練習1（クラスの定義と `new`・フィールドの読み書き）を解き、`dotnet run -- p1` で確認してください。

---

## 2. インスタンスメソッド

クラス内に `static` を付けずに定義したメソッドを**インスタンスメソッド**と呼びます。呼び出し時に `.` の前に指定したオブジェクトに結び付いて実行され、そのオブジェクトのフィールドを直接読み書きできます。

```csharp
public class Enemy
{
    public int Hp;

    public void TakeDamage(int damage)
    {
        Hp -= damage;
        if (Hp < 0)
        {
            Hp = 0;
        }
    }

    public bool IsAlive()
    {
        return Hp > 0;
    }
}

Enemy slime = new Enemy { Hp = 30 };
Enemy goblin = new Enemy { Hp = 50 };
slime.TakeDamage(10);
goblin.TakeDamage(60);
Console.WriteLine($"{slime.IsAlive()} {goblin.IsAlive()}");   // True False
```

`TakeDamage` の定義はクラス内に1つだけですが、メソッド内の `Hp` がどのオブジェクトを指すかは呼び出し時の `.` の前（`slime` か `goblin` か）で決まります。

### メソッド内からの別のメソッド呼び出し

インスタンスメソッドの中から、同じクラスの別メソッドや引数で受け取った他オブジェクトのメソッドを呼び出せます。

```csharp
public void Attack(Enemy target)
{
    if (IsAlive())               // 自分（呼び出し元オブジェクト）の IsAlive を呼ぶ
    {
        target.TakeDamage(5);    // 引数で受け取った相手オブジェクトの TakeDamage を呼ぶ
    }
}
```

`.` なしで `IsAlive()` と書くと呼び出し元自身のメソッドが動き、`target.TakeDamage(5)` で相手の `Hp` が減ります。総合演習1では `Pay` から自身の `CanAfford` を呼ぶ際にこの形を使います。

> **練習（第2節）**: `Practice.cs` の練習2（インスタンスメソッドとメソッド間呼び出し）を解き、`dotnet run -- p2` で確認してください。

---

## 3. フィールドの既定値と初期状態

`new` 直後に各フィールドへ入っている値の組を**初期状態**と呼びます。明示的に代入していないフィールドには、型ごとの**既定値**（default value）が入ります（第3章の配列要素と同じ規則です）。

| 型 | 既定値 |
|---|---|
| `int` や `float` などの数値型 | `0`（`float` は `0f`） |
| `bool` | `false` |
| `string` やクラス型・配列型 | `null`（どのオブジェクトも指していない状態。第5章で詳述） |

C の `malloc` のような不定値にはなりませんが、ローカル変数と違って代入漏れがコンパイルエラー（CS0165）にならず、`0` や `null` のまま実行されます。「レベルが `0` で始まる」「出現直後の HP が `0` で即死扱いになる」といったバグはこの初期化漏れから起きます。

生成と初期値設定には、次の簡潔な書き方もよく使われます（いずれも実行内容は `new Enemy()` の生成と代入と同じです）。

```csharp
Enemy slime = new Enemy { Name = "スライム", Hp = 30 };   // オブジェクト初期化子
var goblin = new Enemy();                                  // var による型推論（第3章）
Enemy bat = new();                                         // ターゲット型の new 式（C# 9）
```

> **練習（第3節）**: `Practice.cs` の練習3（フィールドの既定値と初期状態）を解き、`dotnet run -- p3` で確認してください。

---

## 4. コンストラクタ

**コンストラクタ**は、`new` でオブジェクトを生成した直後に1回だけ自動で実行される特殊なメンバーです。必須の値を引数で受け取ることで、代入漏れのない初期状態をコンパイル時に保証できます。

```csharp
public class Enemy
{
    public string Name;
    public int MaxHp;
    public int Hp;

    public Enemy(string name, int maxHp)
    {
        Name = name;
        MaxHp = maxHp;
        Hp = maxHp;   // 「出現時は HP 満タン」を初期状態で保証
    }
}

Enemy slime = new Enemy("スライム", 30);   // Name: "スライム", MaxHp: 30, Hp: 30
Enemy err = new Enemy();                   // コンパイルエラー CS7036: 引数が不足
```

コンストラクタは「クラス名と同名」「戻り値の型を書かない（`void` も不可）」の2点で通常のメソッドと区別されます。

コンストラクタを1つも定義しないクラスには、コンパイラが引数なしの `public` コンストラクタ（**既定のコンストラクタ**）を自動生成します。一方、自分で1つでも定義すると既定のコンストラクタは生成されなくなり、上の `new Enemy()` のように必須引数の渡し忘れをコンパイル時に検出できます。引数なし生成も許したい場合は、引数なしのコンストラクタを明示的に書き加えます。

### this キーワードによるフィールドの明示

`private` フィールドを小文字で始めると（第10節）、フィールドと引数が同名になることがあります。

```csharp
public class Cooldown
{
    private float duration;
    public Cooldown(float duration)
    {
        this.duration = duration;   // this.duration がフィールド、右辺が引数
    }
}
```

`this` は実行中のメンバーが処理対象としているオブジェクト自身を指します。`this.` を付け忘れて `duration = duration;` と書くと引数自身への再代入になり、フィールドは `0f` のまま残るうえコンパイルエラーではなく警告（CS1717）にとどまるため見落としがちです。同名の場面では必ず `this.` を付けてください。

> **練習（第4節）**: `Practice.cs` の練習4（コンストラクタと `this`）を解き、`dotnet run -- p4` で確認してください。

---

## 5. アクセス修飾子（public と private）

**アクセス修飾子**は、クラスやメンバーへアクセスできるコードの範囲を指定するキーワードです。

| 書き方 | アクセスできる範囲 |
|---|---|
| `public` | どのクラスのコードからでもアクセス可能 |
| `private` | そのクラスの `{ }` の中からだけアクセス可能 |
| 修飾子を省略 | クラスのメンバー（フィールド・メソッド・プロパティなど）では `private` と同じ |

```csharp
public class Inventory
{
    private Dictionary<string, int> items = new Dictionary<string, int>();
    public void Add(string name, int count)
    {
        items[name] = count;         // Inventory 内部のためアクセスできる
    }
}

Inventory bag = new Inventory();
bag.Add("薬", 3);                    // Add は public のため外部から呼べる
bag.items["薬"] = 999;               // コンパイルエラー CS0122: items は private
```

`items` を `private` にするのはデータの整合性を保つ範囲を限定するためです。`public` だとどのスクリプトからでも負の個数を書き込んだり `Dictionary` ごと差し替えたりできますが、`private` なら変更箇所がクラス内部に限られ、不正値の原因調査もその範囲へ絞れます。この原則から**フィールドは基本的に `private`、外部へ公開するメソッドやプロパティだけを `public` にします**（Unity で修飾子を省いた `int hp;` も `private` です）。

> **練習（第5節）**: `Practice.cs` の練習5（アクセス修飾子 `public` / `private`）を解き、`dotnet run -- p5` で確認してください。

---

## 6. プロパティ

**プロパティ**は、外部からはフィールドと同じ見た目（`p.Hp`）で読み書きできながら、取得（`get`）と書き込み（`set`）の許可や処理を個別に制御できるメンバーです。`public int Hp;` のままでは UI 表示のため外部公開しつつも `player.Hp = -999;` のような直接代入を防げませんが、プロパティなら「読むのは外部から許可、書き換えはクラス内のメソッド経由に限定」を実現できます。

### 自動実装プロパティ

```csharp
public class Player
{
    public int Hp { get; private set; }

    public Player(int maxHp) { Hp = maxHp; }   // クラス内部のため書き込める

    public void TakeDamage(int damage)
    {
        Hp -= damage;
        if (Hp < 0)
        {
            Hp = 0;
        }
    }
}

Player p = new Player(100);
Console.WriteLine(p.Hp);   // 100（外部から読み取れる）
p.TakeDamage(30);          // メソッド経由で更新
p.Hp = 999;                // コンパイルエラー CS0272: set が private
```

`get`（取得処理の **get アクセサー**）は修飾子省略で `public`、`private set;`（書き込み処理の **set アクセサー**）はクラス内部限定になります。値を実際に保存する非公開フィールドはコンパイラが自動生成します。宣言末尾が `;` ならフィールド、`{ get; ... }` または `=>` ならプロパティです。

| 書き方 | クラス外からの読み取り | クラス外からの書き込み |
|---|---|---|
| `public int Hp;`（フィールド） | 可 | 可 |
| `public int Hp { get; set; }` | 可 | 可 |
| `public int Hp { get; private set; }` | 可 | 不可（クラス内からは可） |
| `public int Hp { get; }` | 可 | 不可（初期化子・コンストラクタ内のみ可） |

### 式形式のプロパティ

値を保存せず、読まれるたびに式を評価して返す読み取り専用プロパティは `=> 式;` で書けます（**式形式のプロパティ**）。

```csharp
public class Enemy
{
    public int Hp;
    public bool IsDead => Hp <= 0;   // get { return Hp <= 0; } の短縮形
}

if (slime.IsDead)   // プロパティなので () を付けずに読む。代入は CS0200 エラー
{
    Console.WriteLine("倒した");
}
```

第2章の `switch` 式の `=>` とは別用途で、メンバー名直後の `=>` は「この式の評価結果を返す」という意味です。引数なし・状態変更なし・計算が軽い属性値はメソッド（`IsAlive()`）ではなくプロパティにするのが一般的です。

### バッキングフィールドと get・set の実装

書き込み時に値を範囲内へ収めるなど独自のチェックを入れたい場合は、`get` と `set` の本体を記述します。

```csharp
private int hp;   // 値を保持する private フィールド（バッキングフィールド）
public int Hp
{
    get { return hp; }
    set
    {
        hp = value;   // value に代入文の右辺が渡される（暗黙のパラメーター）
        if (hp < 0)
        {
            hp = 0;
        }
    }
}
// player.Hp = -50; → set が実行されて value = -50 となり、hp には 0 が入る
```

Unity では `{ get; private set; }` と `=>` が大半を占め、バッキングフィールドによる検証は音量（`0.0f`〜`1.0f`）のように範囲制限が必要な場面で使います。

> **練習（第6節）**: `Practice.cs` の練習6（プロパティ）を解き、`dotnet run -- p6` で確認してください。

---

## 7. List によるオブジェクトの管理

`List<T>` の型引数には自作クラスも指定できます。第3章演習9のように距離と HP を別配列で管理する代わりに `List<Enemy>` へまとめれば、削除や並べ替えをしてもデータどうしの対応がずれません。

```csharp
List<Enemy> enemies = new List<Enemy>
{
    new Enemy("スライム", 30),
    new Enemy("ゴブリン", 50),
    new Enemy("コウモリ", 12),
};

foreach (Enemy e in enemies) { e.TakeDamage(20); }   // 全体攻撃

int dead = 0;
foreach (Enemy e in enemies)
{
    if (e.IsDead)
    {
        dead++;
    }
}
```

### foreach の反復変数とオブジェクトの状態変更

第3章では `foreach (int hp in hps)` の中で `hp = 0;` と書くと CS1656 エラーになりましたが、上では `foreach (Enemy e in enemies)` の中で `e.TakeDamage(20);` を呼んで敵の `Hp` を書き換えています。

クラス型の変数にはオブジェクトのコピーではなくメモリ上の位置を示す**参照**が入るためです。C のポインタに当てはめると、`e` はポインタ変数自体が書き換え不可な `Enemy * const e` に相当します。`e = new Enemy("別", 10);` のように `e` の指す先を変えるのは CS1656 で禁止されますが、`e` が指すオブジェクトのメソッドを呼んで内部のフィールドを変更することは許されます（詳細は第5章「値型と参照型」）。

### 最小値を探すときの初期値（第3章の復習）

演習6では `List<Enemy>` から「生きている敵のうち HP が最小の敵」のインデックスを求めます。最小 HP の初期値を `0` にすると生存敵（HP `1` 以上）で一度も更新されず、`enemies[0].Hp` にすると 0 番目が倒れているときに対象外の `0` が残ります。第3章演習9の `float.PositiveInfinity` に相当する `int.MaxValue` を初期値にし、生存敵だけを `enemies[i].Hp < bestHp`（厳密な `<`）で比較すれば、同値でも小さいインデックスが優先されます（HP が `int.MaxValue` 未満である前提で最初の生存敵により確実に更新されます）。

> **練習（第7節）**: `Practice.cs` の練習7（`List<クラス>` の操作）を解き、`dotnet run -- p7` で確認してください。

---

## 8. コレクション型のフィールド

クラスのフィールドには `List<T>` や `Dictionary<TKey, TValue>` も宣言できます。

```csharp
public class Inventory
{
    private Dictionary<string, int> items = new Dictionary<string, int>();   // フィールド初期化子
    public int CountOf(string name) { ... }
}
```

宣言と同時に初期値を与える `= new Dictionary<string, int>()`（**フィールド初期化子**）は、`new Inventory()` のたびにコンストラクタ本体より先に実行されるため、各オブジェクトが独立した別の `Dictionary` を持ちます。書き忘れると `items` が既定値 `null` のままになり、`items["薬"]` や `TryGetValue` の実行時に `NullReferenceException` で停止します（詳細は第5章）。総合演習7では未登録キーの確認に第3章の `TryGetValue` を活用します。

> **練習（第8節）**: `Practice.cs` の練習8（コレクション型フィールドを持つクラス）を解き、`dotnet run -- p8` で確認してください。

---

## 9. static メンバー（static とは何だったのか）

第1〜3章のメソッドに付いていた `static` 付きのメンバーを**静的メンバー**（static メンバー）、付けないものを**インスタンスメンバー**と呼びます。

| 比べる点 | `static` あり（静的メンバー） | `static` なし（インスタンスメンバー） |
|---|---|---|
| 所属先 | クラスそのものに属し、プログラム全体で1つ | 生成した個々のオブジェクトに属する |
| 呼び出し方 | `クラス名.メンバー名`（例: `Math.Abs(-3)`） | `変数名.メンバー名`（例: `slime.TakeDamage(10)`） |
| `.` なしでインスタンスフィールドを使えるか | 不可（対象オブジェクトが存在しないため） | 可（呼び出されたオブジェクト自身のフィールドを指す） |

`static` フィールドはクラスに1つだけ確保され、全オブジェクトで値を共有します。

```csharp
public class EnemyCounter
{
    public static int TotalSpawned;          // クラス全体で1つだけ存在
    public string Name { get; private set; }

    public EnemyCounter(string name)
    {
        Name = name;
        TotalSpawned++;                      // 生成されるたびに共有カウンタを増やす
    }

    public static void ResetCount() { TotalSpawned = 0; }
}

EnemyCounter a = new EnemyCounter("スライム");
EnemyCounter b = new EnemyCounter("ゴブリン");
Console.WriteLine(EnemyCounter.TotalSpawned);   // 2
EnemyCounter.ResetCount();                      // 0
```

第1〜3章の演習メソッドや `Math.Abs` が `static` だったのは、計算に必要な値をすべて引数で受け取り個々のオブジェクト状態を使わないためです。`static` メソッド内から対象オブジェクトなしでインスタンスメンバー（`TakeDamage(10)` など）を呼ぶと対象が特定できずコンパイルエラー（CS0120）になりますが、引数や `new` で得たオブジェクトに対して `slime.TakeDamage(10)` と明示すれば呼べます（総合演習6の `WeakestAliveIndex` がその例です）。

Unity では特定の GameObject に結び付いた状態を扱うため大半はインスタンスメンバーで書きます。`static` フィールドはシーンをまたいで値が残るため、ステージ切り替え時のリセット忘れによる不具合に注意してください。

> **練習（第9節）**: `Practice.cs` の練習9（`static` メンバー）を解き、`dotnet run -- p9` で確認してください。

---

## 10. 命名規則

C# と Unity では識別子の種類ごとに大文字・小文字を使い分ける**命名規則**が定着しています。コンパイラが強制する文法ではありませんが、標準ライブラリや Unity API がこれに沿っているため名前だけで役割を判別できます。

| 対象 | 書き方 | 例 |
|---|---|---|
| クラス・メソッド・プロパティ | 先頭と単語の区切りを大文字（PascalCase） | `Enemy`、`TakeDamage`、`Hp` |
| `public` フィールド | PascalCase（Unity コンポーネントでは小文字始まりも見られる） | `Name` |
| `private` フィールド | 先頭を小文字、区切りを大文字（camelCase）。`_` や `m_` 接頭の慣習もある | `items`、`duration`、`_hp` |
| 引数・ローカル変数 | camelCase | `damage`、`maxHp` |

`bool` 型のフィールドやプロパティには `IsDead`、`CanJump`、`HasKey` のように「はい / いいえ」で答えられる疑問形の名前を付けます。

---

## 11. Unity ではこう見える（先取り）

Unity で作成するスクリプトは、すべてこの章で学んだクラスとして定義します。

```csharp
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] int maxHp = 30;
    public int Hp { get; private set; }
    public bool IsDead => Hp <= 0;

    void Start() { Hp = maxHp; }

    public void TakeDamage(int damage)
    {
        if (IsDead)
        {
            return;
        }
        Hp -= damage;
        if (Hp <= 0)
        {
            Hp = 0;
            Destroy(gameObject);
        }
    }
}
```

| 行 | この章の知識で読むと |
|---|---|
| `public class Enemy : MonoBehaviour` | `MonoBehaviour` を継承（第6章）することで GameObject のコンポーネントになる |
| `[SerializeField] int maxHp = 30;` | 修飾子省略で `private` だが、`[SerializeField]` により Inspector から編集可能（第9章） |
| `public int Hp { get; private set; }` | 外部からは読めるが書き換えは `Enemy` 内部に限られる自動実装プロパティ |
| `public bool IsDead => Hp <= 0;` | 参照のたびに評価する式形式のプロパティ |
| `void Start()` | 開始時に Unity が名前で認識して1回自動実行する**イベント関数**（第6章・第10章） |
| `public void TakeDamage(int damage)` | 弾や剣から `enemy.TakeDamage(10);` で呼ぶ `public` メソッド |
| `Destroy(gameObject);` | この敵の `GameObject` をシーンから破棄（第13章） |

### MonoBehaviour の生成と初期化

`: MonoBehaviour` を付けたクラスは **`new` で生成せず、Unity 側に生成を任せます**。Add Component や `Instantiate`（第9章・第13章）で GameObject へ取り付けられる際に Unity エンジンが内部構造と結び付けて生成するため、`new Enemy()` と書くとどの GameObject にも属さず警告が出力され、`Awake`・`Start`・`Update` などのイベント関数も呼ばれません。そのため `MonoBehaviour` にはコンストラクタを書かず、`Awake` や `Start` で初期化します。

一方、演習8の `Cooldown` のように `MonoBehaviour` を継承しない通常の C# クラスは、`MonoBehaviour` のフィールドとして `new` で生成して使います。

```csharp
public class PlayerDash : MonoBehaviour
{
    Cooldown dashCooldown = new Cooldown(1.5f);

    void Update() { dashCooldown.Tick(Time.deltaTime); }

    public void OnDashPressed()   // 入力処理は第11章
    {
        if (dashCooldown.TryUse())
        {
            // ダッシュする
        }
    }
}
```

毎フレーム呼ばれる `Update` で前フレームからの経過秒数 `Time.deltaTime`（第10章）を `Tick` へ渡し、入力時に `TryUse()` が `true` ならダッシュを実行します。時間計測・使用可否・リセットを `Cooldown` へ閉じ込めることで、`PlayerDash` 側には「使えたらダッシュする」判断だけが残り、他スキルにも `new Cooldown(秒数)` で再利用できます。

---

## 12. 総合演習

各節の練習問題（`Practice.cs`）を終えたら、`Exercises.cs` の総合演習に取り組みます。演習6は第3章の復習のため、`Math.Min` や LINQ を使わずループで実装してください。

```bash
dotnet run -- p1    # 第1節の練習だけ採点（p1〜p9）
dotnet run -- p     # 練習問題をすべて採点（practice も可）
dotnet run -- ex1   # 演習1だけ採点（ex1〜ex9）
dotnet run -- ex    # 総合演習をすべて採点（exercises も可）
dotnet run          # 全問を採点し、小計と合計を表示
```

初回実行時は仮の戻り値のため大半が ❌ になります。実行時例外が出ても採点は止まらず該当行に例外名が表示されます。全項目が ✅ になれば完了です。

| 演習 | 難易度 | 内容 | 使う知識 |
|---|---|---|---|
| 1 | ★☆☆ | 財布（`Wallet`） | フィールドを使うインスタンスメソッド、同クラス内の別メソッド呼び出し |
| 2 | ★☆☆ | 敵のコンストラクタ（`Enemy`） | コンストラクタによる初期状態の設定 |
| 3 | ★☆☆ | 敵がダメージを受ける（`Enemy.TakeDamage`） | 自身のフィールド更新、ガード条件と下限 `0`（第2章） |
| 4 | ★★☆ | 敵の状態プロパティ（`IsDead` / `HpRatio`） | 式形式プロパティ（`=>`）、整数除算とキャスト（第1章） |
| 5 | ★★☆ | プレイヤーの回復（`Player`） | `{ get; private set; }`、上限制御と蘇生禁止 |
| 6 | ★★☆ | 一番弱っている敵を狙う（`WeakestAliveIndex`） | `List<Enemy>`、最小値探索（初期値 `int.MaxValue`、第3章） |
| 7 | ★★☆ | インベントリ（`Inventory`） | `private` な `Dictionary` フィールドと `TryGetValue` |
| 8 | ★★★ | クールダウン（`Cooldown`） | 必要なフィールドを自分で決める時間管理クラス設計 |
| 9 | ★★★ | アイテムショップ（`Shop`） | `Wallet` 連携、在庫・価格の `Dictionary` 管理、`TotalSales` |

### 演習8 の Cooldown の動作仕様

`Cooldown` は「ダッシュ後 `2` 秒間は再使用できない」といった待ち時間を管理します。操作ごとの期待動作は次のとおりです。

| 経過時間 | プレイヤーの操作 | 起きるべきこと | 理由 |
|---|---|---|---|
| `0` 秒 | ダッシュを押す | ダッシュする | 未使用のため待つ理由がない（開始直後に反応しないと操作不能に見える） |
| `0.5` 秒 | もう一度押す | ダッシュしない | `0` 秒の使用から `0.5` 秒しか経っていない |
| `1.0` 秒 | もう一度押す | ダッシュしない | まだ `1` 秒しか経っていない。失敗時に待ち時間をやり直さない（連打するほど使えなくなるため） |
| `2.0` 秒 | もう一度押す | ダッシュする | `2` 秒経過し待ち時間が終了した |
| `2.5` 秒 | もう一度押す | ダッシュしない | `2.0` 秒の使用から新しい待ち時間が始まっている |

ダッシュ用と攻撃用に `Cooldown` を2つ作っても、各オブジェクトが独立したフィールドに経過時間を持つため互いに干渉しません。実装では `new Cooldown(2f)` 直後を「すぐ使える状態（`IsReady == true`）」にしてください。着手前に「①記憶すべきフィールド、②コンストラクタでの初期値、③`IsReady`・`TryUse`・`Tick` の読み書き内容」を日本語で整理してから書き始めます。

### 演習9 の Shop の動作仕様

`Shop` は商品の価格と在庫を管理し、プレイヤーの財布（演習1の `Wallet`）と連携して売買します。`Wallet` に `120` ゴールドがある状態からの時系列動作は次のとおりです。

| 手順 | 呼び出す処理 | 戻り値 | `buyer.Gold` | 該当在庫 | `TotalSales` | 理由 |
|---|---|---|---|---|---|---|
| 1 | `shop.RegisterItem("回復薬", 50, 2)` | — | `120` | `2` | `0` | 価格 `50`、在庫 `2` で登録 |
| 2 | `shop.TryBuy("回復薬", buyer)` | `true` | `70` | `1` | `50` | 在庫・残高とも足り購入成立。在庫 `-1`、売上 `+50` |
| 3 | `shop.TryBuy("回復薬", buyer)` | `true` | `20` | `0` | `100` | 2個目も成立し在庫 `0` |
| 4 | `shop.TryBuy("回復薬", buyer)` | `false` | `20` | `0` | `100` | 在庫 `0` で失敗。財布も売上も不変 |
| 5 | `shop.RegisterItem("鉄の剣", 300, 1)` | — | `20` | `1` | `100` | 価格 `300`、在庫 `1` で登録 |
| 6 | `shop.TryBuy("鉄の剣", buyer)` | `false` | `20` | `1` | `100` | `buyer.Pay(300)` が `false` で失敗。在庫も売上も不変 |
| 7 | `shop.TryBuy("謎の石", buyer)` | `false` | `20` | `0` | `100` | 未登録のため例外を出さず `false` |

在庫が `0` なのに先に `buyer.Pay(price)` を呼ぶと、商品を受け取れないのに所持金だけ減ってしまいます。必ず「登録済みか」「在庫が `1` 以上か」を確認してから `buyer.Pay(price)` を呼んでください。

詰まったときは ❌ 行の差を確認し、演習5の実装済み `TakeDamage` や `Practice.cs` を見直します。それでも解決しない場合は `/hint ch04 練習○` または `/hint ch04 演習○` を利用してください。

---

## 13. よくあるエラー

| エラー | 意味 | よくある原因 |
|---|---|---|
| `CS0120` | オブジェクト指定なしでインスタンスメンバーを使用 | `static` メソッド内で `slime.` なしに `TakeDamage(10)` や `Hp` を書いた |
| `CS0122` | `private` メンバーへクラス外からアクセス | 外部から `private` フィールドやメソッドを参照 |
| `CS0272` | `private set` プロパティへクラス外から代入 | `Player` 外で `player.Hp = 100;` と代入 |
| `CS0200` | 読み取り専用プロパティへ代入 | `IsDead => ...` へ `enemy.IsDead = true;` と代入 |
| `CS7036` | コンストラクタに必要な引数が不足 | 引数ありコンストラクタ定義済みのクラスを `new Enemy()` で生成 |
| `CS1729` | 指定個数の引数を取るコンストラクタが存在しない | `new Enemy("スライム", 30, 5)` のように引数が多すぎる |
| `CS1061` | 指定メンバーが型に存在しない | 名前や大文字・小文字の打ち間違い（`hp` と `Hp` は別名） |
| `CS1717`（警告） | 変数に自身を再代入 | コンストラクタで `duration = duration;`（`this.duration = duration;` に修正） |
| `NullReferenceException`（実行時） | `null` の変数を通してメンバーへアクセス | フィールドの `= new Dictionary<...>()` を書き忘れ（第5章で詳述） |

エラーが出ずに結果が合わない場合は、①コンストラクタでの代入忘れ（既定値 `0` や `null` のまま）、②コンストラクタ内で `int Hp = maxHp;` と型を付けて別ローカル変数を宣言している、③フィールドではなく引数やローカル変数を書き換えている、の3点を確認してください。

---

## 14. 確認クイズ

練習問題と総合演習がすべて ✅ になったら、実行せずに頭の中で結果を追ってから答えを開いてください。

**Q1.** 最後に何が表示されますか。

```csharp
Enemy a = new Enemy("スライム", 30);
Enemy b = new Enemy("スライム", 30);
a.TakeDamage(10);
b.TakeDamage(5);
a.TakeDamage(5);
Console.WriteLine($"{a.Hp} {b.Hp}");
```

<details><summary>答え</summary>

`15 25` です。`a` と `b` はメモリ上で別々のオブジェクトであり独立した `Hp` を持つため、`a.Hp` は `30` → `20` → `15`、`b.Hp` は `30` → `25` になります。
</details>

**Q2.** 次のクラスで `new Shop(100)` と生成したとき、`Gold` の値はいくつになりますか。また、どのように直せばよいでしょうか。

```csharp
public class Shop
{
    public int Gold;
    public Shop(int gold) { gold = gold; }
}
```

<details><summary>答え</summary>

`0` です。`gold = gold;` は両辺とも引数 `gold` を指す再代入であり、フィールド `Gold` は既定値 `0` のまま残ります。`Gold = gold;` と直します（フィールドも小文字 `gold` なら `this.gold = gold;` と書きます）。
</details>

**Q3.** 次の `Player` クラスがあるとき、1〜6の文のうち、`Player` クラスの**外**に書くとコンパイルエラーになるものはどれでしょうか。

```csharp
public class Player
{
    public int Hp { get; private set; }
    public bool IsDead => Hp <= 0;
    public Player(int hp) { Hp = hp; }
    public void TakeDamage(int d) { Hp -= d; }
}
```

1. `Player p = new Player(50);` / 2. `Console.WriteLine(p.Hp);` / 3. `p.TakeDamage(10);`
4. `p.Hp = 100;` / 5. `p.IsDead = true;` / 6. `Player q = new Player();`

<details><summary>答え</summary>

4・5・6がコンパイルエラーになります。4は `set` が `private` のため代入不可（CS0272）、5は式形式プロパティで `set` がなく代入不可（CS0200）、6は引数ありコンストラクタを定義したことで既定の引数なしコンストラクタが生成されないためエラー（CS7036）です。2は `get` が `public`、3はメソッドが `public` のため通ります。
</details>

**Q4.**（第3章の復習）次のメソッドで「一番遠い敵までの距離」を返したいとします（距離はすべて `0` 以上）。正しく動きますか。動かない場合、どのような入力で何が起きますか。

```csharp
public static float FarthestDistance(List<float> distances)
{
    float best = float.PositiveInfinity;
    foreach (float d in distances)
    {
        if (d > best)
        {
            best = d;
        }
    }
    return best;
}
```

<details><summary>答え</summary>

正しく動きません。どんな入力でも `Infinity` が返ります。最大値を探しているのに初期値を正の無限大にしたため、`d > best` が一度も `true` にならず初期値のまま返るためです。最大値探索では `float.NegativeInfinity`（距離 `0` 以上なら `0f`、1件以上保証なら `distances[0]`）、最小値探索では `float.PositiveInfinity` や `int.MaxValue` を初期値にします。
</details>

**Q5.** 次のコードを実行したあと、`enemies[0].Hp` はいくつになっていますか。

```csharp
List<Enemy> enemies = new List<Enemy>();
enemies.Add(new Enemy("スライム", 30));
foreach (Enemy e in enemies)
{
    e.TakeDamage(10);
}
```

<details><summary>答え</summary>

`20` です。反復変数 `e` には敵オブジェクトのコピーではなく参照が入っているため、`e.TakeDamage(10)` で `List` 内の敵オブジェクト自身の `Hp` が減ります（第3章の `foreach (int hp in hps)` との違いは第5章で扱います）。
</details>

**Q6.** シューティングゲームの「弾」をクラスとして設計するとき、1〜6をフィールド・メソッド・式形式のプロパティに分類してください。

1. 弾の速さ / 2. 弾が当たったときの攻撃力 / 3. 1フレーム分進む / 4. 生成されてから何秒たったか / 5. 画面外に出たかどうか（現在位置から判定できる） / 6. 敵に当たる

<details><summary>答え</summary>

- フィールド: 1（速さ）、2（攻撃力）、4（経過時間）— 保存しておかないと後から分からない値
- メソッド: 3（進む）、6（当たる）— 位置・経過時間の更新や相手への `TakeDamage` 呼び出しなど状態を変える処理
- 式形式のプロパティ: 5（画面外かどうか）— 現在位置から読まれるたびに計算できる値

演習8の `Cooldown` の設計でも同じ基準を使います。
</details>

---

## まとめ

- クラスを定義すると新しい型が作られ、`new` で独立したフィールドを持つオブジェクトを生成できます。`static` を付けないインスタンスメソッドは `.` の前のオブジェクトのフィールドを読み書きします
- コンストラクタはクラス名と同名・戻り値型なしで定義し、`new` 時の初期状態を保証します（1つでも定義すると既定の引数なしコンストラクタは自動生成されません）。引数とフィールドが同名のときは `this.` で明示します
- フィールドは基本的に `private`、外部公開するメソッドやプロパティだけを `public` にします（修飾子省略は `private`）。`{ get; private set; }` は外部読み取り専用の自動実装プロパティ、`=> 式;` は参照ごとに評価する式形式プロパティです
- `List<Enemy>` で複数オブジェクトを管理でき、`foreach` の反復変数 `e` は参照を持つためメソッド経由で内部状態を変更できます
- `MonoBehaviour` を継承した Unity スクリプトは `new` で生成せず、`Awake` や `Start` で初期化します

次の第5章では**値型と参照型**および **`null`** を扱い、① `foreach` で `int` 配列要素は書き換えられないのに `Enemy` の状態は変えられる理由、②配列代入でコピーにならない挙動との結び付き、③ `NullReferenceException` の仕組みを C の構造体コピーとポインタに対応づけて説明します。
