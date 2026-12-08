# 第8章 デリゲート・イベント・ラムダ

## 目次

- [この章のゴール](#この章のゴール)
- [0. C との違い](#0-c-との違い)
- [1. デリゲート: メソッドへの参照を表す型](#1-デリゲート-メソッドへの参照を表す型)
  - [デリゲート型の宣言・代入・呼び出し](#デリゲート型の宣言代入呼び出し)
  - [インスタンスメソッドの代入と対象オブジェクトの保持](#インスタンスメソッドの代入と対象オブジェクトの保持)
- [2. Action と Func](#2-action-と-func)
- [3. ラムダ式](#3-ラムダ式)
  - [式形式とステートメント形式](#式形式とステートメント形式)
  - [クロージャと変数のキャプチャ](#クロージャと変数のキャプチャ)
  - [for 文と foreach 文でのキャプチャの違い](#for-文と-foreach-文でのキャプチャの違い)
- [4. メソッドに処理を渡す](#4-メソッドに処理を渡す)
  - [Func による条件の受け取り](#func-による条件の受け取り)
  - [List のメソッドへの条件の受け渡し（読めれば十分）](#list-のメソッドへの条件の受け渡し読めれば十分)
  - [LINQ の基本と Unity での注意点（読めれば十分）](#linq-の基本と-unity-での注意点読めれば十分)
- [5. マルチキャストデリゲート](#5-マルチキャストデリゲート)
  - [呼び出しリストへの追加と削除](#呼び出しリストへの追加と削除)
  - [デリゲートの等価判定とラムダ式の解除](#デリゲートの等価判定とラムダ式の解除)
  - [未登録のデリゲートと null 条件呼び出し](#未登録のデリゲートと-null-条件呼び出し)
- [6. イベント](#6-イベント)
  - [public なデリゲートフィールドで起きる問題](#public-なデリゲートフィールドで起きる問題)
  - [event 修飾子によるアクセス制限](#event-修飾子によるアクセス制限)
  - [イベントの購読と実行の流れ](#イベントの購読と実行の流れ)
  - [購読解除を忘れた場合の影響](#購読解除を忘れた場合の影響)
  - [.NET 標準の EventHandler パターン](#net-標準の-eventhandler-パターン)
- [7. Unity ではこう見える](#7-unity-ではこう見える)
  - [ボタンの onClick と UnityEvent](#ボタンの-onclick-と-unityevent)
  - [for 文内での AddListener と変数キャプチャ](#for-文内での-addlistener-と変数キャプチャ)
  - [OnEnable と OnDisable での購読と解除](#onenable-と-ondisable-での購読と解除)
  - [static イベントの使い方とシーン遷移時の注意点](#static-イベントの使い方とシーン遷移時の注意点)
- [8. 演習](#8-演習)
  - [実装前の注意点（演習3〜7）](#実装前の注意点演習37)
  - [演習5 で作るものが、ゲームの中でどう動くか](#演習5-で作るものがゲームの中でどう動くか)
  - [演習6・演習7 で作るものが、ゲームの中でどう動くか](#演習6演習7-で作るものがゲームの中でどう動くか)
  - [演習8 で作るものが、ゲームの中でどう動くか](#演習8-で作るものがゲームの中でどう動くか)
  - [演習9 で作るものが、ゲームの中でどう動くか](#演習9-で作るものがゲームの中でどう動くか)
- [9. よくあるエラー](#9-よくあるエラー)
- [10. 確認クイズ](#10-確認クイズ)
- [まとめ](#まとめ)

## この章のゴール

- デリゲート型の変数へメソッドを代入して呼び出せ、`Action<int>` や `Func<Enemy, bool>` の型表記から引数と戻り値の形を読み取れます
- ラムダ式を記述でき、外側の変数をキャプチャした場合にいつの時点の値が使われるかを予想できます
- 条件や処理を `Func`・`Action` の引数として受け取るメソッドを書けます
- `event` を宣言して発生させ、別のクラスから `+=` で購読し `-=` で解除でき、購読者がいない場合に `null` になる点に注意できます
- Unity の `onClick.AddListener` や `OnEnable`・`OnDisable` によるイベント購読と解除のコードを読み、`for` 文内のラムダ式で起きる不具合を防げます

警備兵が倒れたときにスコア加算・UI 更新・効果音再生をすべて `Guard` クラスの中へ直接書くと、`Guard` が各クラスへの参照を保持することになります。その結果、UI のないテスト用シーンで `Guard` だけを配置できなくなり、「敵を10体倒したら実績解除」のような機能を追加するたびに `Guard` 自体の修正が必要になります。

この章では、`Guard` 側は「倒れた」と通知を発信するだけにとどめ、受け取り側が処理を登録する仕組み（**イベント**）を学びます。その前提として、メソッド参照を値として扱う **デリゲート** と、無名メソッドをその場で書く **ラムダ式** を順に確認します。

---

## 0. C との違い

C 言語では関数を変数へ入れて後から呼ぶときに関数ポインタを使い、構造体データを使うコールバックには `void *` を組にして保持します。

```c
// C: 関数ポインタとコールバック
typedef int (*DamageModifier)(int damage);
int double_damage(int damage) { return damage * 2; }
DamageModifier m = double_damage;
int r = m(10);      // 20

typedef void (*DeathCallback)(void *userdata);
struct Enemy
{
    int hp;
    DeathCallback on_death;     // 倒れたときに呼ぶ関数
    void *on_death_userdata;    // 関数に渡すデータ（スコアの構造体など）
};
```

C# の **デリゲート** は関数ポインタの役割を担い、C と比べると次の違いがあります。

| 項目 | C | C# |
|---|---|---|
| 関数を変数へ入れる | 関数ポインタを使います | デリゲート型の変数を使います（第1節） |
| 型の書き方 | `typedef int (*F)(int);` | `delegate int F(int x);` または標準の `Func<int, int>`（第2節） |
| オブジェクトデータの保持 | 関数ポインタとは別に `void *` を渡します | インスタンスメソッドを代入すると対象オブジェクト参照も保持されます |
| 無名関数の記述 | 書けません（別箇所で名前付き関数を定義） | ラムダ式でその場に記述できます（第3節） |
| 外側ローカル変数の参照 | `void *` で構造体などを渡します | ラムダ式から直接参照できます（キャプチャ、第3節） |
| 複数関数の登録 | 関数ポインタ配列を自前で管理します | `+=` で1つのデリゲートへ複数登録できます（第5節） |
| 呼び出し権限の制限 | 言語上の制限はありません | `event` 修飾子でクラス外からは `+=` / `-=` に限定できます（第6節） |
| 型検査 | キャストで別シグネチャも代入できます | 引数・戻り値の型が一致しないとコンパイルエラーになります |

---

## 1. デリゲート: メソッドへの参照を表す型

**デリゲート**（delegate）は、特定の引数リストと戻り値の型（シグネチャ）を持つメソッドへの参照を値として保持する参照型です。

### デリゲート型の宣言・代入・呼び出し

```csharp
public delegate int DamageModifier(int damage);   // int を受け取り int を返すメソッド用の型

static int Double(int damage) { return damage * 2; }
static int ReduceByArmor(int damage) { return damage - 3; }

DamageModifier modifier = Double;   // () を付けないメソッドグループを代入
int a = modifier(10);               // 20
modifier = ReduceByArmor;
int b = modifier(10);               // 7
```

`delegate` に続けて戻り値の型・型名・引数リストを宣言します（仮引数名 `damage` は説明用で、代入メソッド側と一致しなくて構いません）。代入時は `()` を付けずにメソッド名（**メソッドグループ**）を書きます。`Double(10)` と書くと呼び出し結果の `int` になり CS0029 エラー、シグネチャが一致しないメソッド（`void Jump()` 等）を代入すると CS0123 エラーになります。

装備やバフに応じて `modifier` を差し替えておけば、攻撃側は `modifier(damage)` と書くだけで武器ごとの `if` 分岐を並べずに済みます。

### インスタンスメソッドの代入と対象オブジェクトの保持

```csharp
Enemy slime = new Enemy("スライム", 30, 5);
Action<int> hit = slime.TakeDamage;   // Action<int> は第2節で扱う
hit(10);                              // slime.TakeDamage(10) と同じ処理を実行
```

`static` メソッドのデリゲートはメソッド参照だけを保持しますが、`slime.TakeDamage` のようなインスタンスメソッドのデリゲートは「メソッド参照」と「対象オブジェクト（`slime` が指していた `Enemy` インスタンス）への参照」の組を保持します（C で関数ポインタと `void *userdata` を別々に持っていた構造に相当）。

保持されるのはデリゲート作成時点で変数 `slime` に入っていた参照のコピーです（第5章）。そのため作成後に変数 `slime` へ別の `Enemy` を代入し直しても、`hit(10)` の対象は元のスライムのまま変わりません。

> **練習（第1節）**: `Practice.cs` の練習1（デリゲートの代入・呼び出し・インスタンスメソッドの保持）を解き、`dotnet run -- p1` で確認してください。

---

## 2. Action と Func

毎回 `delegate` を自前で宣言する代わりに、`System` 名前空間の標準デリゲート型を使うのが一般的です。

| 型 | 代入できるメソッド | 例 |
|---|---|---|
| `Action` | 引数なし、戻り値なし（`void`） | `void Jump()` |
| `Action<int>` | `int` を1つ受け取り、戻り値なし | `void TakeDamage(int damage)` |
| `Action<int, int>` | `int` を2つ受け取り、戻り値なし | `void ShowHp(int hp, int maxHp)` |
| `Func<int>` | 引数なし、`int` を返す | `int GetScore()` |
| `Func<int, int>` | `int` を1つ受け取り、`int` を返す | `int Double(int damage)` |
| `Func<Enemy, bool>` | `Enemy` を1つ受け取り、`bool` を返す | `bool IsWeak(Enemy e)` |

`Action` は戻り値なし用で `< >` に引数の型だけを並べます。`Func` は戻り値あり用で、`< >` の **末尾の型が戻り値の型**、それより前が引数の型です（`Func<Enemy, bool>` は「`Enemy` を受け取り `bool` を返す」）。第1節の `DamageModifier` は `Func<int, int>` で置き換えられます。この `< >` は **ジェネリック**（generic）であり、ほかにも `Predicate<T>`（`Func<T, bool>` 相当）や `Comparison<T>`（`Func<T, T, int>` 相当）が `List` メソッドで登場します（第4節）。

> **練習（第2節）**: `Practice.cs` の練習2（`Action` と `Func`）を解き、`dotnet run -- p2` で確認してください。

---

## 3. ラムダ式

短い処理のたびに名前付きメソッドを別箇所へ書くとコードが散らばります。**ラムダ式**（lambda expression）は、名前のないメソッド（匿名関数）を必要なその場で書く構文です。

```csharp
Func<int, int> twice = x => x * 2;
int r = twice(10);   // 20（static int Double(int x) { return x * 2; } と同じ働き）
```

**ラムダ宣言演算子** `=>` の左側が仮引数（`x`、型は代入先の `Func<int, int>` から `int` と推論）、右側が本体（`x * 2`、評価結果がそのまま戻り値）です。C# 9（Unity 6 の上限）ではラムダ式から `var` の型を推論できないため、`var twice = (int x) => x * 2;` は CS8773 エラーになります（C# 10 以降の機能）。デリゲート型を明示してください。

### 式形式とステートメント形式

| 形式 | 例 | 説明 |
|---|---|---|
| 引数なし | `() => Console.WriteLine("ジャンプ")` | 引数がない場合は空の `()` を書く |
| 引数1つ | `x => x * 2` | 型省略時は `( )` を省ける（`(x) => x * 2` でも可） |
| 引数2つ以上 | `(hp, max) => hp * 2 <= max` | `( )` で囲み `,` で区切る |
| 引数の型を明示 | `(int x) => x * 2` | 通常は推論に任せて省略する |
| ステートメント形式 | `x => { int y = x * 2; return y + 1; }` | `{ }` 内に複数文を書ける。`Func` では `return` が必要（忘れると CS1643） |

`=>` の右側に単一の式を書く形を **式形式のラムダ**、`{ }` 内に文を並べる形を **ステートメント形式のラムダ** と呼びます。記号 `=>` は式形式メンバー（第4章）や `switch` 式（第2章）でも使いますが、左側に引数リスト（`x =>` や `() =>`）があればラムダ式と見分けられます。

### クロージャと変数のキャプチャ

ラムダ式から外側のスコープにあるローカル変数や仮引数を参照する仕組みを **キャプチャ**（capture）、キャプチャした変数と本体をひとまとまりにした実体を **クロージャ**（closure）と呼びます。

```csharp
int bonus = 5;
Func<int, int> addBonus = x => x + bonus;
bonus = 100;
int r = addBonus(10);   // 15 ではなく 110
```

`r` が `110` になる理由は、ラムダ式がキャプチャするのは作成時点の値（`5`）のコピーではなく **変数 `bonus` そのもの（記憶場所）** であり、呼び出し時点の最新値 `100` が読まれるからです。ここが第1節のメソッドグループ `slime.TakeDamage` との違いです。`Action<int> hit = slime.TakeDamage;` は作成時点のオブジェクト参照のコピーを保持しますが、ラムダ式 `() => slime.TakeDamage(10)` は変数 `slime` そのものをキャプチャするため、後で `slime` を差し替えると新しい対象へ作用します。

C 言語でローカル変数のアドレスを関数外へ返すとスタック解放後に無効ポインタになりますが、C# ではコンパイラがキャプチャ対象変数を自動的にヒープ上のオブジェクト（生成クラスのフィールド）へ移します。そのためメソッド終了後もデリゲートが参照される限り変数は生き続け、パラメーター別の処理を生成して返せます（演習3の `MakeHpAtMost`）。

```csharp
static Func<int, int> MakeArmor(int armor)
{
    return damage => damage - armor;
}

Func<int, int> leather = MakeArmor(2);
Func<int, int> iron = MakeArmor(5);
int a = leather(10);   // 8（呼び出しごとに別個の仮引数 armor がキャプチャされる）
int b = iron(10);      // 5
```

### for 文と foreach 文でのキャプチャの違い

```csharp
List<Action> actions = new List<Action>();
for (int i = 0; i < 3; i++) { actions.Add(() => Console.WriteLine(i)); }
actions[0]();   // 0 ではなく 3 が出力される

// 修正: 反復ごとに新しいローカル変数へコピーしてキャプチャする
for (int i = 0; i < 3; i++)
{
    int index = i;
    actions.Add(() => Console.WriteLine(index));
}
```

`for` 文の初期化部で宣言した `int i` はループ全体で1つだけ確保されるため、3つのラムダ式が同じ記憶場所を共有し、ループ終了後の呼び出しではすべて `3` が読まれます。ループ本体内で宣言した `int index = i;` は反復ごとに別個の変数になるため、各回の値を独立して保持できます。

一方、`foreach (int v in array)` の反復変数 `v` は C# 5 以降の仕様により反復ごとに新しい変数として扱われるため、`v` 自体をキャプチャしても共有問題は起きません。ただし `foreach` の外で宣言したカウンタ変数をキャプチャすれば `for` 文と同様に共有されます（Unity のボタン登録で頻出、第7節）。

> **練習（第3節）**: `Practice.cs` の練習3（ラムダ式・変数キャプチャ・`for` 文のローカルコピー）を解き、`dotnet run -- p3` で確認してください。

---

## 4. メソッドに処理を渡す

### Func による条件の受け取り

デリゲートを引数にすると、条件ごとに似たループ（`FindFirstDead` や `FindFirstWeak`）を増やさず走査ロジックを1か所へ集約できます（演習2の `CountIf`）。

```csharp
static Enemy FindFirst(List<Enemy> enemies, Func<Enemy, bool> condition)
{
    foreach (Enemy e in enemies)
    {
        if (condition(e)) { return e; }
    }
    return null;
}

Enemy firstDead = FindFirst(enemies, e => e.IsDead);
Enemy firstWeak = FindFirst(enemies, e => e.Hp <= 10);
```

### List のメソッドへの条件の受け渡し（読めれば十分）

`List<T>` にはデリゲートを受け取る標準メソッドがあります（演習では使いません）。

| コード | 意味 |
|---|---|
| `enemies.Find(e => e.IsDead)` | 条件を満たす最初の要素を返す（なければ既定値、`null`） |
| `enemies.RemoveAll(e => e.IsDead)` | 条件を満たす要素をすべて削除し件数を返す（`foreach` 中の削除例外を回避） |
| `enemies.Sort((a, b) => a.Hp.CompareTo(b.Hp))` | `Hp` 昇順で並べ替える（`CompareTo` は小なら負、等しければ `0`、大なら正） |
| `enemies.ForEach(e => e.TakeDamage(5))` | 全要素へ同じ処理を実行する |

### LINQ の基本と Unity での注意点（読めれば十分）

`using System.Linq;` を書くとコレクション操作の拡張メソッド群（**LINQ**）が使えます。

| コード | 意味 |
|---|---|
| `enemies.Where(e => !e.IsDead).ToList()` | 条件に合う要素だけを抽出した新しい `List` を作る（`ToList()` が必要） |
| `enemies.Count(e => e.IsDead)` | 条件を満たす件数を返す |
| `enemies.Sum(e => e.AttackPower)` | 攻撃力の合計を返す |
| `enemies.Any(e => e.Hp <= 10)` | 条件を満たす要素が1つでもあれば `true` |
| `enemies.OrderBy(e => e.Hp).ToList()` | `Hp` 昇順の新しい `List` を作る |

Unity では `Where`・`OrderBy`・`ToList()` などが呼び出しのたびにイテレーターや新しいコレクションをヒープへ確保する点（キャプチャ付きラムダではクロージャオブジェクトも確保）に注意が必要です。毎フレーム動く `Update` 内で使うと GC が頻発してフレーム落ちの原因になりうるため、高頻度の箇所では `for` / `foreach` を検討します（本教材の演習でも LINQ は使いません）。

> **練習（第4節）**: `Practice.cs` の練習4（メソッドに処理を渡す）を解き、`dotnet run -- p4` で確認してください。

---

## 5. マルチキャストデリゲート

### 呼び出しリストへの追加と削除

1つのデリゲート変数へ複数メソッドを登録したものを **マルチキャストデリゲート**、内部のメソッド参照列を **呼び出しリスト** と呼びます。

```csharp
static void PlaySound() { Console.WriteLine("効果音"); }
static void ShowDust()  { Console.WriteLine("砂ぼこり"); }

Action onJump = PlaySound;
onJump += ShowDust;   // 呼び出しリスト末尾へ追加
onJump();             // 「効果音」「砂ぼこり」の順に登録順どおり実行
onJump -= PlaySound;  // 呼び出しリストから削除
onJump();             // 「砂ぼこり」だけ実行
```

デリゲートは不変（イミュータブル）であり、`+=` と `-=` は既存インスタンスを書き換えず新しいデリゲートインスタンスを生成して再代入します。呼び出しリストの途中で例外が起きると後続は実行されず、戻り値のある `Func` では全メソッドが実行されても最後に実行された結果だけが返るため、通常は `Action` のような戻り値のない型で使います。

### デリゲートの等価判定とラムダ式の解除

`-=` は呼び出しリスト末尾から等価な要素を探して1件除きます。等価の条件は「同じメソッドを指していること」と「インスタンスメソッドなら対象オブジェクト参照が同一であること」の2点です。メソッドグループは何度書いても等価ですが、ラムダ式は記述箇所ごとに別個の匿名メソッド（キャプチャがあれば毎回新しいクロージャ）になるため、同じ形のラムダ式を `-=` へ書いてもエラーなしで解除に失敗します。

```csharp
int count = 0;
Action onJump = () => count++;
onJump -= () => count++;   // 別個のデリゲートと判定され解除されない（呼ぶと count は 1）

Action handler = () => count++;
onJump += handler;
onJump -= handler;         // 同じ参照を渡せば正しく解除される
```

### 未登録のデリゲートと null 条件呼び出し

デリゲートは参照型のため未登録状態や `-=` ですべて外した後は `null` になり、そのまま呼ぶと `NullReferenceException` になります。`onJump()` は `onJump.Invoke()` の省略形であり、null 条件演算子 `?.`（第5章）と組み合わせた `onJump?.Invoke()` なら `null` のとき安全にスキップできます。登録者が0人になりうるデリゲートやイベントでは原則 `?.Invoke(...)` を使います。

> **練習（第5節）**: `Practice.cs` の練習5（マルチキャストデリゲートと `?.Invoke()`）を解き、`dotnet run -- p5` で確認してください。

---

## 6. イベント

### public なデリゲートフィールドで起きる問題

```csharp
public class Wallet
{
    public int Coins { get; private set; }
    public Action<int> CoinsChanged;
    public void Add(int amount) { Coins += amount; CoinsChanged?.Invoke(Coins); }
}
```

単なる `public` フィールドにすると外部から自由に操作できてしまい、次の2つの問題が起きます。

| 外部からの操作 | 起きる問題 |
|---|---|
| `wallet.CoinsChanged = UpdateLabel;` | `+=` のつもりで `=` を書くと、他クラスが登録済みだったハンドラーをすべて上書き消去してしまう |
| `wallet.CoinsChanged(9999);` | 実際の `Coins` が変わっていないのに外部から勝手に通知を発火でき、表示と実データが食い違う |

### event 修飾子によるアクセス制限

フィールド宣言に **`event`** 修飾子を付けると、宣言クラス外からの操作が `+=`（登録）と `-=`（解除）だけに制限されます。

```csharp
public class Wallet
{
    public int Coins { get; private set; }
    public event Action<int> CoinsChanged;

    public void Add(int amount)
    {
        if (amount <= 0) { return; }
        Coins += amount;
        CoinsChanged?.Invoke(Coins);   // 先に状態を更新してから発生（raise）させる
    }
}
```

クラス外から `=` 代入や直接呼び出しを書くと CS0070 エラーになります（派生クラスからでも基底クラスのイベントは直接発生させられません）。通知を出す側（`Wallet`）を **パブリッシャー**、受ける側を **サブスクライバー**、登録を **購読**、解除を **購読解除**、登録メソッドを **イベントハンドラー** と呼びます。

### イベントの購読と実行の流れ

```csharp
public class CoinLabel
{
    public string Text { get; private set; } = "コイン 0";

    public CoinLabel(Wallet wallet)
    {
        wallet.CoinsChanged += OnCoinsChanged;
    }

    private void OnCoinsChanged(int coins)
    {
        Text = $"コイン {coins}";
    }
}

Wallet wallet = new Wallet();
CoinLabel label = new CoinLabel(wallet);
wallet.Add(5);
Console.WriteLine(label.Text);   // コイン 5
```

イベントハンドラーには慣例として `On` を先頭に付けます。`wallet.Add(5);` を実行したときの処理順序は次のとおりです。

| 順番 | 実行される行 | 起きること |
|---|---|---|
| 1 | `Wallet` の `Coins += amount;` | `Coins` が `5` に更新される |
| 2 | `Wallet` の `CoinsChanged?.Invoke(Coins);` | 登録済みの `CoinLabel.OnCoinsChanged(5)` が呼ばれる |
| 3 | `CoinLabel` の `Text = $"コイン {coins}";` | `Text` が `"コイン 5"` に更新される |
| 4 | `Wallet` の `Add` へ戻る | `Add` の実行が完了する |

`Wallet` に `CoinLabel` の型名は登場しないため、サウンドなど新しい購読者が増えても `Wallet` の変更は不要です。ラムダ式での購読も可能ですが、後から `-=` で解除する場面ではメソッドグループを使うか変数へ保持します（第5節）。

### 購読解除を忘れた場合の影響

イベントの呼び出しリストはインスタンスメソッド経由でサブスクライバー本体への参照を保持するため（第1節）、不要になっても解除しない限りパブリッシャーから参照され続けます。その結果、①画面を開閉するたびに増えた不要ハンドラーが毎回すべて実行される、②パブリッシャーが生存する限りサブスクライバーが GC に回収されず **メモリリーク** になる（Unity では破棄済み `GameObject` へのアクセスで `MissingReferenceException` になる、第7節）、という2つの実害が生じます。購読と解除は必ず一対で設計してください。

### .NET 標準の EventHandler パターン

.NET 標準ライブラリでは第1引数 `sender` に発生元を受け取る `public event EventHandler<int> CoinsChanged;`（ハンドラーは `(object sender, int coins)`）が慣用されます。Unity スクリプトや本教材の演習では簡潔な `Action` を使いますが、ライブラリ等で `(object sender, ...)` を見かけたらこの標準パターンとして読み取ってください。

> **練習（第6節）**: `Practice.cs` の練習6（`event` の定義・発火・購読・解除）を解き、`dotnet run -- p6` で確認してください。

---

## 7. Unity ではこう見える

### ボタンの onClick と UnityEvent

Unity の `Button` コンポーネントの「On Click ()」欄の実体は **UnityEvent** 型の `onClick` フィールドです。C# の `event` と同じく複数メソッドを呼べますが、Inspector からシリアライズして設定できる点が異なります。スクリプトからの登録・解除には `AddListener` / `RemoveListener`（引数型は引数なし・戻り値なしの `UnityAction`）を使います。

```csharp
[SerializeField] Button startButton;

void Start()
{
    startButton.onClick.AddListener(OnStartClicked);
}

void OnStartClicked() { /* ゲームを始める処理 */ }
```

`AddListener` で追加した実行時リスナーは Inspector の欄に表示されず、`RemoveAllListeners()` が消すのも実行時リスナーだけです（Inspector 設定の永続リスナーは残ります）。

### for 文内での AddListener と変数キャプチャ

```csharp
[SerializeField] Button[] stageButtons;   // 3つのボタン
void Start()
{
    for (int i = 0; i < stageButtons.Length; i++)
    {
        stageButtons[i].onClick.AddListener(() => LoadStage(i));   // 全ボタンが LoadStage(3) を呼ぶ
    }
}
```

どのボタンを押してもループ終了後の値 `3` が渡され、要素数3の配列なら `IndexOutOfRangeException` になります（第3節）。ループ本体内で `int stageIndex = i;` とローカル変数へコピーしてから `() => LoadStage(stageIndex)` を登録します。

### OnEnable と OnDisable での購読と解除

`MonoBehaviour` で C# イベントを購読するときは、`OnEnable`（有効化・再表示時）で購読し `OnDisable`（無効化・`Destroy` 破棄時）で解除する対にします（呼び出しタイミングの詳細は第10章）。

```csharp
public class CoinText : MonoBehaviour
{
    [SerializeField] PlayerWallet wallet;   // event Action<int> CoinsChanged を持つ
    [SerializeField] TMP_Text label;        // TextMeshPro（using TMPro; が必要）

    void OnEnable()  { wallet.CoinsChanged += UpdateLabel; }
    void OnDisable() { wallet.CoinsChanged -= UpdateLabel; }
    void UpdateLabel(int coins) { label.text = $"コイン {coins}"; }
}
```

メソッドグループで対にしておけば、UI 非表示中の無駄な更新と、オブジェクト破棄後に呼ばれて `label` へアクセスする `MissingReferenceException` を防げます。

### static イベントの使い方とシーン遷移時の注意点

プレイ中に増減する敵を個別に購読する代わりに、クラスに1つだけ存在する `static event` を使うことがあります。

```csharp
public class Enemy : MonoBehaviour
{
    public static event Action<Enemy> AnyEnemyDied;

    void Die()
    {
        AnyEnemyDied?.Invoke(this);
        Destroy(gameObject);
    }
}

public class ScoreManager : MonoBehaviour
{
    int score;

    void OnEnable()  { Enemy.AnyEnemyDied += AddScore; }
    void OnDisable() { Enemy.AnyEnemyDied -= AddScore; }
    void AddScore(Enemy enemy) { score += 100; }
}
```

`static` イベントは `Enemy.AnyEnemyDied` のようにクラス名で購読しますが、**シーンを切り替えても呼び出しリストは自動で消えません**。パブリッシャーごと破棄されるインスタンスイベントと異なりアプリ終了まで生き続けるため、`OnDisable` での解除を忘れると前シーンの破棄済み `ScoreManager` が残り続け、メモリリークと次シーンでの `MissingReferenceException` を招きます。

---

## 8. 演習

節ごとの練習問題（`Practice.cs`）と章末の総合演習（`Exercises.cs`）の `TODO` を実装し、次のコマンドで採点します。すべて ✅ になれば完了です。

```bash
dotnet run -- p1   # 第1節の練習のみ（p1〜p6）
dotnet run -- p    # 練習問題すべて（practice も可）
dotnet run -- ex1  # 演習1のみ（ex1〜ex9）
dotnet run -- ex   # 総合演習すべて（exercises も可）
dotnet run         # 練習問題と総合演習のすべて
```

- 最初のビルドでは未発火イベントの警告 CS0067 が出ますが、練習6・演習5・演習8・演習9 の実装で消えます
- クラス宣言行や、メソッド・プロパティ・イベントの名前・引数・型は変更しないでください
- `Enemy` と `BossPhase` は `Types.cs` に定義されています（編集不要）。演習6〜9 は演習5 の `Health` を使うため、**演習5 を先に解いてください**

| 演習 | 難易度 | 内容 | 使う知識 |
|---|---|---|---|
| 1 | ★☆☆ 基礎 | 実行結果の予想 | メソッドグループとラムダ式、キャプチャ、マルチキャスト（第1・3・5節）、(g)(h) は第5章の復習 |
| 2 | ★☆☆ 基礎 | 条件を引数で受け取って数える | `Func` 引数と `null` 扱い（第4節・第5章） |
| 3 | ★☆☆ 基礎 | 条件をラムダ式で書く | ラムダ式、引数をキャプチャして返すメソッド、境界値（第3節） |
| 4 | ★★☆ 標準 | ダメージに補正を順にかける | `Func` の `List` と 0 クランプの位置（第2・4節） |
| 5 | ★★☆ 標準 | HP の変化をイベントで知らせる | イベント発生と未購読時の `?.Invoke`（第6節・第5章） |
| 6 | ★★☆ 標準 | 敵を倒したらスコアを加算する | イベント購読とキャプチャ（第6節） |
| 7 | ★★★ 応用・設計 | スコアの購読を解除する | ラムダ式参照の保持・解除と `Dictionary` 未登録キー対策（第5・6節・第3章） |
| 8 | ★★★ 応用・設計 | 敵が全滅したらステージクリア | イベント購読から別イベントを発火する連携（第6節） |
| 9 | ★★★ 応用・設計 | ボスのフェーズ変化を監視する | `enum`（`BossPhase`）とイベント購読・発火・解除 `Detach`（第7章・本章） |

### 実装前の注意点（演習3〜7）

- **演習3（`static` フィールド）**: `IsAlive` と `IsStrong` はメソッドではなく `Func<Enemy, bool>` 型の `static` フィールドです（`=` の右側のラムダ式を書き換えます）。`MakeHpAtMost` は「`limit` 以下（`<=`）」の境界を確認してください。
- **演習4（0 にそろえる位置）**: 負の結果を `0` にそろえるのは途中の補正ごとではなく、**全補正を終えた最終結果に対してだけ** です（`damage = 10` に `[x => x - 20, x => x + 5]` をかけた結果は `0`）。
- **演習5（購読者 0 人時の `null`）**: 購読者がいないイベントを `Changed(Hp, MaxHp)` と直接呼ぶと `NullReferenceException` になるため、必ず `?.Invoke(...)` を使います。
- **演習7（ラムダ式の解除と未登録キー）**: ラムダ式を後から `-=` で解除するため `Dictionary<Health, Action>` で敵と登録ハンドラーを対応づけて保持します。`Unwatch` に未登録の敵が渡されても `KeyNotFoundException` にならないよう、`ContainsKey` で事前確認してください。

### 演習5 で作るものが、ゲームの中でどう動くか

敵やプレイヤーの HP を管理する `Health` です。HP バーは `Changed`、演出やスコアは `Died` を購読します。

| 時間 | 起きたこと | `Hp` | 発生するイベント | 理由 |
|---|---|---|---|---|
| 0 秒 | 敵が出現（`new Health(30)`） | 30 | なし | コンストラクタで初期 HP を設定 |
| 1 秒 | 購読者なしで 10 ダメージ | 20 | なし（購読者がいない） | 例外を出さず `Hp` だけを減らす |
| 2 秒 | HP バーが `Changed`、演出が `Died` を購読 | 20 | なし | 購読登録のみ |
| 3 秒 | 5 ダメージを受けた | 15 | `Changed(15, 30)` | HP バーが `15/30` へ更新 |
| 4 秒 | 0 ダメージ（`TakeDamage(0)`） | 15 | なし | 0 以下は無効で通知しない |
| 5 秒 | 10 回復（`Heal(10)`） | 25 | `Changed(25, 30)` | `Hp` が増えたため通知 |
| 6 秒 | さらに 10 回復 | 30 | `Changed(30, 30)` | `MaxHp` の `30` で止まる |
| 7 秒 | 満タンで 5 回復 | 30 | なし | `Hp` が変わらないため通知しない |
| 8 秒 | 100 ダメージを受けた | 0 | `Changed(0, 30)`、続けて `Died` | 先に HP を 0 表示してから倒れた演出へ移る |
| 9 秒 | 倒れた後に 5 ダメージ | 0 | なし | 倒れた敵への攻撃は無視（`Died` 重複防止） |
| 9 秒 | 倒れた後に 10 回復 | 0 | なし | 倒れた敵は回復で生き返らない |

### 演習6・演習7 で作るものが、ゲームの中でどう動くか

画面のスコアを管理する `ScoreBoard` です。`Watch` で登録した敵が倒れたら点数を加算し、逃走した敵は `Unwatch` で解除します。複数の `ScoreBoard` が同じ敵を `Watch` していれば両方にスコアが加算されます。

| 時間 | 起きたこと | `Score` | 理由 |
|---|---|---|---|
| 0 秒 | スライム（100 点）とドラゴン（300 点）を `Watch` | 0 | 登録時点では増えない |
| 1 秒 | スライムを倒した | 100 | `Died` が発生し 100 点加算 |
| 2 秒 | ドラゴンに 5 ダメージ | 100 | まだ倒れていないため増えない |
| 3 秒 | ドラゴンを倒した | 400 | 300 点加算（敵ごとの登録点数を使用） |
| 4 秒 | コウモリ（50 点）を `Watch` | 400 | 登録時点では増えない |
| 5 秒 | コウモリが逃げたため `Unwatch(コウモリ)` | 400 | 購読解除（演習7） |
| 6 秒 | 逃げたコウモリが別箇所で倒れた | 400 | 解除済みのため加算しない（演習7） |
| 7 秒 | ゴブリン（100 点）を `Watch` 後、同じゴブリンを 999 点で再度 `Watch` | 400 | 2 回目の `Watch` は無視（演習7） |
| 8 秒 | ゴブリンを倒した | 500 | 加算は 1 回だけで最初の 100 点を使う（演習7） |

### 演習8 で作るものが、ゲームの中でどう動くか

ステージ内の敵全滅でクリア通知を出す `StageWatcher` です。開始時に敵の `Health` リストを受け取り、全員倒れたら `Cleared` を発火します。

| 時間 | 起きたこと | `Remaining` | `Cleared` | 理由 |
|---|---|---|---|---|
| 0 秒 | `[敵A, null, 倒れた敵, 敵B]` で生成 | 2 | — | `null` と既に倒れている敵は数えない |
| 0 秒 | クリア表示が `Cleared` を購読 | 2 | — | 購読登録のみ |
| 1 秒 | 敵A を倒した | 1 | 発生しない | 敵B が残っている |
| 2 秒 | 倒れた敵A を再攻撃 | 1 | 発生しない | `Died` は 2 回目が発生しない（演習5） |
| 3 秒 | 敵B に 3 ダメージ | 1 | 発生しない | まだ倒れていない |
| 4 秒 | 敵B を倒した | 0 | 発生する | `Remaining` が 0、`IsCleared` が `true` |

敵がいないリストや `null` を渡した場合は生成時点で `Remaining = 0`・`IsCleared = true` になりますが、コンストラクタ実行中はまだ誰も購読できないため `Cleared` は発生させません（発火時は `?.Invoke()` を使用）。

### 演習9 で作るものが、ゲームの中でどう動くか

ボスの `Health`（演習5）を監視し、HP 半分以下で `Enraged`、撃破で `Defeated` へ移るたびに `PhaseChanged` を通知する `BossPhaseWatcher` です。`Detach()` で購読を解除します。

| 時間 | 起きたこと | ボス `Hp` | `Phase` | 発生する `PhaseChanged` | 理由 |
|---|---|---|---|---|---|
| 0 秒 | `new BossPhaseWatcher(boss)`（`MaxHp = 100`） | 100 | `Normal` | なし | 生存ボスは `Normal` から開始し `Changed` と `Died` を購読 |
| 1 秒 | 40 ダメージ | 60 | `Normal` | なし | 60 > 50 のため通常のまま |
| 2 秒 | 10 ダメージ | 50 | `Enraged` | `(Normal, Enraged)` | `hp * 2 <= maxHp` が成り立ち怒りフェーズへ移行 |
| 3 秒 | 30 回復 | 80 | `Enraged` | なし | 一度 `Enraged` に入ると回復しても `Normal` に戻らない |
| 4 秒 | 100 ダメージ | 0 | `Defeated` | `(Enraged, Defeated)` | `Died` を受けて撃破フェーズへ移行 |

`Normal` のボスに一撃で 100 ダメージを与えた場合、`Changed(0, 100)` では `hp > 0` を満たさないため `Enraged` を経由せず、続く `Died` で `(Normal, Defeated)` が1回だけ発生します。`Detach()` 後は購読解除済みのためダメージを受けても `Phase` は変わらず `PhaseChanged` も起きません。

詰まったときは ❌ の出力を時間順の表と照合し、第6節の実行順序の表にならってイベント発火からハンドラー復帰までの流れを追ってください。解決しなければ `/hint ch08 練習N` または `/hint ch08 演習N` でヒントを確認できます。

---

## 9. よくあるエラー

| エラー | 意味 | よくある原因 |
|---|---|---|
| CS0029 | 型を暗黙的に変換できません | `DamageModifier m = Double(10);` のように `()` を付けて呼び出し結果を代入している |
| CS0428 | メソッドグループをデリゲート以外の型へ変換できません | `int x = Double;` のように呼び出しの `()` を書き忘れている |
| CS0123 | デリゲートのシグネチャに一致するメソッドがありません | 引数の数や型が合わないメソッドを代入している |
| CS1593 | デリゲートの引数数とラムダ式の引数数が一致しません | `Action<int> a = (x, y) => ...;` のように仮引数数が誤っている |
| CS1643 | ラムダ式に値を返さない経路があります | 戻り値のある `Func` のステートメント形式で `return` を忘れている |
| CS8773 | その機能は C# 9 では使えません | `var f = () => 1;` のようにラムダ式を `var` で受けている |
| CS0070 | イベントは宣言クラス外では `+=` と `-=` の左辺にしか書けません | クラス外からイベントを直接呼ぶか `=` で代入している |
| CS0067（警告） | イベントが一度も使用されていません | 宣言したイベントを発火するコードがまだない |
| `NullReferenceException`（実行時） | `null` のデリゲート／イベントを呼び出しました | 未購読イベントを `?.Invoke` なしで呼んでいる |
| `MissingReferenceException`（Unity） | 破棄済みオブジェクトにアクセスしました | 破棄された `GameObject` がイベント購読を解除し忘れている |

コンパイルが通るのに挙動がおかしい場合は、次を疑います。

- 別の箇所に書いた同じ形のラムダ式で `-=` しており、解除できていない
- 有効化ごとの購読に対する解除がなく、同じハンドラーが多重登録されている
- `for` 文内でループ変数を直接キャプチャし、全ラムダ式が最終値を参照している
- 内部状態を更新する前にイベントを発火しており、ハンドラーが古い値を読んでいる
- `event` のない `public` デリゲートフィールドへ `=` で代入し、他クラスの登録を上書きしている

---

## 10. 確認クイズ

演習がすべて ✅ になったら、実行せずに頭の中で答えを考えてから解答を開いてください。

**Q1.** `CoinLabel` と `CoinSound` をこの順に生成したあと `wallet.Add(5);` を呼ぶと、表示と効果音はどうなりますか。また、どう修正すべきですか。

```csharp
public class Wallet
{
    public int Coins { get; private set; }
    public Action<int> CoinsChanged;
    public void Add(int amount) { Coins += amount; CoinsChanged?.Invoke(Coins); }
}
public class CoinSound
{
    public CoinSound(Wallet wallet) { wallet.CoinsChanged = PlaySound; }
    void PlaySound(int coins) { /* 効果音 */ }
}
public class CoinLabel
{
    public CoinLabel(Wallet wallet) { wallet.CoinsChanged = UpdateText; }
    void UpdateText(int coins) { /* 表示更新 */ }
}
```

<details><summary>答え</summary>

効果音は鳴りますが、表示は更新されません。後から生成された `CoinSound` の `=` が `CoinLabel` の `UpdateText` を上書き消去しているためです。①両クラスの `=` を `+=` に直し、②`Wallet` の `CoinsChanged` に `event` を付けて外部からの `=` を CS0070 で防ぎます（第6節）。
</details>

**Q2.**（Unity）第7節のボタン登録を次の `foreach` 文へ書き換えました。今度は正しく動きますか。

```csharp
int index = 0;
foreach (Button button in stageButtons)
{
    button.onClick.AddListener(() => LoadStage(index));
    index++;
}
```

<details><summary>答え</summary>

正しく動きません。どのボタンを押しても `LoadStage(3)` が呼ばれます。反復変数 `button` は反復ごとに新しくなりますが、ラムダ式がキャプチャしているのはループ外で1回だけ宣言された `index` だからです（第3節）。ループ本体内で `int stageIndex = index;` へコピーしてキャプチャすれば解消します。
</details>

**Q3.**（Unity）ショップ画面に次のスクリプトが付いています。画面を3回開いて閉じ、4回目に開いた状態でコインを1枚拾うと、効果音は何回鳴りますか。

```csharp
void OnEnable()  { wallet.CoinsChanged += coins => audioSource.PlayOneShot(coinSound); }
void OnDisable() { wallet.CoinsChanged -= coins => audioSource.PlayOneShot(coinSound); }
```

<details><summary>答え</summary>

4回鳴ります。`OnDisable` のラムダ式は `OnEnable` とは別個のデリゲートと判定されて解除されず（第5節）、開くたびに登録が積み重なります。名前付きメソッド `void PlayCoinSound(int coins)` を定義し、メソッドグループで `+=` と `-=` を対にして修正します。
</details>

**Q4.** `Wallet.Add` を次のように書いたとします。`Coins` が `10` のときに `wallet.Add(5);` を呼ぶと、第6節の `CoinLabel.Text` は何になりますか。

```csharp
public void Add(int amount) { CoinsChanged?.Invoke(Coins); Coins += amount; }
```

<details><summary>答え</summary>

`"コイン 10"` です。`Coins` を更新する前に発火しているため古い値 `10` が渡され、表示が常に1回分遅れます。ハンドラーが `wallet.Coins` を直接読む場合も同様に古い値を読むため、必ず内部状態を更新してから発火します。
</details>

**Q5.**（第6章の復習）次の `ShieldHp` で、盾を持った状態から `TakeDamage(10)` を2回呼ぶと何が起きますか。

```csharp
public class Hp
{
    public int Value { get; protected set; } = 30;
    public event Action Died;
    public virtual void TakeDamage(int damage)
    {
        if (damage <= 0 || Value <= 0) { return; }
        Value -= damage;
        if (Value <= 0) { Value = 0; Died?.Invoke(); }
    }
}
public class ShieldHp : Hp
{
    bool hasShield = true;
    public override void TakeDamage(int damage)
    {
        if (hasShield) { hasShield = false; return; }
        TakeDamage(damage);
    }
}
```

<details><summary>答え</summary>

1回目は盾が壊れるだけで `Value` は `30` のまま、2回目で `Stack overflow.` により異常終了します。末尾の `TakeDamage(damage);` に `base.` がないため無限再帰しているためです（第6章 第3節）。`base.TakeDamage(damage);` に直せば基底クラス `Hp` で HP 減少と `Died` 発火が行われます。
</details>

---

## まとめ

- デリゲートは特定シグネチャのメソッド参照を保持する参照型です。`()` なしのメソッドグループを代入でき、インスタンスメソッドでは対象オブジェクト参照も保持されます
- 標準の `Action<...>` は戻り値なし用、`Func<...>` は戻り値あり用（末尾の型が戻り値）です
- ラムダ式（`x => x * 2`）はその場で書く無名メソッドです（C# 9 では `var` 不可）。外側の変数そのものをキャプチャするため、`for` 文内ではループ本体にローカルコピーを作ってキャプチャします
- 条件や処理を `Func`・`Action` で受け取ると走査処理などを共通化できます。`List` のメソッドや LINQ も同じ仕組みですが、Unity の `Update` 内での LINQ 使用は GC 発生の原因になりえます
- マルチキャストデリゲートは不変で、`+=` / `-=` で新インスタンスを生成します。ラムダ式は記述箇所ごとに別個になるため、解除時は変数へ保持するかメソッドグループを使います。未登録時は `null` のため `?.Invoke(...)` で呼び出します
- `event` 修飾子は宣言クラス外からの操作を `+=` と `-=` に限定します。参照保持によるメモリリークや `MissingReferenceException` を防ぐため、購読と解除は必ず一対にします
- Unity の `Button.onClick` は `UnityEvent` で `AddListener` / `RemoveListener` を使います。`MonoBehaviour` の C# イベントは `OnEnable` で購読し `OnDisable` で解除するのが基本で、`static` イベントはシーンをまたいでも残るため解除忘れに注意します

これで Part 1（C# の土台）は完了です。次の第9章からは Part 2 に入り、Unity エディタで `GameObject`・`Component`・`MonoBehaviour`・Inspector と `[SerializeField]` を扱い、これまで読んできたスクリプトを実際に動かします。
