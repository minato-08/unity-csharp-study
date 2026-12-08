# 第5章 値型と参照型、null

## 目次

- [この章のゴール](#この章のゴール)
- [0. C との違い](#0-c-との違い)
- [1. 値型と参照型: 変数が保持する値の違い](#1-値型と参照型-変数が保持する値の違い)
- [2. 代入したときにコピーされるもの](#2-代入したときにコピーされるもの)
  - [値型と参照型の代入](#値型と参照型の代入)
  - [struct の代入](#struct-の代入)
  - [配列と List の代入](#配列と-list-の代入)
- [3. メソッドの引数渡し](#3-メソッドの引数渡し)
  - [参照型の引数と変更・再代入](#参照型の引数と変更再代入)
  - [参照渡し（ref と out）](#参照渡しref-と-out)
- [4. struct 型プロパティの書き換えと CS1612](#4-struct-型プロパティの書き換えと-cs1612)
  - [class と struct の使い分け](#class-と-struct-の使い分け)
- [5. foreach の反復変数と参照型・値型](#5-foreach-の反復変数と参照型値型)
- [6. == 演算子による比較](#6--演算子による比較)
  - [string の等価比較と不変性](#string-の等価比較と不変性)
- [7. null と NullReferenceException](#7-null-と-nullreferenceexception)
  - [null になる場面と NullReferenceException](#null-になる場面と-nullreferenceexception)
  - [null チェックと演算子（?. / ??）](#null-チェックと演算子--)
  - [値型と null](#値型と-null)
- [8. null を返す検索メソッド](#8-null-を返す検索メソッド)
- [9. Unity ではこう見える](#9-unity-ではこう見える)
  - [transform.position の部分変更](#transformposition-の部分変更)
  - [Inspector で未設定の参照フィールド](#inspector-で未設定の参照フィールド)
  - [Destroy したオブジェクトと null](#destroy-したオブジェクトと-null)
- [10. 総合演習](#10-総合演習)
  - [難易度別の演習一覧](#難易度別の演習一覧)
  - [演習7 を書く前に（第4章の復習）](#演習7-を書く前に第4章の復習)
  - [演習8の動作仕様](#演習8の動作仕様)
  - [演習9の動作仕様](#演習9の動作仕様)
- [11. よくあるエラー](#11-よくあるエラー)
- [12. 確認クイズ](#12-確認クイズ)
- [まとめ](#まとめ)

## この章のゴール

この章を終えたとき、次の5点を自力で行えるようになることを目指します。

- `int`・`Vec2`（値型）と `Enemy`・配列（参照型）で、代入時にコピーされる内容の違いを説明できること
- メソッド呼び出しで、呼び出し元のどのデータを変更でき、どの変数を変更できないかを判断できること
- `transform.position.x = 5f;` がコンパイルエラーになる機構を説明し、正しく書き直せること
- `null` の意味を説明し、`NullReferenceException` の発生行を特定して適切な `null` チェックを書けること
- 独立して保持したいデータを複製するとき、どこまで新しく作り直す必要があるかを判断できること

第4章までに先送りしていた3つの現象——`foreach` で `int` 要素は書き換えられないのに `Enemy` の HP は減らせる点（第3章・第4章）、配列を代入しても要素が複製されない点（第3章）、参照型フィールドの `= new Dictionary<...>()` 忘れで `NullReferenceException` になる点（第4章）——はいずれも、変数がデータ本体を持つか参照を持つかという共通の仕組みから生じています。C 言語の構造体とポインタの知識をそのまま対応づけて理解できます。

---

## 0. C との違い

C では、構造体本体を変数に直接持たせるかポインタで間接的に指すかを、変数宣言のたびに書き分けます。

```c
// C
typedef struct { int hp; } Enemy;

Enemy a = { 30 };
Enemy b = a;                        // 構造体の中身がまるごとコピーされる
b.hp = 10;                          // a.hp は 30 のまま

Enemy *p = malloc(sizeof(Enemy));
p->hp = 30;
Enemy *q = p;                       // アドレスだけがコピーされ、p と q は同じ構造体を指す
q->hp = 10;                         // p->hp も 10 になる
```

C# ではこの選択を**型を定義するときに1回だけ**行います。`struct` は値本体を直接保持し、`class` はオブジェクトの所在（参照）を保持します。使う側では `*` や `->` を書かず、どちらも `.` でアクセスします。C# の参照は、ポインタ演算を禁じ `*`・`->` を省いた型安全なポインタに相当します。

| 比較項目 | C | C# |
|---|---|---|
| 本体か所在か | 変数ごとに `Enemy a` か `Enemy *p` を選択 | 型ごとに決定（`struct`・数値型・`bool` は値型、`class`・配列・`string` は参照型） |
| メンバーアクセス | 本体は `a.hp`、ポインタは `p->hp` | どちらも `a.Hp`（見た目で区別できないため型定義で確認） |
| 未参照状態 | `NULL` | `null`（原則として参照型の変数のみ） |
| 未参照アクセス | 未定義動作（クラッシュや不正値のまま継続） | 必ず `NullReferenceException` で該当行にて中断 |
| ポインタ演算 | `p + 1` が可能 | 安全な通常コードでは不可 |
| メモリ解放 | `free` を明示呼び出し | ガベージコレクションが自動回収（第4章） |

---

## 1. 値型と参照型: 変数が保持する値の違い

C# の型は、変数（およびオブジェクト内のフィールド領域）が何を保持するかによって値型と参照型の2種類に分かれます。

| 種類 | 変数が保持するもの | C での対応 | 代表的な型 |
|---|---|---|---|
| **値型** | データ本体（値そのもの） | `int x`、`Enemy a` | `int`、`float`、`bool`、`char`、自作の `struct`、Unity の `Vector2`・`Vector3`・`Color` |
| **参照型** | オブジェクト本体の所在（**参照**） | `Enemy *p` | 自作の `class`、配列、`string`、`List<T>`、`Dictionary<TKey, TValue>`、Unity の `GameObject`・`Transform`・`MonoBehaviour` 派生クラス |

```csharp
int hp = 30;                               // 変数 hp の領域に値 30 そのものが入る
Enemy slime = new Enemy("スライム", 30);    // ヒープ上の別領域に Enemy 本体を確保し、slime には参照だけが入る
```

参照型のオブジェクト本体は `new` 時にヒープ上の別領域へ確保され（C の `malloc` に相当）、`Name`・`MaxHp`・`Hp` は参照先の本体に格納されます。ある型が値型か参照型かは定義で判別でき（`struct` なら値型、`class` なら参照型）、VS Code で型名にカーソルを合わせれば確認できます。

> **練習（第1節）**: `Practice.cs` の練習1（値型と参照型の区別）を解き、`dotnet run -- p1` で確認してください。

---

## 2. 代入したときにコピーされるもの

代入文 `b = a;` は値型でも参照型でも「変数 `a` が保持している内容を `b` へコピーする」処理です。結果が異なるのは、変数に入っている内容が「データ本体」なのか「参照」なのかの違いによります。

### 値型と参照型の代入

```csharp
// 値型: データ本体がコピーされ、a と b は独立する（C の int と同じ）
int a = 10;
int b = a;
b = 20;
Console.WriteLine(a);                  // 10

// 参照型: 参照だけがコピーされ、x と y は同じオブジェクトを指す（C の Enemy *y = x; と同じ）
Enemy x = new Enemy("スライム", 30);
Enemy y = x;
y.TakeDamage(10);                      // 共有しているスライムの Hp を減らす
Console.WriteLine(x.Hp);               // 20
```

ゲーム開発ではこの参照共有を意図的に活用します。狙っている敵を `Enemy target = slime;` と保持すれば、`target` 経由のダメージがそのまま `slime` 本体の HP に反映されます。代入のたびに敵が複製されてはステージ上の敵が倒れない不具合になるためです（演習8のタレット）。

### struct の代入

`struct` を定義すると値型になります（`Types.cs` の `Vec2`）。代入時は C の構造体代入と同じく全フィールドが丸ごとコピーされます。

```csharp
public struct Vec2
{
    public float X;
    public float Y;

    public Vec2(float x, float y)
    {
        X = x;
        Y = y;
    }
}

Vec2 p = new Vec2(1f, 2f);   // struct の new はヒープ確保せず、p の領域の X, Y を初期化するだけ
Vec2 q = p;                  // X と Y が丸ごと q へコピーされる
q.X = 5f;                    // p は独立した領域を持つため p.X は 1 のまま
Console.WriteLine(p.X);      // 1
```

`Enemy` と `Vec2` はどちらも `.` でアクセスするため見た目だけでは区別できません。変更が別変数へ波及するか判断するときは、型定義が `class` か `struct` かを確認します。

### 配列と List の代入

第3章で配列を代入しても要素が複製されない理由は、配列が参照型だからです。要素が値型（`int`）でも配列本体はメモリ上に1つしか存在しないため、参照コピー経由の変更が元の変数にも現れます。`List<T>` や `Dictionary<TKey, TValue>` も参照型で同じ挙動を示します。

```csharp
int[] arr = { 1, 2, 3 };
int[] other = arr;           // 配列への参照だけがコピーされる
other[0] = 99;
Console.WriteLine(arr[0]);   // 99
```

独立した配列が必要なときは、`new int[arr.Length]` で同じ長さの新配列を確保し、`for` ループで要素を1つずつコピーします（練習2・演習1）。

> **練習（第2節）**: `Practice.cs` の練習2（代入とコピー）を解き、`dotnet run -- p2` で確認してください。

---

## 3. メソッドの引数渡し

修飾子のない C# の引数はすべて値のコピーを渡す**値渡し**です（第1章）。参照型では「参照のコピー」が渡されます（C でポインタを値渡ししたときと同じ動作です）。

### 参照型の引数と変更・再代入

仮引数と呼び出し元が同じオブジェクトを指すため、仮引数を通したメンバー変更は呼び出し元へ反映されます（C の `void hit(Enemy *e)` に相当）。一方で、仮引数そのものに別のオブジェクトや `null` を再代入しても、書き換わるのはメソッド内の独立した変数だけであり、呼び出し元の変数は変わりません（C の `void replace(Enemy *e) { e = malloc(...); }` と同じです）。

```csharp
static void Hit(Enemy e)
{
    e.TakeDamage(5);              // 共有オブジェクトを変更
}

static void Replace(Enemy e)
{
    e = new Enemy("ボス", 500);   // 仮引数 e の参照だけを上書き
}

Enemy s = new Enemy("スライム", 30);
Hit(s);
Console.WriteLine(s.Hp);          // 25（呼び出し元のスライムに反映）
Replace(s);
Console.WriteLine(s.MaxHp);       // 30（s は引き続きスライムを指している）
```

| メソッド内での操作 | 呼び出し元への影響 | 理由 |
|---|---|---|
| 参照型仮引数に対し `e.Hp = 0;` / `e.TakeDamage(5);` | 変わります | `e` と呼び出し元が同じオブジェクトを指しているためです |
| 参照型仮引数に対し `e = new Enemy(...);` / `e = null;` | 変わりません | 書き換わるのは仮引数 `e` だけで、呼び出し元は別領域だからです |
| 値型仮引数 `int n` に対し `n = 0;` | 変わりません | `n` には値のコピーが入っているためです（第1章） |
| `struct` 仮引数 `Vec2 v` に対し `v.X = 0f;` | 変わりません | `v` には `struct` 本体のコピーが入っているためです |

### 参照渡し（ref と out）

C で `int *` を渡して呼び出し元の変数自体を書き換える処理は、C# では変数の格納場所そのものを渡す**参照渡し**（**`ref`**・**`out`**）で表現します。

```csharp
static void AddScore(ref int score, int points)
{
    score += points;          // 呼び出し元の変数 total そのものが書き換わる
}

int total = 0;
AddScore(ref total, 100);     // total は 100 になる
```

| 構文 | ルールと用途 |
|---|---|
| `ref int score` | 呼び出し元の変数を直接読み書きします。呼び出し前の初期化と、呼び出し側での `ref` 明示が必須です |
| `out int price` | 書き込み専用です（第3章 `TryGetValue`）。呼び出し前の初期化は不要ですが、メソッド終了前に必ず値を代入する義務があります |

参照型に `ref` を付ければ再代入も呼び出し元へ反映できます。Unity では `Physics.Raycast(ray, out RaycastHit hit)` のように `out` が頻出します（第12章）。この章では「`ref`・`out` が付いた引数は呼び出し元の変数自体を書き換えられる」と読み取れるようにしておきます。

> **練習（第3節）**: `Practice.cs` の練習3（メソッドの引数渡し）を解き、`dotnet run -- p3` で確認してください。

---

## 4. struct 型プロパティの書き換えと CS1612

`struct` 型のプロパティを部分変更しようとすると、Unity 開発で頻出するコンパイルエラー **CS1612** が発生します（`Types.cs` の `Transform2D`）。

```csharp
public class Transform2D
{
    public Vec2 Position { get; set; }
}

Transform2D t = new Transform2D();
t.Position.X = 5f;       // CS1612 エラー

Vec2 pos = t.Position;   // 1. get で現在位置のコピーをローカル変数に取り出す
pos.X = 5f;              // 2. ローカル変数の X を書き換える（Y は元のまま）
t.Position = pos;        // 3. set で書き戻す（練習4・演習3）
```

`Position` はプロパティのため、読み取り時に `get` アクセサーが呼ばれます（第4章）。`Vec2` は値型（`struct`）なので、`get` が返すのは `t` 内部のフィールドそのものではなく**値の一時的なコピー**です。仮に `t.Position.X = 5f;` を許しても即座に破棄されるコピーが変わるだけで `t.Position` は変化しないため、コンパイラは CS1612 として禁止しています。

同じエラーは、`struct` を要素に持つ `List<Vec2>` のインデクサー（`points[0].X = 5f;`）でも発生します。インデクサーも要素のコピーを返すため、同様に `Vec2 first = points[0]; first.X = 5f; points[0] = first;` の3行で書きます。

ただし、次の3つは CS1612 になりません。①プロパティではなく**フィールド**への直接アクセス（例: 演習9の `PlayerState.Position` は記憶領域を直接指すため変更可）、②配列 `Vec2[]` の要素 `arr[0].X = 5f;`（配列要素アクセスは変数そのものを指す仕様）、③型が `class` のプロパティ（`get` が参照を返し、参照先本体を正当に変更できるため）です。

### class と struct の使い分け

| 比較項目 | `class`（参照型） | `struct`（値型） |
|---|---|---|
| 適した対象 | 敵・プレイヤー・インベントリなど、個体として複数箇所から同じ実体を共有するもの | 位置・速度・色など、少数の数値をまとめて1つの値として計算に使うもの |
| 代入時の挙動 | 同じオブジェクトを指す参照が増える | 独立した値のコピーが作られる |
| `null` の代入 | 可 | 不可 |
| 定義する頻度 | ゲームロジックの大半を `class` で定義 | Unity の `Vector3`・`Color` を使う場面が大半で、自作はまれ |

設計で迷った場合は `class` を選びます。この段階では、Unity の `Vector3` 等が `struct` であること、代入でコピーが生じること、プロパティ経由の部分変更で CS1612 が起きることの3点を押さえておきます。

> **練習（第4節）**: `Practice.cs` の練習4（`struct` 型プロパティの書き換えと CS1612）を解き、`dotnet run -- p4` で確認してください。

---

## 5. foreach の反復変数と参照型・値型

第3章で `foreach` の反復変数への代入が CS1656 になると学び、第4章では `foreach` 内で `List<Enemy>` の HP を減らしました。`foreach` の規則は「反復変数そのものは読み取り専用で代入できない」という1点だけであり、参照型では反復変数自体ではなく参照先のオブジェクトを操作しているため成立します。

```csharp
foreach (int hp in hps)
{
    hp = 0;              // CS1656: 反復変数そのものには代入できない
}

foreach (Enemy e in enemies)
{
    e.TakeDamage(20);    // OK: 参照先の敵本体を変更
    e = null;            // CS1656: 反復変数そのものには代入できない
}

foreach (Vec2 v in points)
{
    v.X = 0f;            // CS1654: 読み取り専用の struct コピーは変更できない
}
```

`List<Vec2>` の要素を変更したいときは、第4節と同じ手順で `for` ループのインデックスを使い、取り出して書き換えて戻します。

> **練習（第5節）**: `Practice.cs` の練習5（`foreach` の反復変数と参照型・値型）を解き、`dotnet run -- p5` で確認してください。

---

## 6. == 演算子による比較

`==` 演算子は2つの変数が保持している値どうしを比較するため、値型と参照型で比較対象が異なります。

```csharp
int a = 30, b = 30;
Console.WriteLine(a == b);         // True: 値が同じ

Enemy x = new Enemy("スライム", 30);
Enemy y = new Enemy("スライム", 30);
Enemy z = x;
Console.WriteLine(x == y);         // False: 中身は同じでも new を2回実行した別オブジェクト
Console.WriteLine(x == z);         // True: 同じオブジェクトを指している
```

同一オブジェクトかを判定する比較を**参照の等価性**（reference equality）、値の内容が等しいかを判定する比較を**値の等価性**（value equality）と呼びます。クラス型どうしの `==` は特別な定義がない限り、C のポインタ比較と同じく参照の等価性で比較します。ゲームで命中した敵がロックオン対象と同一の個体かを `hitEnemy == target` で判定すれば、名前や HP が偶然一致する別個体の誤認を防げます。

### string の等価比較と不変性

`string` は参照型ですが、`==` が特別に定義されており文字列の内容を比較する**値の等価性**で判定します（`"スライム" == "スラ" + "イム"` は `True`）。さらに一度生成すると内部の文字配列を変更できない**不変**（immutable）な型であり、`s += "!";` は元の文字列を書き換えずに新しい `string` を作って `s` へ入れ直します。そのため代入・引数渡し・比較では値型に近い感覚で扱え、演習4の `e.Name == name` も内容で比較されます。

> **練習（第6節）**: `Practice.cs` の練習6（`==` 演算子による比較）を解き、`dotnet run -- p6` で確認してください。

---

## 7. null と NullReferenceException

**`null`** は参照型の変数に代入できるリテラルで、「どのオブジェクトも指していない状態」を表します（C の `NULL` に相当）。

### null になる場面と NullReferenceException

| `null` になる場面 | 具体例 |
|---|---|
| 参照型フィールドの未初期化 | 既定値が `null` のため、`private List<Enemy> enemies;` で `= new List<Enemy>()` を忘れると `null`（第4章） |
| 明示的な代入 | 狙う敵がいないことを表す `target = null;` |
| 検索メソッドの「該当なし」 | 演習4の `FindByName` や Unity の `GetComponent`（第9章）の未発見時 |
| 参照型配列の生成直後 | `new Enemy[3]` の直後は全要素が既定値の `null` |

`null` が入った変数を通して `.` や `[i]` でメンバーへアクセスすると、参照先が存在しないため実行時に **`NullReferenceException`** で処理が中断されます（C で `NULL` に `->` を使う誤りに相当）。一方、コピーや比較だけでは例外は起きません。

```csharp
Enemy target = null;
Enemy other = target;           // OK: null をコピーするだけ
if (target == null) { ... }     // OK: null と比較するだけ
Console.WriteLine(target.Hp);   // ここで初めて NullReferenceException
```

`NullReferenceException` が出たら、①発生行の `.`・`[i]` の左側にある式のうちどれが `null` か特定し（`a.b.c` なら `a` と `a.b` の双方を候補にする）、②なぜ `null` だったか（`new` 忘れ、検索戻り値、Inspector 未設定など）をさかのぼります。

### null チェックと演算子（?. / ??）

`null` になり得る変数は、アクセス前に `!= null` で確認します。ガード節（第2章）や `&&` の短絡評価もよく使われます。

```csharp
public void Attack(Enemy target)
{
    if (target == null) return;              // ガード節: 相手がいなければ終了
    target.TakeDamage(10);
}

if (target != null && !target.IsDead)        // 短絡評価: 左辺が false なら右辺は評価されない
{
    target.TakeDamage(10);
}
```

`!target.IsDead && target != null` と逆に書くと、`target` が `null` のときに左辺が先に評価されて例外になります（演習2・4・5・8）。

簡潔に書くための演算子として、左辺が `null` でないときだけアクセスする**null 条件演算子（`?.`）**と、`null` のときに代替値を返す**null 合体演算子（`??`）**があります。

| 書き方 | 動作 | `if` や三項演算子での等価な表現 |
|---|---|---|
| `target?.TakeDamage(10);` | `target` が `null` でなければ呼び、`null` なら何もしません | `if (target != null) { target.TakeDamage(10); }` |
| `target?.Name` | `target` が `null` でなければ `Name`、`null` なら `null` | `target != null ? target.Name : null` |
| `A ?? B` | `A` が `null` でなければ `A`、`null` なら `B` | `A != null ? A : B` |

組み合わせれば `string label = target?.Name ?? "なし";` と書けます。この章の演習では流れを追いやすくするため `if` 文を使います。なお、Unity の `GameObject` や `MonoBehaviour` に `?.`・`??` を使うと意図どおりに動かない場合があるため、第9節で理由を確認します。

### 値型と null

`int hp = null;` や `Vec2 pos = null;` はコンパイルエラー CS0037 になります。値型には必ず何らかの値（Unity の `Vector3` なら既定値 `(0, 0, 0)`）が入っているため、値型へのアクセス自体で `NullReferenceException` は起きません。なお、値型に `null` 状態を追加する**null 許容値型**（`int?`）もありますが、この教材では扱いません。

> **練習（第7節）**: `Practice.cs` の練習7（`null` チェックと `?.` / `??`）を解き、`dotnet run -- p7` で確認してください。

---

## 8. null を返す検索メソッド

参照型の検索メソッドでは、見つかったオブジェクトの参照をそのまま返し、見つからなければ `null` を返す設計が一般的です（配列検索の `-1` に相当）。

```csharp
public static Enemy FindFirstDead(List<Enemy> enemies)
{
    foreach (Enemy e in enemies)
    {
        if (e.IsDead) return e;     // List 内の敵本体への参照を返す（new で複製しない）
    }
    return null;                    // 該当なし
}

Enemy found = FindFirstDead(enemies);
if (found != null) Console.WriteLine($"{found.Name} が倒れています");
```

戻り値は `List` 内の本体を指す参照であるため、`found.TakeDamage(10)` を呼べば `List` 内の敵の `Hp` が直接減ります（練習8・演習4）。

> **練習（第8節）**: `Practice.cs` の練習8（`null` を返す検索メソッド）を解き、`dotnet run -- p8` で確認してください。

---

## 9. Unity ではこう見える

### transform.position の部分変更

Unity の `transform.position` は `Vector3` 型（`struct`）のプロパティのため、第4節と同じ CS1612 が発生します。`Rigidbody` の `rb.linearVelocity` なども同様です。

```csharp
transform.position.x = 5f;              // CS1612 エラー（一時コピーへの代入）

Vector3 pos = transform.position;       // Unity の Vector3 のフィールド名は小文字
pos.x = 5f;
transform.position = pos;               // 書き忘れるとエラーは出ないが位置が変わらない
```

### Inspector で未設定の参照フィールド

他の `GameObject` やコンポーネントへの参照は `[SerializeField]` フィールドで宣言し、Inspector から割り当てます（第9章）。

```csharp
public class Turret : MonoBehaviour
{
    [SerializeField] Transform target;

    void Update()
    {
        Vector3 dir = target.position - transform.position;   // 未設定なら例外
    }
}
```

割り当て忘れると最初のフレームで `NullReferenceException` または `UnassignedReferenceException` が出ます。コードを直す前に、エラー行の `.` の左側にある変数が Inspector で設定されているか確認します。

### Destroy したオブジェクトと null

Unity のオブジェクトを `Destroy` で破棄しても（第13章）、それを指していた C# の変数が自動的に真の `null` になるわけではありません。`UnityEngine.Object` 派生クラス（`GameObject`・`MonoBehaviour` 等）は「C# 側のラッパーオブジェクト」と「Unity エンジン内部（C++ 側）のネイティブオブジェクト」の2層構造になっており、`Destroy` で解放されるのは C++ 側だけで、C# 側のラッパーはガベージコレクションまで残るためです。

Unity はこれに対処するため、`UnityEngine.Object` の `==` と `!=` を**オーバーロード**（型独自の演算子定義）しています。オーバーロードされた `==` は、C# の参照が真の `null` のときだけでなく、内部のネイティブオブジェクトが破棄済みのときにも `null` と等しい（`true`）と判定します。そのため `if (target != null)` を使えば破棄済みオブジェクトも安全に除外できます。

一方、`?.` と `??` は C# の仕様上、オーバーロードされた `==` を呼ばず C# の参照が真の `null` かどうかだけを調べます。そのため `Destroy` 済みのオブジェクトへ `target?.TakeDamage(10)` と書くと「`null` ではない」と判定されてメソッドが呼ばれ、ネイティブオブジェクトへアクセスした時点で `MissingReferenceException` が起きることがあります。

したがって、`UnityEngine.Object` 派生型には `?.`・`??` を使わず `!= null` の `if` 文で判定します。この章の `Enemy` や `Turret` のような通常の C# クラスにはオーバーロードされた `==` がないため、`?.` や `??` を使ってもこの問題は起きません。

---

## 10. 総合演習

第1節〜第8節の練習問題（`Practice.cs`）を終えたら、総合演習（`Exercises.cs`）に取り組みます。共通の型 `Enemy`・`Vec2`・`Transform2D` を収めた `Types.cs` は編集せず参照してください（`Enemy.TakeDamage` は第4章演習3と同じ仕様です）。採点プログラムは例外が出ても最後まで実行し、「あなたの答え: エラー NullReferenceException」のように表示します。

このフォルダ（`part1-csharp/ch05-value-reference/`）で次のコマンドを実行します。全問 ✅ で完了です。

```bash
dotnet run -- p1    # 第1節の練習問題のみ（p1〜p8）
dotnet run -- p     # 練習問題すべて（practice でも可）
dotnet run -- ex1   # 演習1のみ（ex1〜ex9）
dotnet run -- ex    # 総合演習すべて（exercises でも可）
dotnet run          # 練習問題＋総合演習のすべて
```

### 難易度別の演習一覧

| 演習 | 難易度 | 内容 | 主に使う知識 |
|---|---|---|---|
| 1 | ★☆☆ | 配列の独立したコピー | 第2節（新配列の確保とコピー）、第7節（`null` ガード） |
| 2 | ★☆☆ | `null` が混ざった List で生きている敵を数える | 第7節（`null` チェックと `&&` 短絡評価）、第3章の集計 |
| 3 | ★☆☆ | `Transform2D` の位置を `(dx, dy)` だけ移動させる | 第4節（`struct` 型プロパティの取り出し・更新・再代入） |
| 4 | ★★☆ | 名前で敵を探す | 第6節（`string` の値等価）、第8節（参照返し・未発見時 `null`） |
| 5 | ★★☆ | ロックオン中の敵に当たったときだけダメージを与える | 第6節（参照等価 `==`）、第7節（`null` チェック）、第4章のガード条件 |
| 6 | ★★☆ | 生きている敵全員を回復する | 第5節（`foreach` による参照型の状態更新）、第7節（`null` ガード） |
| 7 | ★★☆ | 名前ごとに生きている敵の数を数える | 第3章・第4章の `Dictionary` 復習、第7節（`null` チェック） |
| 8 | ★★★ | タレット（`Turret`） | 第2節の参照共有、第7節の `null`（他オブジェクト参照を持つクラス設計） |
| 9 | ★★★ | 中間地点のセーブと復元（`PlayerState`） | この章全体（値型と参照型が混在するクラスのディープコピー設計） |

### 演習7 を書く前に（第4章の復習）

第4章演習7のとおり、未登録キーに対する `items[name] += count;` は右辺の読み取りで `KeyNotFoundException` になります。登録済みかどうかの分岐（または `TryGetValue`）を整理し、`null` 要素と倒れている敵（`IsDead == true`）を除外して実装してください。

### 演習8の動作仕様

演習8の `Turret` は固定位置から敵を自動攻撃する砲台で、狙っている敵本体への参照を `Target` に保持します。

| 時間 | 起きたこと | タレットがすべきこと | 理由 |
|---|---|---|---|
| 0 秒 | タレットを設置した（`new Turret()`） | 何も狙っていない状態（`HasTarget` は `false`、`Fire` は `false`） | コンストラクタがないため `Target` は既定値 `null` で始まります |
| 1 秒 | HP 30 のスライムが射程に入った（`SetTarget(slime)`） | そのスライムを標的にする（`HasTarget` は `true`） | 生きている敵が設定されたためです |
| 2 秒 | 弾を撃った（`Fire(10)`） | スライムの `Hp` を 20 にして `true` を返す | `Target` がスライム本体を指しているため直接減ります |
| 2.5 秒 | 攻撃力 0 で撃とうとした（`Fire(0)`） | 撃たずに `false` を返す。照準は維持 | 0 以下は無効であり、照準を外す理由がないためです |
| 3 秒 | 弾を撃って倒した（`Fire(25)`） | スライムの `Hp` を 0 にして `true` を返し、`Target` を `null` に戻す | 倒れた敵を撃ち続けず次の敵を狙えるよう空けます |
| 4 秒 | 敵がいない状態で撃とうとした（`Fire(10)`） | 撃たずに `false` を返す | `Target` が `null` のまま `TakeDamage` を呼ぶと例外になります |

続いて、2台のタレットが同じコウモリを同時に狙っている場面です。

| 起きたこと | タレットがすべきこと | 理由 |
|---|---|---|
| タレット1・2 が同じコウモリを狙っている | 2台とも同じコウモリへの参照を保持 | 同一の敵オブジェクトを共有しているためです |
| タレット1が撃ってコウモリを倒した | タレット1の `Target` は `null`、タレット2には倒れたコウモリの参照が残る | タレット1が書き換えたのは自身の `Target` だけだからです |
| 直後にタレット2の `HasTarget` を調べた | `false` を返す | `Target` は `null` でなくても、参照先の敵が倒れているためです |
| タレット2が撃とうとした（`Fire(5)`） | 撃たずに `false` を返し、`Target` を `null` に戻す | 倒れた敵の参照をここで解放します |

同じオブジェクトを共有しているため、タレット2は `Target.IsDead` を調べるだけで他タレットが標的を倒したことを検知できます。

### 演習9の動作仕様

演習9の `PlayerState` は、中間地点で `Clone()` により状態を保存し、倒れたときに `RestoreFrom(save)` で復元するクラスです。

| 時間 | 起きたこと | 起きるべきこと | 理由 |
|---|---|---|---|
| 0 秒 | HP 80・`(3, 4)`・持ち物「鍵」で中間地点に触れた | `save = player.Clone();` で保存 | 再開用のスナップショットを確保するためです |
| 10 秒 | HP 10・`(9, 9)` になり「剣」を拾った | `player` は「鍵, 剣」、**`save` は HP 80・`(3, 4)`・「鍵」のまま** | 通過後の変化が保存データに影響してはいけないためです |
| 15 秒 | 倒れて再開した（`player.RestoreFrom(save)`） | `player` が HP 80・`(3, 4)`・「鍵」に戻る | 先で拾ったアイテムを持ち越すと増殖バグになります |
| 20 秒 | 再開後に「盾」を拾った（`player.Items.Add("盾")`） | `player` は「鍵, 盾」、**`save` は「鍵」のまま** | `RestoreFrom` で `Items` を共有すると2回目の復元データが壊れます |

`Hp`（`int`）と `Position`（`Vec2`）は値型のため代入だけで独立しますが、`Items`（`List<string>`）は参照型のため `copy.Items = Items;` では同じ `List` を共有してしまいます。参照だけをコピーする方式を**シャローコピー**（浅いコピー）、参照先オブジェクトも含めて新しく生成して複製する方式を**ディープコピー**（深いコピー）と呼びます。`Clone` と `RestoreFrom` では `Items` に新しい `List<string>` を作って要素を複製します（要素の `string` は不変型なので共有しても独立性は保たれます）。

詰まったときは、①❌ の「あなたの答え」と「正解」を比べ（`NullReferenceException` は `.` の左側を点検）、②第2節の仕組みで各代入が値と参照のどちらをコピーしているか追い、③解決しなければ `/hint ch05 練習N` または `/hint ch05 演習N` を使ってください。

---

## 11. よくあるエラー

| エラー | 意味 | 主な原因と対処 |
|---|---|---|
| `NullReferenceException`（実行時） | `null` の参照型変数を通してメンバーへアクセスした | フィールドの `= new List<...>()` 忘れ、検索戻り値の `null` 未確認、Inspector 未割り当てを確認します |
| `CS1612` | プロパティやインデクサーが返した `struct` の一時コピーを書き換えた | `transform.position.x = 5f;` や `points[0].X = 5f;`。取り出し・書き換え・再代入の3行に直します |
| `CS1654` | `foreach` の `struct` 反復変数のメンバーを書き換えた | `foreach (Vec2 v in points) { v.X = 0f; }`。`for` ループとインデックスで書き直します |
| `CS1656` | `foreach` の反復変数そのものへ代入した | `foreach (Enemy e in enemies) { e = null; }`。反復変数への直接代入はできません |
| `CS0037` | 値型の変数に `null` を代入した | `int hp = null;` や `Vec2 pos = null;`。値型には `null` を入れられません |
| `CS0165` | 未代入のローカル変数を読んだ | `Enemy e;` の宣言直後に `e.Hp` を読んでいます。ローカル変数には既定値が自動設定されません |

エラーが出ないのに結果がおかしい場合は、①参照型をそのまま代入して共有していないか、②`struct` のコピー側だけを変更していないか、③`transform.position` の書き戻しを忘れていないか、④メソッド内で仮引数へ再代入して呼び出し元が変わると思い込んでいないかを確認します。

---

## 12. 確認クイズ

演習がすべて ✅ になったら、実行せずに答えを考えてから解答を開いてください。

**Q1.** 最後に何が表示されますか。

```csharp
Enemy a = new Enemy("スライム", 30);
Enemy b = new Enemy("スライム", 30);
Enemy c = a;
c.TakeDamage(10);
Console.WriteLine($"{a == b} {a == c} {a.Hp} {b.Hp}");
```

<details><summary>答え</summary>

`False True 20 30` です。`a` と `b` は別々に `new` した別オブジェクトのため `a == b` は `false`、`c` は `a` の参照コピーなので `a == c` は `true` です。`c.TakeDamage(10)` は `a` と同一のオブジェクトを減らすため `a.Hp` は `20`、別オブジェクトの `b.Hp` は `30` のままです。
</details>

**Q2.** 次の呼び出し後、`hps[0]` と `boss.Hp` はいくつになりますか。

```csharp
static void ResetFirst(int[] arr)
{
    arr[0] = 0;
}

static void ResetHp(int hp)
{
    hp = 0;
}

int[] hps = { 30, 50 };
ResetFirst(hps);
Enemy boss = new Enemy("ボス", 500);
ResetHp(boss.Hp);
```

<details><summary>答え</summary>

`hps[0]` は `0`、`boss.Hp` は `500` です。`ResetFirst` には配列の参照が渡るため同じ配列の `hps[0]` が `0` になります。一方 `ResetHp` に渡るのは値型 `int`（`500`）のコピーなので `boss` 本体には影響しません（変えるには `ResetHp(Enemy e)` で参照を受け取り `e.Hp = 0;` と書きます）。
</details>

**Q3.** コンパイルエラーになるものはどれですか。`Vec2` は `struct`、`Transform2D.Position` は `{ get; set; }` のプロパティ、`PlayerState.Position` はフィールドです（演習9）。

1. `t.Position.Y = 3f;`（`t` は `Transform2D`） / 2. `player.Position.Y = 3f;`（`player` は `PlayerState`） / 3. `t.Position = new Vec2(1f, 3f);` / 4. `Vec2 v = t.Position; v.Y = 3f;`

<details><summary>答え</summary>

1 だけがコンパイルエラー（CS1612）です。1 はプロパティの `get` が返した一時コピーの `Y` への代入になるためエラーになります。2 はフィールドなので直接変更でき、3 はプロパティ全体への `set` のため問題ありません。4 はエラーになりませんがコピーを変えただけなので、反映するには `t.Position = v;` が必要です。
</details>

**Q4.** どの行で、何が `null` であるために例外が発生しますか。

```csharp
public class Party
{
    public List<Enemy> Members;
}

Party party = new Party();
Enemy leader = null;
Console.WriteLine(leader == null);               // (1)
party.Members.Add(new Enemy("スライム", 30));    // (2)
Console.WriteLine(leader.Name);                  // (3)
```

<details><summary>答え</summary>

(2) で `party.Members` が `null` のため `NullReferenceException` が発生して止まります（(3) には到達しません）。(1) は比較のみなので `True` です。(2) は `Members` に `= new List<Enemy>()` がなく既定値 `null` のまま `.Add` を呼んでいます（`.` が複数ある行は `party` と `party.Members` の両方を疑います）。`Members` を初期化すると、今度は (3) で `leader` が `null` のため例外になります。
</details>

**Q5.**（第4章の復習）`RecordKill("スライム")` を初めて呼ぶと何が起きますか。修正方法も答えてください。

```csharp
private Dictionary<string, int> kills = new Dictionary<string, int>();

public void RecordKill(string name)
{
    kills[name]++;
}
```

<details><summary>答え</summary>

`KeyNotFoundException` が発生します。`kills[name]++;` は `kills[name] = kills[name] + 1;` と等価で、未登録の `"スライム"` を右辺で読み取ろうとするためです。`if (kills.ContainsKey(name)) { kills[name]++; } else { kills[name] = 1; }` のように分岐します（`TryGetValue` でも同様です）。`kills[name] = 1;` は書き込みのみなので未登録キーでも新規登録されます。
</details>

**Q6.**（第4章の復習: 初期状態）次のクラスについて、(1) `new Invincibility()` 直後の `IsActive` は `true`・`false` のどちらか、(2) 「ステージ開始から 3 秒間は無敵にする」仕様なら何を追加すべきかを答えてください。

```csharp
public class Invincibility
{
    private float remaining;
    public bool IsActive => remaining > 0f;
    public void Begin(float seconds) { remaining = seconds; }
    public void Tick(float deltaTime) { remaining -= deltaTime; }
}
```

<details><summary>答え</summary>

(1) `false` です（`remaining` の既定値 `0f` に対し `0f > 0f` が `false` のため）。(2) コンストラクタ `public Invincibility(float startSeconds) { remaining = startSeconds; }` を追加し `new Invincibility(3f)` で生成します。初期状態は判定式へ初期フィールド値を当てはめて仕様と照合します。
</details>

**Q7.** 次の `Clone` は演習9の実装として成立しているでしょうか。問題とゲーム上の不具合を答えてください。

```csharp
public PlayerState Clone()
{
    PlayerState copy = new PlayerState();
    copy.Hp = Hp;
    copy.Position = Position;
    copy.Items = Items;
    return copy;
}
```

<details><summary>答え</summary>

成立していません。`Hp` と `Position` は値型のため代入で独立しますが、`Items` は参照型の `List<string>` のため `copy.Items = Items;` がシャローコピーになり、元の `PlayerState` と同じ `List` を共有してしまいます。その結果、中間地点通過後に拾ったアイテムが保存側にも入り、再開時に持ち越す不具合が起きます。`copy.Items = new List<string>();` を作って要素を `foreach` で1つずつ `Add` してディープコピーします（`string` は不変型のため共有しても問題ありません）。
</details>

---

## まとめ

- 値型（数値型・`bool`・`struct`・Unity の `Vector3`）はデータ本体を、参照型（`class`・配列・`string`・`List`・`Dictionary`・Unity の `GameObject` やコンポーネント）はオブジェクトの所在（参照）を保持します
- 代入と既定の引数渡しでは変数の内容がコピーされます。参照型では参照がコピーされるため、2つの変数が同じオブジェクトを共有します
- 引数渡しは修飾子なしなら値渡しであり、仮引数への再代入は呼び出し元に影響しません。呼び出し元の変数自体を変えるには参照渡しの `ref`・`out` を使います
- `struct` 型プロパティやインデクサーは一時コピーを返すため、`transform.position.x = 5f;` は CS1612 になります。取り出し・書き換え・再代入の3行で書きます
- クラス型の `==` は既定で参照の等価性ですが、`string` の `==` は値の等価性で比較し、`string` 自体は不変型です
- `null` の参照型変数からメンバーへアクセスすると `NullReferenceException` になります。`!= null`・`&&` 短絡評価・`?.`・`??` で安全に扱います
- Unity の `UnityEngine.Object` 派生型は、`Destroy` 後も C# ラッパーが残り真の `null` にならないため `==` がオーバーロードされています。存在確認には `!= null` を使い、`?.`・`??` は使いません
- 独立した複製が必要なときは、参照型フィールドも新しく生成して要素を複製するディープコピーを行います

次の第6章では、**継承・ポリモーフィズム・インターフェース**を扱います。`: MonoBehaviour` の仕組みを確認するとともに、敵や木箱を「ダメージを受けられるもの」として1つの `List` でまとめて扱う方法を学びます。この章の「参照型の変数にはオブジェクトへの参照が入る」という前提がそのまま土台になります。
