# 第8章 デリゲート・イベント・ラムダ

## 目次

- [この章のゴール](#この章のゴール)
- [0. C との違い](#0-c-との違い)
- [1. デリゲート: メソッドへの参照を表す型](#1-デリゲート-メソッドへの参照を表す型)
  - [デリゲート型の宣言](#デリゲート型の宣言)
  - [デリゲート変数への代入と呼び出し](#デリゲート変数への代入と呼び出し)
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
  - [演習3 を書く前に](#演習3-を書く前に)
  - [演習4 を書く前に（第4章・第6章の復習: 0 にそろえる場所）](#演習4-を書く前に第4章第6章の復習-0-にそろえる場所)
  - [演習5 で作るものが、ゲームの中でどう動くか](#演習5-で作るものがゲームの中でどう動くか)
  - [演習5 を書く前に（第5章の復習: null）](#演習5-を書く前に第5章の復習-null)
  - [演習6・演習7 で作るものが、ゲームの中でどう動くか](#演習6演習7-で作るものがゲームの中でどう動くか)
  - [演習7 を書く前に（第3章・第4章の復習: 無いキー）](#演習7-を書く前に第3章第4章の復習-無いキー)
  - [演習8 で作るものが、ゲームの中でどう動くか](#演習8-で作るものがゲームの中でどう動くか)
- [9. よくあるエラー](#9-よくあるエラー)
- [10. 確認クイズ](#10-確認クイズ)
- [まとめ](#まとめ)

## この章のゴール

この章を終えると、次のことができるようになります。

- デリゲート型の変数へメソッドを代入して呼び出せ、`Action<int>` や `Func<Enemy, bool>` の型表記から引数と戻り値の形を読み取れます
- ラムダ式を記述でき、外側の変数をキャプチャした場合にいつの時点の値が使われるかを予想できます
- 条件や処理を `Func`・`Action` の引数として受け取るメソッドを書けます
- `event` を宣言して発生させ、別のクラスから `+=` で購読し `-=` で解除でき、購読者がいない場合に `null` になる点に注意できます
- Unity の `onClick.AddListener` や `OnEnable`・`OnDisable` によるイベント購読と解除のコードを読み、`for` 文内のラムダ式で起きる不具合を防げます

第7章の最後で、警備兵が倒れたときにスコアの加算・残り敵数表示の更新・効果音の再生を行う場面を挙げました。これらの処理をすべて `Guard` クラスの中に直接書くと、`Guard` はスコア管理・UI 表示・サウンド再生の各クラスへの参照をフィールドに持つことになります。その結果、UI やスコアのないテスト用シーンで `Guard` だけを配置できなくなり、「敵を10体倒したら実績を解除する」といった新機能を追加するたびに `Guard` 自体を書き換える必要が生じます。

この章では、`Guard` 側は「倒れた」という通知を発信するだけにとどめ、通知を受け取りたい側がそれぞれの処理を登録する仕組みを学びます。C# ではこの仕組みを **イベント** と呼びます。イベントを扱う前提として、メソッドへの参照を値として保持する型である **デリゲート** と、名前のないメソッドをその場で書く **ラムダ式** を順に確認します。

---

## 0. C との違い

C 言語では、関数を変数へ代入して後から呼び出すときに関数ポインタを使います。

```c
// C
typedef int (*DamageModifier)(int damage);

int double_damage(int damage) { return damage * 2; }

DamageModifier m = double_damage;
int r = m(10);      // 20
```

特定の構造体データを扱う関数を後から呼び出してもらう（コールバック）場合は、関数ポインタとは別にデータへのポインタ `void *` を組にして保持するのが一般的です。

```c
// C
typedef void (*DeathCallback)(void *userdata);

struct Enemy {
    int hp;
    DeathCallback on_death;     // 倒れたときに呼ぶ関数
    void *on_death_userdata;    // その関数に渡すデータ（スコアの構造体など）
};
```

C# で関数ポインタの役割を担う仕組みが **デリゲート** です。C の関数ポインタと比べると、次の違いがあります。

| 項目 | C | C# |
|---|---|---|
| 関数を変数へ入れる | 関数ポインタを使います | デリゲート型の変数を使います（第1節） |
| 型の書き方 | `typedef int (*F)(int);` のように宣言します | `delegate int F(int x);` と宣言するか、標準の `Func<int, int>` を使います（第2節） |
| オブジェクトのデータを使う関数 | 関数ポインタとは別に `void *` でデータを渡します | インスタンスメソッドを代入すると、対象オブジェクトへの参照も一緒にデリゲートへ保持されます |
| その場で無名関数を書く | 書けません。別の場所で名前付き関数を定義します | ラムダ式で名前のないメソッドをその場で記述できます（第3節） |
| 外側のローカル変数の参照 | `void *` で構造体などを渡します | ラムダ式から外側のローカル変数を直接参照できます（キャプチャ、第3節） |
| 複数の関数の登録 | 関数ポインタ配列を自分で管理します | `+=` で1つのデリゲートに複数メソッドを登録できます（第5節） |
| 呼び出し権限の制限 | 言語上の制限はありません | `event` 修飾子を付けると、クラス外からは登録と解除だけに制限されます（第6節） |
| 型の検査 | キャストすれば引数の異なる関数ポインタも代入できます | 引数と戻り値の型（シグネチャ）が一致しないメソッドはコンパイルエラーになります |

---

## 1. デリゲート: メソッドへの参照を表す型

**デリゲート**（delegate）は、特定の引数リストと戻り値の型（シグネチャ）を持つメソッドへの参照を値として保持する参照型です。デリゲート型の変数へメソッドを代入しておけば、後からその変数を通じてメソッドを呼び出せます。

### デリゲート型の宣言

```csharp
public delegate int DamageModifier(int damage);
```

| 部分 | 意味 |
|---|---|
| `delegate` | デリゲート型を宣言するキーワードです |
| `int` | この型の変数に代入できるメソッドの戻り値の型です |
| `DamageModifier` | 宣言するデリゲート型の名前です |
| `(int damage)` | 代入できるメソッドの引数リストです。`int` を1つ受け取るメソッドだけが一致します。仮引数名 `damage` は説明用であり、代入するメソッド側の引数名と一致させる必要はありません |

この宣言により、「`int` を1つ受け取って `int` を返すメソッドへの参照を保持できる型」として `DamageModifier` が定義されます。C の `typedef int (*DamageModifier)(int damage);` に相当します。

### デリゲート変数への代入と呼び出し

```csharp
static int Double(int damage)
{
    return damage * 2;
}

static int ReduceByArmor(int damage)
{
    return damage - 3;
}

DamageModifier modifier = Double;
int a = modifier(10);        // 20
modifier = ReduceByArmor;
int b = modifier(10);        // 7
```

| 行 | 意味 |
|---|---|
| `DamageModifier modifier = Double;` | `modifier` に `Double` メソッドへの参照を代入します。`Double` の後ろに `()` を付けない点に注意してください。`()` を付けずに記述したメソッド名は **メソッドグループ** と呼ばれ、デリゲートへ変換されます。`Double(10)` と書くと呼び出し結果の `int` になるため CS0029 エラーになります |
| `int a = modifier(10);` | `modifier` が指すメソッドを引数 `10` で呼び出します。`Double` が入っているため `20` が返ります |
| `modifier = ReduceByArmor;` | `modifier` が指すメソッドを `ReduceByArmor` へ差し替えます |
| `int b = modifier(10);` | 同じ `modifier(10)` でも `ReduceByArmor` が実行され、`7` が返ります |

ゲーム開発では、装備中の武器やバフに応じてダメージ計算式を切り替えたい場面などで活用できます。装備変更時に `modifier` を差し替えておけば、攻撃側のコードは `modifier(damage)` と書くだけで済み、武器ごとの `if` 分岐を並べずに済みます。

C# のデリゲートは型安全であり、引数や戻り値の型が一致しないメソッドを代入しようとするとコンパイルエラーになります。たとえば引数も戻り値もない `void Jump()` を `DamageModifier` へ代入すると CS0123 エラーが発生します。

### インスタンスメソッドの代入と対象オブジェクトの保持

ここまでの `Double` と `ReduceByArmor` は `static` メソッドでした。デリゲートには、オブジェクトに属するインスタンスメソッドも代入できます。

```csharp
Enemy slime = new Enemy("スライム", 30, 5);
Action<int> hit = slime.TakeDamage;   // Action<int> は第2節で扱います
hit(10);                              // slime.TakeDamage(10) と同じ処理を実行します
```

`static` メソッドを代入したデリゲートはメソッドへの参照だけを保持しますが、`slime.TakeDamage` のようなインスタンスメソッドを代入したデリゲートは、「`TakeDamage` メソッドへの参照」と「そのメソッドを実行する対象オブジェクト（`slime` が指していた `Enemy` インスタンス）への参照」の組を保持します。C で関数ポインタと `void *userdata` を別々に保持していた構造を、デリゲート1つで安全に扱える仕組みです。

このときデリゲートに保持されるのは、デリゲートを作成した時点で変数 `slime` に入っていたオブジェクト参照のコピーです。第5章で確認した参照のコピーと同じく、デリゲートを作ったあとで変数 `slime` に別の `Enemy` インスタンスを代入し直しても、`hit(10)` がダメージを与える対象は元のスライムのまま変わりません。

---

## 2. Action と Func

毎回 `delegate` を自前で宣言するのは手間がかかるため、C# の `System` 名前空間には汎用的なデリゲート型があらかじめ用意されています。実際の C# や Unity のコードでも、独自のデリゲート型を宣言するより、これらの標準型を使うのが一般的です。

| 型 | 代入できるメソッド | 例 |
|---|---|---|
| `Action` | 引数なし、戻り値なし（`void`） | `void Jump()` |
| `Action<int>` | `int` を1つ受け取り、戻り値なし | `void TakeDamage(int damage)` |
| `Action<int, int>` | `int` を2つ受け取り、戻り値なし | `void ShowHp(int hp, int maxHp)` |
| `Func<int>` | 引数なし、`int` を返す | `int GetScore()` |
| `Func<int, int>` | `int` を1つ受け取り、`int` を返す | `int Double(int damage)` |
| `Func<Enemy, bool>` | `Enemy` を1つ受け取り、`bool` を返す | `bool IsWeak(Enemy e)` |

読み分けの規則は2つだけです。`Action` は戻り値のないメソッド用で、`< >` の中には引数の型だけを順に並べます。`Func` は戻り値のあるメソッド用で、`< >` の中の **末尾の型が戻り値の型** になり、それより前に並んだ型が引数の型になります。したがって `Func<Enemy, bool>` は「`Enemy` を受け取って `bool` を返すメソッド」を表し、「`Enemy` と `bool` を受け取る」という意味ではありません。

第1節で宣言した `DamageModifier` と `Func<int, int>` はシグネチャが同じであるため、`Func<int, int> modifier = Double;` と書いて同じように利用できます。

この `< >` の記法は第3章の `List<int>` や `Dictionary<string, int>` と同じ **ジェネリック**（generic）です。扱う型をクラスやデリゲートの利用時に指定できるようにする仕組みです。

なお、.NET には `Predicate<T>`（`T` を受け取り `bool` を返す）や `Comparison<T>`（`T` を2つ受け取り `int` を返す）といった標準デリゲート型もあります。第4節の `List` のメソッドで登場しますが、シグネチャの対応は `Func` と同じため、コードを読む際は対応する `Func` と同様に読み取れます。

---

## 3. ラムダ式

第1節ではデリゲートへ渡すために別の場所へ名前付きメソッドを定義しましたが、2倍にするだけといった短い処理のたびにメソッドを宣言するとコードが散らばります。**ラムダ式**（lambda expression）は、名前のないメソッド（匿名関数）をデリゲートが必要なその場で直接記述するための構文です。

```csharp
Func<int, int> twice = x => x * 2;
int r = twice(10);   // 20
```

| 部分 | 意味 |
|---|---|
| `Func<int, int> twice` | `int` を受け取って `int` を返すデリゲート変数 `twice` を宣言します |
| `x` | ラムダ式の仮引数です。型を省略していますが、代入先の `Func<int, int>` からコンパイラが `int` 型と推論します |
| `=>` | 左側が仮引数、右側が処理本体であることを区切る **ラムダ宣言演算子** です |
| `x * 2` | ラムダ式の本体です。この式の評価結果がそのまま戻り値になります |

このラムダ式は、次のメソッドを定義して `twice = Double;` と代入した場合と同じ働きをします。

```csharp
static int Double(int x)
{
    return x * 2;
}
```

C# 9（Unity 6 の上限）では、ラムダ式自体から変数の型を自動推論する機能が使えません。そのため `var twice = (int x) => x * 2;` のように `var` で受けようとすると CS8773 エラーになります（C# 10 から導入された機能です）。ラムダ式を変数へ入れる際は、`Func<int, int>` のようにデリゲート型を明示して宣言します。

### 式形式とステートメント形式

ラムダ式は引数の個数や本体の長さに応じて次のように書き分けます。

| 形式 | 例 | 説明 |
|---|---|---|
| 引数なし | `() => Console.WriteLine("ジャンプ")` | 引数がない場合は空の `()` を書きます |
| 引数1つ | `x => x * 2` | 引数が1つで型を省略する場合は `( )` を省けます。`(x) => x * 2` でも同じです |
| 引数2つ以上 | `(hp, max) => hp * 2 <= max` | 引数が2つ以上の場合は `( )` で囲み `,` で区切ります |
| 引数の型を明示 | `(int x) => x * 2` | 型を明示することもできますが、通常は推論に任せて省略します |
| ステートメント形式 | `x => { int y = x * 2; return y + 1; }` | `{ }` で囲むと複数の文を書けます。戻り値のあるデリゲートでは `return` が必要です |

`=>` の右側に単一の式を書く形を **式形式のラムダ**（expression lambda）、`{ }` 内に文を並べる形を **ステートメント形式のラムダ**（statement lambda）と呼びます。戻り値のある `Func` に対してステートメント形式で `return` を書き忘れると CS1643 エラーになります。

記号 `=>` は、第4章の式形式メンバー（`public bool IsDead => Hp <= 0;`）や第2章の `switch` 式でも使いました。見た目は同じ記号ですが別の構文です。`=>` の左側に引数リスト（`x =>` や `() =>`）があればラムダ式、プロパティやメソッド宣言の直後にあれば式形式メンバー、`switch { }` の中にあれば `switch` 式のパターンと結果の区切りとして見分けます。

### クロージャと変数のキャプチャ

ラムダ式の本体からは、ラムダ式の外側のスコープにあるローカル変数や仮引数を参照できます。ラムダ式が外側の変数を取り込んで参照する仕組みを **キャプチャ**（capture）と呼び、キャプチャした変数と関数本体をひとまとまりにした実体を **クロージャ**（closure）と呼びます。

```csharp
int bonus = 5;
Func<int, int> addBonus = x => x + bonus;
bonus = 100;
int r = addBonus(10);
```

この `r` は `15` ではなく `110` になります。ラムダ式がキャプチャするのは作成時点の `bonus` の値（`5`）のコピーではなく、変数 `bonus` そのもの（記憶場所）だからです。したがって `addBonus(10)` を呼んだ時点で `bonus` に格納されている最新の値 `100` が読み取られます。

この挙動は、第1節で見たメソッドグループ `slime.TakeDamage` の代入とは異なります。`Action<int> hit = slime.TakeDamage;` は作成時点の参照のコピーを保持するため、後から `slime` を別の敵に差し替えても元のスライムが対象のままです。一方、ラムダ式 `() => slime.TakeDamage(10)` は変数 `slime` そのものをキャプチャするため、呼び出し時点で `slime` が指している敵に対して `TakeDamage` が実行されます。

C 言語でローカル変数へのポインタを関数外へ返すと、関数終了時にスタック上の変数が破棄されて無効なポインタになってしまいます。C# のクロージャではこの問題が起きません。コンパイラがキャプチャ対象の変数を自動的にヒープ上のオブジェクト（裏で生成されるクラスのフィールド）へ移すため、元のメソッドが終了したあとも、そのラムダ式（デリゲート）が参照されている限り変数は生き続けます。この性質を利用すると、引数の値ごとに振る舞いを変えたラムダ式をメソッドから生成して返せます。

```csharp
static Func<int, int> MakeArmor(int armor)
{
    return damage => damage - armor;
}

Func<int, int> leather = MakeArmor(2);
Func<int, int> iron = MakeArmor(5);
int a = leather(10);   // 8
int b = iron(10);      // 5
```

| 行 | 意味 |
|---|---|
| `static Func<int, int> MakeArmor(int armor)` | 戻り値の型が `Func<int, int>` であり、計算処理を表すデリゲートを生成して返します |
| `return damage => damage - armor;` | 仮引数 `armor` をキャプチャしたラムダ式を作成して返します |
| `MakeArmor(2)` と `MakeArmor(5)` | `MakeArmor` を呼ぶたびに別の仮引数 `armor` が生成されます。`leather` は `2` を持つ変数、`iron` は `5` を持つ変数をそれぞれ独立してキャプチャします |

ゲームでは「防御力 2 の鎧」「防御力 5 の鎧」のように、同じ構造でパラメーターだけが違う計算処理や判定条件を量産したい場面で使います。演習3の `MakeHpAtMost` はこの形で実装します。

### for 文と foreach 文でのキャプチャの違い

ラムダ式が「変数そのもの」をキャプチャする仕様は、`for` 文の中でラムダ式を作るときに意図しない動作を招くことがあります。

```csharp
List<Action> actions = new List<Action>();
for (int i = 0; i < 3; i++)
{
    actions.Add(() => Console.WriteLine(i));
}
actions[0]();
```

この `actions[0]()` は `0` ではなく `3` を出力します。`for` 文の初期化部で宣言した `int i` はループ全体を通じて1つだけ確保される変数であり、反復のたびに同じ記憶場所が `0`・`1`・`2`・`3` と書き換えられるからです。3つのラムダ式はいずれもその同じ変数 `i` を共有してキャプチャしているため、ループ終了後に呼び出すと終了時の値 `3` が読まれます。

`for` 文の各反復の値をラムダ式ごとに独立して保持したい場合は、ループ本体の中で新しいローカル変数へコピーし、そのローカル変数をキャプチャします。ループ本体内で宣言された変数は反復ごとに別個の記憶場所として確保されるため、各ラムダ式がそれぞれの回の値を保持します。

```csharp
for (int i = 0; i < 3; i++)
{
    int index = i;                               // 反復ごとに新しい変数として確保される
    actions.Add(() => Console.WriteLine(index));
}
```

一方、`foreach` 文の反復変数（第3章）は、C# 5 以降の仕様により反復ごとに新しい変数として扱われます。そのため `foreach (int v in array)` の `v` 自体をラムダ式でキャプチャした場合は、反復ごとに独立した変数がキャプチャされ、上のような共有問題は起きません。ただし、`foreach` の外で宣言したカウンタ変数などをキャプチャすれば、`for` 文と同じように1つの変数が共有されます。

この `for` 文でのキャプチャの挙動は、Unity で複数のボタンへクリック処理を登録するときによく問題になります（第7節）。

---

## 4. メソッドに処理を渡す

### Func による条件の受け取り

デリゲートはメソッドの引数としても渡せます。「条件に合う最初の敵を探す」メソッドを、判定条件を `Func` で受け取る形にすると次のようになります。

```csharp
static Enemy FindFirst(List<Enemy> enemies, Func<Enemy, bool> condition)
{
    foreach (Enemy e in enemies)
    {
        if (condition(e))
        {
            return e;
        }
    }
    return null;
}

Enemy firstDead = FindFirst(enemies, e => e.IsDead);
Enemy firstWeak = FindFirst(enemies, e => e.Hp <= 10);
```

| 行 | 意味 |
|---|---|
| `Func<Enemy, bool> condition` | `Enemy` を1体受け取り、条件を満たせば `true` を返す判定処理を仮引数で受け取ります |
| `if (condition(e))` | 受け取ったデリゲートを要素 `e` に対して呼び出します |
| `return null;` | 該当する敵が見つからなければ `null` を返します（第5章） |
| `FindFirst(enemies, e => e.IsDead)` | 「倒れている」という条件をラムダ式で渡します |
| `FindFirst(enemies, e => e.Hp <= 10)` | 同じ `FindFirst` に「HP が 10 以下」という別の条件を渡します |

条件を引数で受け取らない場合、`FindFirstDead` や `FindFirstWeak` のように条件ごとに似たループを重複して書くことになります。条件をデリゲートで渡す設計にすれば、走査のループは `FindFirst` の1か所に集約できます。演習2の `CountIf` はこの形で実装します。

### List のメソッドへの条件の受け渡し（読めれば十分）

`List<T>` には、このように条件や処理をデリゲートで受け取るメソッドが標準で用意されています。Unity プロジェクトやサンプルコードでも頻繁に使われるため、読み方を確認しておきます（この章の演習では使いません）。

| コード | 意味 |
|---|---|
| `enemies.Find(e => e.IsDead)` | 条件を満たす最初の要素を返します。見つからない場合は型の既定値（参照型なら `null`）を返します |
| `enemies.RemoveAll(e => e.IsDead)` | 条件を満たす要素をすべて削除し、削除した件数を返します。第3章で触れた、`foreach` 中の `Remove` による `InvalidOperationException` を避けられます |
| `enemies.Sort((a, b) => a.Hp.CompareTo(b.Hp))` | `Hp` の昇順に並べ替えます。`CompareTo` は `a` が小さければ負、等しければ `0`、大きければ正の整数を返します |
| `enemies.ForEach(e => e.TakeDamage(5))` | すべての要素に対して同じ処理を実行します |

### LINQ の基本と Unity での注意点（読めれば十分）

ファイルの先頭に `using System.Linq;` を書くと、**LINQ**（Language-Integrated Query）と呼ばれるコレクション操作用の拡張メソッド群が使えるようになります。いずれも条件や変換処理をラムダ式で渡します。

| コード | 意味 |
|---|---|
| `enemies.Where(e => !e.IsDead).ToList()` | 倒れていない敵だけを抽出した新しい `List` を作成します。`ToList()` を付けないと `List` 型にはなりません |
| `enemies.Count(e => e.IsDead)` | 条件を満たす敵の数を返します |
| `enemies.Sum(e => e.AttackPower)` | 攻撃力の合計値を返します |
| `enemies.Any(e => e.Hp <= 10)` | HP が 10 以下の敵が1体でもいれば `true` を返します |
| `enemies.OrderBy(e => e.Hp).ToList()` | `Hp` の小さい順に並べ替えた新しい `List` を作成します |

LINQ を使うと処理の意図を短く記述できますが、Unity ではメモリ確保のコストに注意が必要です。`Where` や `OrderBy`、`ToList()` などのメソッドは呼び出しのたびに内部でイテレーターオブジェクトや新しいコレクションをヒープ上へ割り当てます（キャプチャを伴うラムダ式ではクロージャオブジェクトも確保されます）。毎フレーム実行される `Update` の中で LINQ を使うと不要なオブジェクトが急速に蓄積し、ガベージコレクション（GC）が頻繁に走ってゲームが一瞬停止する（フレーム落ちする）原因になりえます。

初期化時やボタン押下時など実行頻度の低い処理では問題になりにくいものの、毎フレーム呼ばれる箇所では `for` や `foreach` で書き換えられないかを検討してください。この教材の演習では LINQ を使わずに実装します。

---

## 5. マルチキャストデリゲート

### 呼び出しリストへの追加と削除

C# のデリゲートは1つの変数に複数のメソッド参照をまとめて保持できます。複数のメソッドを保持したデリゲートを **マルチキャストデリゲート**（multicast delegate）と呼び、内部に並んだメソッド参照の列を **呼び出しリスト**（invocation list）と呼びます。

```csharp
static void PlaySound() { Console.WriteLine("効果音"); }
static void ShowDust()  { Console.WriteLine("砂ぼこり"); }

Action onJump = PlaySound;
onJump += ShowDust;
onJump();             // 「効果音」「砂ぼこり」の順に表示されます
onJump -= PlaySound;
onJump();             // 「砂ぼこり」だけが表示されます
```

| 行 | 意味 |
|---|---|
| `Action onJump = PlaySound;` | `onJump` に `PlaySound` を登録します |
| `onJump += ShowDust;` | `onJump` の呼び出しリスト末尾に `ShowDust` を追加します。`PlaySound` も残ります |
| `onJump();` | 呼び出しリストに入っているメソッドを登録順にすべて呼び出します |
| `onJump -= PlaySound;` | 呼び出しリストから `PlaySound` を取り除きます |

なお、デリゲート自体は不変（イミュータブル）なオブジェクトです。`+=` や `-=` は既存のデリゲートの中身を直接書き換えるのではなく、要素を追加または削除した新しいデリゲートインスタンスを生成して変数へ再代入します。

呼び出しリストの途中でいずれかのメソッドが例外を送出すると、そこで処理が中断され、それより後ろに登録されていたメソッドは呼ばれません。また、戻り値のある `Func` に複数メソッドを登録して呼び出した場合、すべてのメソッドは実行されますが、呼び出し元が受け取れる戻り値は最後に実行されたメソッドの結果だけです。そのため、マルチキャストデリゲートは通常 `Action` のような戻り値のない型で使います。

### デリゲートの等価判定とラムダ式の解除

`-=` 演算子は、呼び出しリストの末尾から渡されたデリゲートと等価な要素を探し、一致した1件を取り除きます。2つのデリゲートが等価と判定される条件は、「同じメソッドを指していること」と、「インスタンスメソッドの場合は対象オブジェクトの参照が同一であること」の2点です。メソッドグループ `PlaySound` は何度書いても同じメソッドを指すため、`-=` で問題なく取り除けます。

しかし、ラムダ式では事情が異なります。コンパイラはラムダ式を記述した箇所ごとに別個の匿名メソッドを生成し、さらに変数をキャプチャしている場合は実行のたびに新しいクロージャオブジェクトを生成します。そのため、見た目がまったく同じラムダ式を `+=` と `-=` に別々に書いても、両者は等価なデリゲートとは見なされません。

```csharp
int count = 0;
Action onJump = () => count++;
onJump -= () => count++;   // 上のラムダ式とは別個のものと判定されるため、何も取り除かれません
onJump();                  // count は 1 になります
```

`-=` で一致する要素が見つからなかった場合、コンパイルエラーも実行時エラーも出ず、呼び出しリストは変化しません。ラムダ式を後から `-=` で解除したい場合は、あらかじめデリゲートを変数やフィールドへ保持し、`+=` と `-=` の両方で同じ参照を渡します。

```csharp
Action handler = () => count++;
onJump += handler;
onJump -= handler;         // 同じデリゲート参照のため、正しく取り除かれます
```

### 未登録のデリゲートと null 条件呼び出し

デリゲートは参照型であるため、メソッドを1つも登録していない状態では `null` になります。また、登録済みのメソッドを `-=` ですべて取り除いたあとも `null` に戻ります。`null` のデリゲートをそのまま呼び出すと `NullReferenceException` が発生します（第5章）。

```csharp
Action onJump = null;
onJump();              // NullReferenceException が発生します
onJump?.Invoke();      // null の場合は何もせずスキップします
```

`onJump()` という記法は、デリゲート型が持つ `Invoke` メソッドを呼び出す `onJump.Invoke()` の省略形です。ここに第5章の null 条件演算子 `?.` を組み合わせた `onJump?.Invoke()` を使えば、`onJump` が `null` のときは何も実行されません。登録者が0人の可能性があるデリゲート、特に第6節で扱うイベントを呼び出す際は、原則として `?.Invoke(...)` を使います。

---

## 6. イベント

### public なデリゲートフィールドで起きる問題

コインの枚数が変化したことを UI 表示や効果音のクラスへ通知したいとします。ここまでの知識だけで書くと、次のようなクラスになります。

```csharp
public class Wallet
{
    public int Coins { get; private set; }
    public Action<int> CoinsChanged;     // コインの枚数が変わったら呼び出します

    public void Add(int amount)
    {
        Coins += amount;
        CoinsChanged?.Invoke(Coins);
    }
}
```

この設計では `CoinsChanged` が単なる `public` フィールドであるため、クラスの外側から自由に操作できてしまい、次の2つの問題が起きます。

| 外部からの操作 | 起きる問題 |
|---|---|
| `wallet.CoinsChanged = UpdateLabel;` | `+=` ではなく `=` で代入すると、他のクラス（効果音など）が先に登録していたメソッドがすべて上書きされて消えます。`=` と `+=` は1文字違いのため、書き間違えても発見が遅れます |
| `wallet.CoinsChanged(9999);` | 実際の `Coins` は増えていないのに、外部コードが「9999 枚になった」と勝手に通知を発火できてしまいます。表示と内部データに食い違いが生じます |

### event 修飾子によるアクセス制限

デリゲート型のフィールド宣言に **`event`** 修飾子を付けると、そのイベントを宣言したクラスの外部から行える操作が `+=`（登録）と `-=`（解除）だけに制限されます。

```csharp
public class Wallet
{
    public int Coins { get; private set; }
    public event Action<int> CoinsChanged;

    public void Add(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Coins += amount;
        CoinsChanged?.Invoke(Coins);
    }
}
```

| 行 | 意味 |
|---|---|
| `public event Action<int> CoinsChanged;` | `Action<int>` 型の **イベント** `CoinsChanged` を宣言します。`int` を1つ受け取る戻り値なしのメソッドを登録できます |
| `Coins += amount;` | 先に内部の状態（コインの枚数）を更新します |
| `CoinsChanged?.Invoke(Coins);` | 更新後の枚数を引数にして、登録済みのすべてのメソッドを呼び出します。これをイベントを **発生させる**（raise）と言います。購読者がいない場合は `null` なので `?.` で安全にスキップします |

`event` を付けた `Wallet` に対し、外部コードから `wallet.CoinsChanged = UpdateLabel;` や `wallet.CoinsChanged(9999);` を書くとコンパイルエラー（CS0070）になります。イベントを発生させたり `=` で代入したりできるのは、そのイベントを宣言したクラス（ここでは `Wallet`）の内部に限られます（派生クラスからであっても、基底クラスで宣言されたイベントを直接発生させることはできません）。

イベントを発生させる側（`Wallet`）を **パブリッシャー**（publisher）、`+=` でメソッドを登録して通知を受け取る側を **サブスクライバー**（subscriber）と呼びます。イベントへメソッドを登録する操作を **購読する**（subscribe）、`-=` で取り除く操作を **購読を解除する**（unsubscribe）、登録するメソッドを **イベントハンドラー**（event handler）と呼びます。

### イベントの購読と実行の流れ

次に、`Wallet` のイベントを `CoinLabel` クラスが購読するコードを示します。

```csharp
public class CoinLabel
{
    public string Text { get; private set; }

    public CoinLabel(Wallet wallet)
    {
        Text = "コイン 0";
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

| 行 | 意味 |
|---|---|
| `wallet.CoinsChanged += OnCoinsChanged;` | `wallet` の `CoinsChanged` イベントを購読します。インスタンスメソッドのため、「`OnCoinsChanged`」と「この `CoinLabel` インスタンスへの参照」の両方がデリゲートへ入ります（第1節） |
| `private void OnCoinsChanged(int coins)` | イベントハンドラーです。`Action<int>` に合わせて `int` を1つ受け取る形にしています。慣例として、イベントハンドラー名には `On` を先頭に付ける命名がよく使われます |
| `wallet.Add(5);` | 下の表の順番で処理が実行されます |

`wallet.Add(5);` を実行したときの流れは次のとおりです。

| 順番 | 実行される行 | 起きること |
|---|---|---|
| 1 | `Wallet` の `Coins += amount;` | `Coins` が `5` に更新されます |
| 2 | `Wallet` の `CoinsChanged?.Invoke(Coins);` | `CoinsChanged` に登録されている `CoinLabel` の `OnCoinsChanged` が引数 `5` で呼び出されます |
| 3 | `CoinLabel` の `Text = $"コイン {coins}";` | `Text` が `"コイン 5"` に更新されます |
| 4 | `Wallet` の `Add` へ戻る | `Add` メソッドの実行が完了します |

このコードでは、`Wallet` の中に `CoinLabel` という型名が一切現れません。`Wallet` は「枚数が変わった」という事実を通知するだけで、誰が受け取って何をするかを知らなくて済みます。コイン取得時に効果音を追加したくなった場合も、サウンド側のクラスが `wallet.CoinsChanged += ...;` と購読を追加するだけで済み、`Wallet` のコードは変更不要です。これが、章の冒頭で挙げた依存関係の問題に対する解決策になります。

イベントはラムダ式でも購読できます。

```csharp
wallet.CoinsChanged += coins => Console.WriteLine($"コインが {coins} 枚になった");
```

ただし第5節で説明したとおり、このように無名のラムダ式を直接 `+=` すると、後から `-=` で購読を解除できません。解除が必要になる場面では、メソッドグループを使うか、ラムダ式をフィールドや変数へ保持しておきます。

### 購読解除を忘れた場合の影響

パブリッシャーのイベントの呼び出しリストには、サブスクライバーのインスタンスメソッド経由でサブスクライバー本体への参照が保持されます（第1節）。そのため、サブスクライバー側がもう使われなくなっても、購読を解除しない限りパブリッシャーから参照され続けます。

この参照保持は2つの実害をもたらします。1つは、不要になったはずのイベントハンドラーがイベント発生のたびに呼ばれ続けることです。たとえばショップ画面を開くたびに `CoinLabel` を生成して購読し、閉じるときに解除を忘れると、10回開閉した時点で使われていない10個の `CoinLabel` のハンドラーが毎回すべて実行されます。もう1つは **メモリリーク** です。パブリッシャーが生きている間、イベントの呼び出しリストから参照されているサブスクライバーは「まだ使用中」と見なされ、ガベージコレクタ（GC）によってメモリから回収されません。Unity では、破棄済みの `GameObject` に付いていたハンドラーが呼ばれて `MissingReferenceException` が発生する原因にもなります（第7節）。

イベントを購読したら、ライフサイクルの終了時に必ず `-=` で解除する、と常に一対で設計してください。

### .NET 標準の EventHandler パターン

.NET の標準ライブラリでは、イベントの型に `Action` ではなく `EventHandler` や `EventHandler<T>` を使う慣習があります。

```csharp
public event EventHandler<int> CoinsChanged;

private void OnCoinsChanged(object sender, int coins) { /* ... */ }
```

この形式のイベントハンドラーは、第1引数 `sender` にイベントを発生させたオブジェクト自身を受け取ります。Unity のゲームスクリプトでは記述が簡潔な `Action` を使う場面が多く、この教材の演習でも `Action` を使います。サンプルコードやライブラリで `(object sender, ...)` という引数を持つメソッドを見かけたら、この標準パターンに従ったイベントハンドラーとして読み取ってください。

---

## 7. Unity ではこう見える

### ボタンの onClick と UnityEvent

Unity の UI ボタン（`Button` コンポーネント）の Inspector には「On Click ()」という欄があり、クリック時に呼び出す `GameObject` とメソッドをエディタ上で設定できます。この欄の実体は `Button` が持つ `onClick` フィールドで、型は **UnityEvent** です。`UnityEvent` は、登録したメソッドをまとめて呼び出す点では C# の `event` と似ていますが、Inspector からシリアライズして登録できる点が異なります。

スクリプトからリスナーを登録・解除するときは、`+=`・`-=` ではなく `AddListener` と `RemoveListener` を使います。

```csharp
[SerializeField] Button startButton;

void Start()
{
    startButton.onClick.AddListener(OnStartClicked);
}

void OnStartClicked()
{
    // ゲームを始める処理
}
```

| コード | 意味 |
|---|---|
| `startButton.onClick.AddListener(OnStartClicked);` | ボタン押下時に呼ぶメソッドを登録します。引数の型は `UnityAction` で、`Action` と同じ「引数なし・戻り値なし」のデリゲート型です |
| `startButton.onClick.RemoveListener(OnStartClicked);` | 登録したメソッドを解除します。C# イベントの `-=` に相当します |

`AddListener` でコードから追加したリスナーは Inspector の「On Click ()」欄には表示されません。また、`onClick.RemoveAllListeners()` で削除されるのは `AddListener` で追加した実行時リスナーだけで、Inspector 上で設定した永続リスナーは残ります。ボタンを押したときに意図しない処理が動く場合は、Inspector の設定欄とコードの `AddListener` の両方を確認してください。

### for 文内での AddListener と変数キャプチャ

ステージ選択画面などで、複数のボタンを配列にまとめて `for` 文で一括登録しようとすると、次のようなコードになりがちです。

```csharp
[SerializeField] Button[] stageButtons;   // 3つのボタンを Inspector で設定してあります

void Start()
{
    for (int i = 0; i < stageButtons.Length; i++)
    {
        stageButtons[i].onClick.AddListener(() => LoadStage(i));
    }
}
```

このコードでは、どのボタンを押しても `LoadStage(3)` が呼び出されます。第3節で確認したとおり、3つのラムダ式が同じループ変数 `i` を共有してキャプチャしており、ボタンが押されるタイミングでは `for` 文が終了して `i` が `3` になっているからです。ステージ配列の要素数が3（インデックス `0`・`1`・`2`）であれば、`LoadStage` 内で配列外参照が起きて `IndexOutOfRangeException` になります。

これを防ぐには、ループ本体の中で `int stageIndex = i;` と新しいローカル変数へコピーしてから、`() => LoadStage(stageIndex)` を登録します。

### OnEnable と OnDisable での購読と解除

Unity の `MonoBehaviour` スクリプトで C# のイベントを購読する場合は、`OnEnable` で購読し `OnDisable` で解除する対にして書くのが基本です。

```csharp
public class CoinText : MonoBehaviour
{
    [SerializeField] PlayerWallet wallet;   // event Action<int> CoinsChanged を持つスクリプト
    [SerializeField] TMP_Text label;

    void OnEnable()
    {
        wallet.CoinsChanged += UpdateLabel;
    }

    void OnDisable()
    {
        wallet.CoinsChanged -= UpdateLabel;
    }

    void UpdateLabel(int coins)
    {
        label.text = $"コイン {coins}";
    }
}
```

| 行 | 意味 |
|---|---|
| `[SerializeField] TMP_Text label;` | テキストを描画する TextMeshPro のコンポーネントです。先頭に `using TMPro;` が必要です |
| `void OnEnable()` | コンポーネントが有効になったときに Unity が呼ぶイベント関数です（第6章）。開始時だけでなく、非表示から再表示したときにも呼ばれます |
| `wallet.CoinsChanged += UpdateLabel;` | 有効化に合わせてイベントを購読します |
| `void OnDisable()` | コンポーネントが無効になったときに呼ばれます。非表示にしたときや `Destroy` で破棄されたときにも呼ばれます |
| `wallet.CoinsChanged -= UpdateLabel;` | 無効化に合わせて購読を解除します。メソッドグループを使っているため正しく解除できます |

この対を守ることで、UI が非表示の間は不要な更新が走らず、オブジェクト破棄後にイベントハンドラーが呼ばれる事態も防げます。もし `OnDisable` での解除を忘れると、`CoinText` の `GameObject` を破棄した後も `wallet` のイベントに `UpdateLabel` が残り続け、次にコインを拾った瞬間に破棄済みの `label` へアクセスして `MissingReferenceException` が発生します（`OnEnable` と `OnDisable` の詳細な呼び出しタイミングは第10章で扱います）。

### static イベントの使い方とシーン遷移時の注意点

スコア管理のスクリプトがシーン内の敵1体1体のイベントを個別に購読するのは手間がかかり、プレイ中に後から出現する敵への購読も毎回行う必要があります。このような場面では、`static` なイベントが使われることがあります。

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

    void AddScore(Enemy enemy)
    {
        score += 100;
    }
}
```

| 行 | 意味 |
|---|---|
| `public static event Action<Enemy> AnyEnemyDied;` | クラスに1つだけ存在する `static` イベントです。どの敵インスタンスが倒れたときも同じイベントから通知します |
| `AnyEnemyDied?.Invoke(this);` | 倒れた敵自身（第4章の `this`）を引数に渡してイベントを発生させます。受け取り側はどの敵が倒れたかを参照できます |
| `Enemy.AnyEnemyDied += AddScore;` | `static` イベントはインスタンスではなく `クラス名.イベント名` で購読します。`ScoreManager` は個別の敵を知らなくてもスコアを加算できます |

`static` イベントを使うときに特に注意すべきなのは、**シーンを切り替えても登録済みの呼び出しリストが自動的には消えない** 点です。通常のインスタンスイベントはパブリッシャーごと破棄されますが、`static` イベントはアプリケーション実行中ずっと生き続けます。そのため `OnDisable` での購読解除を忘れると、前のシーンで破棄された `ScoreManager` への参照が残り続け、メモリリークや次のシーンでの `MissingReferenceException` を引き起こします。`static` イベントを購読する場合は、解除処理が確実に実行されるかを必ず確認してください。

---

## 8. 演習

```bash
dotnet run
```

最初に実行すると、ほとんどの演習が ❌ になります（仮の戻り値がたまたま正解と一致する問題だけ ✅ になります）。`Exercises.cs` の `TODO` を書き換えてから、もう一度 `dotnet run` を実行してください。すべて ✅ になれば、この章の演習は完了です。

最初のビルド時には「イベント 'Health.Changed' は使用されていません」といった警告 CS0067 が出ます。宣言したイベントをまだ発生させていないことを知らせる警告であり、演習5と演習8を実装すると消えます。

演習1〜4 は `Exercises` クラスの中にあり、演習5〜8 はその下に演習ごとのクラスとして並んでいます。クラスの宣言行や、メソッド・プロパティ・イベントの名前・引数・型は変更しないでください。採点プログラムがそのシグネチャを参照しているため、変更するとコンパイルエラーになり全体が採点されなくなります。

演習1〜3 で使う `Enemy` は `Types.cs` に定義されています。演習6〜8 は演習5 で実装する `Health` を使うため、演習5 を先に解いてください。演習5 に誤りがあると、演習6〜8 も ❌ になることがあります。

| 演習 | 内容 | 使う知識 |
|---|---|---|
| 1 | 実行結果の予想 | 第1節・第3節・第5節のメソッドグループとラムダ式の違い、キャプチャ、マルチキャストを使います。(g)(h) は第5章の復習です |
| 2 | 条件を引数で受け取って数える | 第4節の `Func` 引数と、`null` 要素・`null` 引数の扱い（第5章）を使います |
| 3 | 条件をラムダ式で書く | 第3節のラムダ式と、引数をキャプチャしたラムダ式を返すメソッド、境界の値を使います |
| 4 | ダメージに補正を順にかける | 第2節・第4節の `Func` の `List` と、0 にそろえるタイミング（第4章・第6章の復習）を使います |
| 5 | HP の変化をイベントで知らせる | 第6節のイベント発生と、購読者がいないときの `null`（第5章の復習）を使います |
| 6 | 敵を倒したらスコアを加算する | 第6節のイベント購読とラムダ式のキャプチャを使います |
| 7 | スコアの購読を解除する | 第5節・第6節のラムダ式の解除方法と、`Dictionary` の未登録キー対策（第3章・第4章の復習）を使います |
| 8 | 敵が全滅したらステージクリア | この章全体を使い、イベントを受け取って別のイベントを発生させます |

### 演習3 を書く前に

`IsAlive` と `IsStrong` はメソッドではなく、`Func<Enemy, bool>` 型の `static` フィールドです。

```csharp
public static Func<Enemy, bool> IsAlive = e => false; // TODO
```

`=` の右側のラムダ式を書き換えてください。このフィールドは `Exercises.IsAlive(enemy)` のようにメソッドと同じ構文で呼び出せ、`Exercises.CountIf(list, Exercises.IsAlive)` のように演習2の `CountIf` へ条件としてそのまま渡せます。

`MakeHpAtMost` は第3節の `MakeArmor` と同じく、引数をキャプチャしたラムダ式を返すメソッドです。「`limit` 以下」は `<=` なので、`Hp` がちょうど `limit` の敵に対して `true` を返すかを確かめてください。

### 演習4 を書く前に（第4章・第6章の復習: 0 にそろえる場所）

第4章の演習3・5と第6章の演習3では、「0 以下なら何もしない」の条件漏れや不等号の誤りがありました。演習4の「0 より小さくなったら 0 にする」という補正は、途中の補正ごとに行うのではなく、**すべての補正をかけ終えた最終結果に対してだけ** 行います。`damage = 10` に `[x => x - 20, x => x + 5]` を順にかけたとき、途中で 0 へ丸めた場合と最後にだけ丸めた場合でそれぞれいくつになるかを紙に書いて比較してから実装してください（正解は `0` です）。

### 演習5 で作るものが、ゲームの中でどう動くか

演習5の `Health` は、敵やプレイヤーの HP を管理するクラスです。HP バーの表示は `Changed` を購読してバーの長さを更新し、爆発エフェクトやスコア加算は `Died` を購読します。`Health` 自身は誰が購読しているかを知りません。

| 時間 | 起きたこと | `Hp` | 発生するイベント | 理由 |
|---|---|---|---|---|
| 0 秒 | 敵が出現した（`new Health(30)`） | 30 | なし | コンストラクタで初期 HP を設定します |
| 1 秒 | まだ誰も購読していない状態で 10 ダメージを受けた | 20 | なし（`Changed` を発生させようとするが購読者がいない） | 購読者がいなくても例外を出さず、`Hp` だけを減らします |
| 2 秒 | HP バーが `Changed` を、演出係が `Died` を購読した | 20 | なし | 購読の登録だけです |
| 3 秒 | 5 ダメージを受けた | 15 | `Changed(15, 30)` | HP バーが `15/30` の長さへ更新されます |
| 4 秒 | 攻撃力 0 の攻撃が当たった（`TakeDamage(0)`） | 15 | なし | 0 以下のダメージは無効です。`Hp` が変わらないため通知もしません |
| 5 秒 | 回復薬で 10 回復した（`Heal(10)`） | 25 | `Changed(25, 30)` | `Hp` が増えたため通知します |
| 6 秒 | もう一度 10 回復した | 30 | `Changed(30, 30)` | `35` ではなく `MaxHp` の `30` で止まります |
| 7 秒 | 満タンのときに 5 回復した | 30 | なし | `Hp` が実際に変化していないため `Changed` は発生させません |
| 8 秒 | 100 ダメージを受けた | 0 | `Changed(0, 30)`、続けて `Died` | 先に HP バーを 0 にしてから倒れた演出を始める順番にします |
| 9 秒 | 倒れたあとで 5 ダメージを受けた | 0 | なし | 倒れた敵への攻撃は無視します。`Died` が2回発生するとスコアが重複加算されます |
| 9 秒 | 倒れたあとで 10 回復した | 0 | なし | 倒れた敵は回復で生き返りません |

### 演習5 を書く前に（第5章の復習: null）

第5節で確認したとおり、購読者が1人もいないイベントは `null` です。上の表の 1 秒の行のように購読者がいない状態で `Changed(Hp, MaxHp);` と直接呼ぶと `NullReferenceException` になります。第5章の `?.` を使った呼び出し方を思い出して実装してください。

### 演習6・演習7 で作るものが、ゲームの中でどう動くか

演習6・7の `ScoreBoard` は画面のスコアを管理するクラスです。敵が出現したときに `Watch` でその敵を登録しておき、敵が倒れたら登録時の点数を `Score` へ加算します。敵が倒される前に画面外へ逃げた場合は `Unwatch` で登録を解除します。逃げた敵が別の場所で倒されてもプレイヤーの戦果ではないため、スコアは増やしません。

| 時間 | 起きたこと | `Score` | 理由 |
|---|---|---|---|
| 0 秒 | スライム（100 点）とドラゴン（300 点）を `Watch` した | 0 | 登録した段階では増えません |
| 1 秒 | スライムを倒した | 100 | スライムの `Died` が発生し、100 点が加算されます |
| 2 秒 | ドラゴンに 5 ダメージを与えた | 100 | まだ倒れていないため増えません |
| 3 秒 | ドラゴンを倒した | 400 | ドラゴンの 300 点が加算されます。敵ごとに登録時の点数を使います |
| 4 秒 | コウモリ（50 点）を `Watch` した | 400 | 登録した段階では増えません |
| 5 秒 | コウモリが逃げたため `Unwatch(コウモリ)` を呼んだ | 400 | 購読を解除します（演習7） |
| 6 秒 | 逃げたコウモリが別の場所で倒れた | 400 | 購読解除済みのため加算されません（演習7） |
| 7 秒 | ゴブリン（100 点）を `Watch` したあと、誤って同じゴブリンを 999 点でもう一度 `Watch` した | 400 | 2回目の `Watch` は無視します（演習7） |
| 8 秒 | ゴブリンを倒した | 500 | 同じ敵を2回 `Watch` しても加算は1回だけで、最初の 100 点を使います（演習7） |

複数の `ScoreBoard`（たとえば2人プレイの各プレイヤー画面）が同じ敵を `Watch` している場合、その敵が倒れると両方のスコアに加算されます。イベントが登録済みのすべてのイベントハンドラーを呼び出すためです（第5節）。

### 演習7 を書く前に（第3章・第4章の復習: 無いキー）

演習6をラムダ式で購読した場合、そのままでは `Unwatch` で `-=` しても解除できません（第5節「デリゲートの等価判定とラムダ式の解除」）。解除するには、購読時に作ったデリゲート参照を保持しておく必要があります。`ScoreBoard` は複数の敵を同時に監視するため、「どの敵（`Health`）に対して、どのデリゲート（`Action`）を登録したか」を対応づけて記憶する必要があります。第3章で学んだコレクションの中から適した型を選んでください。

また、`Unwatch` には `Watch` していない敵が渡される場合もあります。第3章の演習7と第4章の演習7では、`Dictionary` に未登録のキーを読み出して `KeyNotFoundException` が発生しました。読み出す前にキーの存在を確かめる方法を思い出して実装してください。

### 演習8 で作るものが、ゲームの中でどう動くか

演習8の `StageWatcher` は、ステージ内の敵を全滅させたらクリア通知を出すクラスです。ステージ開始時に敵の `Health` の `List` を渡して生成します。`Cleared` イベントは、「ステージクリア」の表示クラスや次のステージへ進むボタンの制御クラスなどが購読する想定です。

| 時間 | 起きたこと | `Remaining` | `Cleared` | 理由 |
|---|---|---|---|---|
| 0 秒 | `[敵A, null, 倒れた敵, 敵B]` で `StageWatcher` を作った | 2 | — | `null` とすでに倒れている敵は数えません |
| 0 秒 | クリア表示クラスが `Cleared` を購読した | 2 | — | 購読の登録だけです |
| 1 秒 | 敵A を倒した | 1 | 発生しない | 敵B がまだ残っています |
| 2 秒 | 倒れた敵A をもう一度攻撃した | 1 | 発生しない | 倒れた敵の `Died` は2回目は発生しないため（演習5）、`Remaining` も減りません |
| 3 秒 | 敵B に 3 ダメージを与えた | 1 | 発生しない | まだ倒れていません |
| 4 秒 | 敵B を倒した | 0 | 発生する | 残り敵数が 0 になり、`IsCleared` も `true` になります |

敵が1体もいない `List` や `null` を渡した場合は、生成時点で `Remaining` は `0`、`IsCleared` は `true` になりますが、`Cleared` イベントは発生させません。コンストラクタの実行中はまだインスタンスの生成途中であり、外部から誰も購読できていないからです。

書き始める前に、次の3点を確認しておいてください。

1. `Health` の `Died` は引数のない `Action` です。`StageWatcher` は「どの敵が倒れたか」を受け取らなくても `Remaining` を正しく減らせるか
2. `Died` を購読するイベントハンドラーをメソッドグループとラムダ式のどちらで書くか（どちらでも実装できます）
3. `Cleared` を発生させるとき、購読者が0人だった場合の扱い（演習5と同じです）

詰まったときは、次の順に確認してください。

1. ❌ の行に表示される「あなたの答え」と「正解」を見比べ、どの値がずれているかを特定します。演習5〜8 では時間順の表のどの行と食い違っているかを探します
2. 第6節の「`wallet.Add(5);` を実行したときの流れ」の表と同じように、イベント発生からハンドラー呼び出し・復帰までの実行順序を紙に書き出します
3. それでも解決しない場合は、Claude Code で `/hint ch08 演習○` と入力してください

---

## 9. よくあるエラー

| エラー | 意味 | よくある原因 |
|---|---|---|
| CS0029 | 型を暗黙的に変換できません | `DamageModifier m = Double(10);` のようにメソッドを呼び出した戻り値（`int`）をデリゲートへ代入しています。メソッド参照を渡すときは `()` を付けません |
| CS0428 | メソッドグループをデリゲート以外の型へ変換できません | `int x = Double;` のように `()` を付け忘れてメソッドを呼び出せていません |
| CS0123 | デリゲートのシグネチャに一致するメソッドがありません | `Action<int> a = Jump;` のように引数の数や型が一致しないメソッドを代入しています |
| CS1593 | デリゲートの引数数とラムダ式の引数数が一致しません | `Action<int> a = (x, y) => ...;` のように仮引数の個数を間違えています |
| CS1643 | ラムダ式に値を返さない経路があります | 戻り値のある `Func` に、`return` を書き忘れたステートメント形式のラムダ式を渡しています |
| CS8773 | その機能は C# 9 では使えません | `var f = () => 1;` のようにラムダ式を `var` で受けています。`Func<int> f = () => 1;` のように型を明示します |
| CS0070 | イベントは宣言クラスの外では `+=` と `-=` の左辺にしか書けません | クラス外からイベントを直接呼び出したり `=` で代入したりしています |
| CS0067（警告） | イベントが一度も使用されていません | イベントを宣言しただけで、発生させるコードがまだありません |
| `NullReferenceException`（実行時） | `null` のデリゲートやイベントを呼び出しました | 購読者がいないイベントを `?.Invoke` を使わずに呼び出しています |
| `MissingReferenceException`（Unity、実行時） | 破棄済みのオブジェクトにアクセスしました | 破棄された `GameObject` のスクリプトがイベント購読を解除し忘れています |

コンパイルエラーが出ないのに結果がおかしい場合は、次の原因が考えられます。

- ラムダ式で購読し、別の箇所に書いた同じ形のラムダ式で `-=` しているため、別個のデリゲートと判定されて解除されていません
- オブジェクトを有効化するたびに購読処理が走っているのに解除処理がないため、同じハンドラーが多重登録されて1回のイベントで複数回呼ばれています
- `for` 文内でループ変数を直接キャプチャしているため、すべてのラムダ式がループ終了後の最終値を参照しています
- 状態（フィールドの値）を更新する前にイベントを発生させているため、ハンドラーが更新前の古い値を読み取っています
- `event` を付けていない `public` デリゲートフィールドに `+=` ではなく `=` で代入したため、他のクラスが登録していたハンドラーが上書きで消えています

---

## 10. 確認クイズ

演習がすべて ✅ になったら、コードを実行せずに頭の中で答えを考えてから解答を開いてください。

**Q1.** コインを拾ったときに表示と効果音を更新するコードを、次のように書いたとします。`CoinLabel` と `CoinSound` をこの順に生成したあとで `wallet.Add(5);` を呼ぶと、表示と効果音はどうなりますか。また、どのように修正すべきでしょうか。

```csharp
public class Wallet
{
    public int Coins { get; private set; }
    public Action<int> CoinsChanged;

    public void Add(int amount)
    {
        Coins += amount;
        CoinsChanged?.Invoke(Coins);
    }
}

public class CoinSound
{
    public CoinSound(Wallet wallet)
    {
        wallet.CoinsChanged = PlaySound;
    }

    void PlaySound(int coins) { /* 効果音を鳴らす */ }
}

public class CoinLabel
{
    public CoinLabel(Wallet wallet)
    {
        wallet.CoinsChanged = UpdateText;
    }

    void UpdateText(int coins) { /* 表示を変える */ }
}
```

<details><summary>答え</summary>

`CoinLabel` を生成したあとで `CoinSound` を生成しているため、`CoinsChanged` には後から `=` で代入された `PlaySound` だけが残ります。したがって `wallet.Add(5);` を呼ぶと効果音は鳴りますが、表示は更新されません。`CoinLabel` が登録した `UpdateText` は `CoinSound` の `=` によって上書き消去されています。

修正は2点です。

- `CoinLabel` と `CoinSound` の `=` を `+=` に改めます
- `Wallet` の `public Action<int> CoinsChanged;` に `event` を付けて `public event Action<int> CoinsChanged;` にします。こうしておけば外部で `=` を書いた行が CS0070 エラーになるため、`+=` の書き間違いをコンパイル時に防げます（第6節）

</details>

**Q2.**（Unity）第7節のステージ選択ボタンの登録処理を、`for` 文から次の `foreach` 文へ書き換えたとします。今度は正しく動くでしょうか。

```csharp
int index = 0;
foreach (Button button in stageButtons)
{
    button.onClick.AddListener(() => LoadStage(index));
    index++;
}
```

<details><summary>答え</summary>

正しく動きません。どのボタンを押しても `LoadStage(3)` が呼ばれます。

`foreach` の反復変数 `button` は反復ごとに新しい変数として扱われますが、このラムダ式がキャプチャしているのは `button` ではなく `index` です。`index` は `foreach` の外で1回だけ宣言された変数であるため、3つのラムダ式すべてが同じ `index` を共有してキャプチャします。ボタンが押される時点ではループが終わっており、`index` は `3` になっています（第3節）。

直すには、ループ本体内で `int stageIndex = index;` と新しいローカル変数にコピーしてから `() => LoadStage(stageIndex)` を渡します。不具合が起きるかどうかは `for` か `foreach` かではなく、「キャプチャ対象の変数が反復ごとに新しく確保されているか」で決まります。

</details>

**Q3.**（Unity）ショップ画面に次のスクリプトが付いています。プレイヤーがショップ画面を3回開いて閉じ、4回目に開いた状態でコインを1枚拾いました。効果音は何回鳴りますか（画面を閉じると `OnDisable`、開くと `OnEnable` が呼ばれます）。

```csharp
void OnEnable()
{
    wallet.CoinsChanged += coins => audioSource.PlayOneShot(coinSound);
}

void OnDisable()
{
    wallet.CoinsChanged -= coins => audioSource.PlayOneShot(coinSound);
}
```

<details><summary>答え</summary>

4回鳴ります（同時に再生されるため、1回の大きな音に重なって聞こえることもあります）。

`OnDisable` の `-=` に渡したラムダ式は、`OnEnable` で登録したラムダ式とは別個のデリゲートと判定されるため、何も取り除かれません（第5節）。画面を開くたびに `OnEnable` で登録が積み重なり、4回目を開いた時点で同じ処理が4件登録された状態になります。そのためコインを1枚拾うと4件すべてが実行されます。

修正するには、名前付きメソッドを定義してメソッドグループで購読と解除を行います。

```csharp
void OnEnable()  { wallet.CoinsChanged += PlayCoinSound; }
void OnDisable() { wallet.CoinsChanged -= PlayCoinSound; }

void PlayCoinSound(int coins)
{
    audioSource.PlayOneShot(coinSound);
}
```

</details>

**Q4.** `Wallet` の `Add` メソッドを次のように書いたとします。`Coins` が `10` のときに `wallet.Add(5);` を呼ぶと、第6節の `CoinLabel` の `Text` は何になりますか。

```csharp
public void Add(int amount)
{
    CoinsChanged?.Invoke(Coins);
    Coins += amount;
}
```

<details><summary>答え</summary>

`"コイン 10"` になります。

イベントを発生させた時点ではまだ `Coins` に `amount` を加算していないため、イベントハンドラーには更新前の `10` が渡されます。その後で `Coins` は `15` になりますが、再度イベントが発生することはないため表示は `10` のままです。次にコインを拾ったときに初めて `15` が表示され、表示が常に1回分遅れる不具合になります。

必ず内部の状態を更新してからイベントを発生させる順番へ直します。イベントハンドラーが引数を使わず `wallet.Coins` プロパティを直接参照する場合も、同じ理由で古い値を読んでしまいます。

</details>

**Q5.**（第6章の復習）HP を管理するクラスに、盾を持つ派生クラスを次のように作ったとします。盾を持った状態で `TakeDamage(10)` を2回呼ぶと何が起きますか。

```csharp
public class Hp
{
    public int Value { get; protected set; } = 30;
    public event Action Died;

    public virtual void TakeDamage(int damage)
    {
        if (damage <= 0 || Value <= 0) return;
        Value -= damage;
        if (Value <= 0)
        {
            Value = 0;
            Died?.Invoke();
        }
    }
}

public class ShieldHp : Hp
{
    bool hasShield = true;

    public override void TakeDamage(int damage)
    {
        if (hasShield)
        {
            hasShield = false;
            return;
        }
        TakeDamage(damage);
    }
}
```

（`public int Value { get; protected set; } = 30;` の `= 30` はプロパティの初期値指定であり、コンストラクタで `Value = 30;` と代入するのと同じ意味になります。）

<details><summary>答え</summary>

1回目は盾が壊れるだけで `Value` は `30` のままです。2回目で「Stack overflow.」と表示され、プログラムが異常終了します。

`ShieldHp` の `TakeDamage` の末尾にある `TakeDamage(damage);` に `base.` が付いていないため、`ShieldHp` 自身の `TakeDamage` を再帰呼び出ししています。`hasShield` はすでに `false` であるため再び末尾に到達し、終わりなく自分自身を呼び続ける無限再帰に陥ります（第6章 第3節）。

`base.TakeDamage(damage);` に直せば基底クラス `Hp` の `TakeDamage` が呼ばれて `Value` が `20` になります。HP の減少と `Died` イベントの発生は `Hp` の1か所に集約されているため、`ShieldHp` 側で `Died` を発生させるコードを書く必要はありません。

</details>

---

## まとめ

- デリゲートは、特定のシグネチャを持つメソッドへの参照を保持する参照型です。`()` を付けないメソッド名（メソッドグループ）を代入でき、インスタンスメソッドを代入すると対象オブジェクトへの参照も一緒に保持されます
- `Action<...>` は戻り値のないメソッド用、`Func<...>` は戻り値のあるメソッド用の標準デリゲート型です。`Func` では `< >` の末尾の型が戻り値の型になります
- ラムダ式（`x => x * 2`）は名前のないメソッドをその場で書く構文です。C# 9 では `var` で型推論できないためデリゲート型を明示します。外側の変数をキャプチャすると変数そのものを参照するため、`for` 文内ではループ本体にローカルコピーを作ってキャプチャします
- 条件や処理を `Func`・`Action` の引数で受け取ると、走査処理などを共通化できます。`List` のメソッドや LINQ も同じ仕組みですが、Unity の `Update` 内での LINQ 使用は GC 発生の原因になりうるため注意します
- デリゲートには `+=` で複数メソッドを登録でき、`-=` で解除できます。ラムダ式は記述箇所ごとに別個のデリゲートになるため、解除する際は変数へ保持するかメソッドグループを使います。未登録のデリゲートは `null` のため、`?.Invoke(...)` で呼び出します
- `event` 修飾子を付けると、宣言クラスの外からは `+=` と `-=` だけが許可されます。パブリッシャーは通知の発信だけを担い、購読側が増えてもパブリッシャーを書き換えずに済みます。参照保持によるメモリリークや `MissingReferenceException` を防ぐため、購読と解除は必ず一対にします
- Unity の `Button.onClick` は `UnityEvent` であり、`AddListener`・`RemoveListener` で登録・解除します。`MonoBehaviour` での C# イベントは `OnEnable` で購読して `OnDisable` で解除するのが基本であり、`static` イベントはシーンをまたいでも残るため解除忘れに特に注意します

これで Part 1（C# の土台）は完了です。次の第9章からは Part 2 に入り、Unity エディタを使います。第9章では `GameObject` と `Component`、`MonoBehaviour`、Inspector と `[SerializeField]` を扱い、これまで「Unity ではこう見える」で読んできたスクリプトを実際に `GameObject` へ付けて動かします。
