# 第8章 デリゲート・イベント・ラムダ

## 目次

- [この章のゴール](#この章のゴール)
- [0. C との違い（先にまとめ）](#0-c-との違い先にまとめ)
- [1. デリゲート: メソッドを値として扱う](#1-デリゲート-メソッドを値として扱う)
  - [デリゲート型を宣言する](#デリゲート型を宣言する)
  - [メソッドをデリゲートの変数に入れて呼ぶ](#メソッドをデリゲートの変数に入れて呼ぶ)
  - [インスタンスメソッドを入れると、オブジェクトも一緒に入る](#インスタンスメソッドを入れるとオブジェクトも一緒に入る)
- [2. Action と Func](#2-action-と-func)
- [3. ラムダ式](#3-ラムダ式)
  - [式形式とステートメント形式](#式形式とステートメント形式)
  - [外側の変数をキャプチャする](#外側の変数をキャプチャする)
  - [for 文の中でキャプチャするときの注意](#for-文の中でキャプチャするときの注意)
- [4. メソッドに処理を渡す](#4-メソッドに処理を渡す)
  - [条件を Func で受け取る](#条件を-func-で受け取る)
  - [List のメソッドに条件を渡す（読めれば十分）](#list-のメソッドに条件を渡す読めれば十分)
  - [知っておくと読める: LINQ](#知っておくと読める-linq)
- [5. マルチキャストデリゲート](#5-マルチキャストデリゲート)
  - [+= で追加し、-= で削除する](#-で追加し--で削除する)
  - [ラムダ式は -= で外せない](#ラムダ式は---で外せない)
  - [何も登録されていないデリゲートは null](#何も登録されていないデリゲートは-null)
- [6. イベント](#6-イベント)
  - [public なデリゲートのフィールドで起きる問題](#public-なデリゲートのフィールドで起きる問題)
  - [event を付ける](#event-を付ける)
  - [イベントを購読する](#イベントを購読する)
  - [購読を解除しないと起きること](#購読を解除しないと起きること)
  - [知っておくと読める: EventHandler](#知っておくと読める-eventhandler)
- [7. Unity ではこう見える](#7-unity-ではこう見える)
  - [ボタンの onClick と UnityEvent](#ボタンの-onclick-と-unityevent)
  - [AddListener と for 文](#addlistener-と-for-文)
  - [OnEnable で購読し、OnDisable で解除する](#onenable-で購読しondisable-で解除する)
  - [static なイベントで、敵が倒れたことを知らせる](#static-なイベントで敵が倒れたことを知らせる)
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

この章を終えたとき、次のことができるようになっていることを目指します。

- デリゲート型の変数にメソッドを入れて呼び出せる。`Action<int>` や `Func<Enemy, bool>` のような型を見て、どんな引数と戻り値のメソッドが入るのかを説明できる
- ラムダ式を書ける。ラムダ式が外側の変数を使っているとき、いつの時点の値が使われるかを予想できる
- 条件や処理を Func・Action の引数で受け取るメソッドを書ける
- `event` を宣言して発生させ、ほかのクラスから `+=` で購読し、`-=` で解除できる。購読者がいないイベントが null になることに注意できる
- Unity の `onClick.AddListener` や、OnEnable と OnDisable でイベントを購読・解除するコードを読み、for 文の中でラムダ式を作ったときの不具合に気づける

第7章の最後で、警備兵が倒れたときにスコアを加算する、画面の敵の数を減らす、効果音を鳴らす、という例を出しました。これらを全部 Guard の中に書くと、Guard はスコアのクラス、画面表示のクラス、音を鳴らすクラスへの参照をフィールドに持つ必要があります。その結果、スコアも画面もないテスト用のシーンでは Guard を使えなくなり、「敵を10体倒したら実績を解除する」のような処理を足すたびに、Guard のコードを書き換えることになります。

この章では、Guard は「倒れた」ことを知らせるだけにして、知らせを受けたい側がそれぞれの処理を登録しておく、という仕組みを学びます。この仕組みを C# では **イベント** と呼びます。イベントを作るには、まず「メソッドを値として変数に入れる」ための型である **デリゲート** と、メソッドをその場で短く書くための **ラムダ式** が必要になるので、この順に説明します。

---

## 0. C との違い（先にまとめ）

C では、関数を変数に入れるときに関数ポインタを使います。

```c
// C
typedef int (*DamageModifier)(int damage);

int double_damage(int damage) { return damage * 2; }

DamageModifier m = double_damage;
int r = m(10);      // 20
```

ある構造体のデータを使う関数を後から呼んでもらう（コールバック）ときは、関数ポインタとは別に、データを指す `void *` を一緒に渡すのが普通です。

```c
// C
typedef void (*DeathCallback)(void *userdata);

struct Enemy {
    int hp;
    DeathCallback on_death;     // 倒れたときに呼ぶ関数
    void *on_death_userdata;    // その関数に渡すデータ（スコアの構造体など）
};
```

C# では、関数ポインタにあたるものを **デリゲート** と呼びます。C の関数ポインタとの違いは次のとおりです。

| 項目 | C | C# |
|---|---|---|
| 関数を変数に入れる | 関数ポインタを使います | デリゲート型の変数を使います（第1節） |
| 型の書き方 | `typedef int (*F)(int);` のように書きます | `delegate int F(int x);` と宣言するか、用意されている `Func<int, int>` を使います（第2節） |
| オブジェクトのデータを使う関数を入れる | 関数ポインタとは別に、`void *` でデータを渡します | インスタンスメソッドを入れると、オブジェクトの参照も一緒にデリゲートに入ります |
| その場で関数を書く | できません。別の場所に名前を付けて関数を定義します | ラムダ式で、名前のないメソッドをその場で書けます（第3節） |
| 周りの変数を関数の中で使う | `void *` で渡すしかありません | ラムダ式の中から、外側のローカル変数をそのまま使えます（キャプチャ、第3節） |
| 複数の関数を登録する | 関数ポインタの配列を自分で管理します | `+=` で1つのデリゲートに複数のメソッドを登録できます（第5節） |
| 呼べる側を制限する | 仕組みはありません | `event` を付けると、クラスの外からは登録と解除しかできなくなります（第6節） |
| 型の検査 | キャストすれば、引数の違う関数も入れられます | 引数と戻り値の型が合わないメソッドは、コンパイルエラーになります |

---

## 1. デリゲート: メソッドを値として扱う

**デリゲート**（delegate）は、メソッドへの参照を値として入れられる型です。デリゲート型の変数にメソッドを入れておくと、あとでその変数を通してメソッドを呼べます。

### デリゲート型を宣言する

```csharp
public delegate int DamageModifier(int damage);
```

| 部分 | 意味 |
|---|---|
| `delegate` | これからデリゲート型を宣言する、という指定です |
| `int` | この型の変数に入れられるメソッドの戻り値の型です |
| `DamageModifier` | デリゲート型の名前です |
| `(int damage)` | 入れられるメソッドの引数です。int を1つ受け取るメソッドだけが入ります。`damage` という引数名は説明のためのもので、入れるメソッドの引数名と同じである必要はありません |

この宣言で、「int を1つ受け取って int を返すメソッドを入れられる型」の DamageModifier ができます。C の `typedef int (*DamageModifier)(int damage);` にあたります。

### メソッドをデリゲートの変数に入れて呼ぶ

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
| `DamageModifier modifier = Double;` | modifier に Double メソッドを入れます。`Double` のあとに `()` を付けていないことに注意してください。`()` を付けずに書いたメソッドの名前を **メソッドグループ** と呼び、デリゲートに変換されます。`Double(10)` と書くとメソッドを呼んだ結果の int になり、DamageModifier には入りません（CS0029 エラー） |
| `int a = modifier(10);` | modifier に入っているメソッドを、引数 10 で呼びます。今は Double が入っているので 20 です |
| `modifier = ReduceByArmor;` | modifier に別のメソッドを入れ直します |
| `int b = modifier(10);` | 同じ `modifier(10)` でも、今度は ReduceByArmor が呼ばれて 7 になります |

ゲームでは、装備している武器によってダメージの計算方法を変えたいときに使えます。武器を持ち替えたときに modifier を入れ直しておけば、攻撃の処理は `modifier(damage)` と書くだけで済み、武器の種類ごとに if を並べる必要がありません。

引数や戻り値の型が合わないメソッドを入れようとすると、コンパイルエラーになります。たとえば、引数のない `void Jump()` を DamageModifier に入れると、CS0123 エラーになります。

### インスタンスメソッドを入れると、オブジェクトも一緒に入る

これまでの例の Double と ReduceByArmor は static メソッドでした。デリゲートには、オブジェクトのメソッド（インスタンスメソッド）も入れられます。

```csharp
Enemy slime = new Enemy("スライム", 30, 5);
Action<int> hit = slime.TakeDamage;   // Action<int> は第2節で説明します
hit(10);                              // slime.TakeDamage(10) と同じです
```

`slime.TakeDamage` をデリゲートに入れると、デリゲートの中には「TakeDamage というメソッド」と「そのとき slime が指していたオブジェクトの参照」の2つが入ります。C で関数ポインタと `void *userdata` を組にして持っていたものを、C# ではデリゲート1つで持てます。

デリゲートの中に入るのは、作った時点で変数 slime に入っていた参照のコピーです。第5章で、参照をコピーした2つの変数の片方に別のオブジェクトを代入しても、もう片方は元のオブジェクトを指したままだったのと同じで、あとで変数 slime に別の敵を代入しても、hit が攻撃する敵は変わりません。

---

## 2. Action と Func

デリゲート型を毎回自分で宣言するのは手間なので、C# には、よく使う形のデリゲート型が `System` 名前空間に用意されています。AI のコードや Unity のコードでも、自分で宣言したデリゲート型より、こちらのほうがよく使われます。

| 型 | 入れられるメソッド | 例 |
|---|---|---|
| `Action` | 引数なし、戻り値なし（void） | `void Jump()` |
| `Action<int>` | int を1つ受け取る、戻り値なし | `void TakeDamage(int damage)` |
| `Action<int, int>` | int を2つ受け取る、戻り値なし | `void ShowHp(int hp, int maxHp)` |
| `Func<int>` | 引数なし、int を返す | `int GetScore()` |
| `Func<int, int>` | int を1つ受け取り、int を返す | `int Double(int damage)` |
| `Func<Enemy, bool>` | Enemy を1つ受け取り、bool を返す | `bool IsWeak(Enemy e)` |

読み方の規則は2つです。Action は戻り値のないメソッド用で、`< >` の中には引数の型を順に書きます。Func は戻り値のあるメソッド用で、`< >` の中の **最後の型が戻り値の型** で、それより前が引数の型です。`Func<Enemy, bool>` は「Enemy を受け取って bool を返す」であり、「Enemy と bool を受け取る」ではありません。

第1節の DamageModifier は、`Func<int, int>` と同じ形です。そのため、`Func<int, int> modifier = Double;` と書いても同じように使えます。

この `< >` の書き方は、第3章の `List<int>` や `Dictionary<string, int>` と同じで、**ジェネリック**（generic）と呼ばれます。型の一部を、使うときに決められるようにする仕組みです。

.NET には、ほかにも `Predicate<T>`（T を受け取って bool を返す）や `Comparison<T>`（T を2つ受け取って int を返す）などのデリゲート型があります。第4節の List のメソッドで出てきますが、形は Func と同じなので、読むときは Func に置き換えて考えて構いません。

---

## 3. ラムダ式

第1節では、デリゲートに入れるメソッドを、名前を付けて別の場所に書いていました。2倍にするだけのような短い処理のために毎回メソッドを定義するのは手間です。**ラムダ式**（lambda expression）を使うと、名前のないメソッドを、デリゲートに入れるその場で書けます。

```csharp
Func<int, int> twice = x => x * 2;
int r = twice(10);   // 20
```

| 部分 | 意味 |
|---|---|
| `Func<int, int> twice` | int を受け取って int を返すメソッドを入れる変数 twice です |
| `x` | ラムダ式の引数です。型を書いていませんが、入れ先が `Func<int, int>` なので、コンパイラが int だと判断します |
| `=>` | 左側が引数、右側が本体であることを表します。Microsoft のドキュメントでは **ラムダ宣言演算子** と呼ばれています |
| `x * 2` | ラムダ式の本体です。この式の値が、ラムダ式の戻り値になります |

このラムダ式は、次のメソッドを書いて `twice = Double;` と入れたのと同じ働きをします。

```csharp
static int Double(int x)
{
    return x * 2;
}
```

C# 9 では、ラムダ式を入れる変数の型を、`Func<int, int>` のように書く必要があります。`var twice = (int x) => x * 2;` のように `var` で受けると、CS8773 エラーになります（C# 10 から書けるようになった書き方です）。AI がこの形で書いてきたら、Unity では使えないので、型を明示するように直してもらってください。

### 式形式とステートメント形式

ラムダ式には、引数の数や本体の長さに応じて、いくつかの書き方があります。

| 書き方 | 例 | 説明 |
|---|---|---|
| 引数なし | `() => Console.WriteLine("ジャンプ")` | 引数がないときは `()` を書きます |
| 引数1つ | `x => x * 2` | 引数が1つなら、`( )` を省略できます。`(x) => x * 2` と書いても同じです |
| 引数2つ以上 | `(hp, max) => hp * 2 <= max` | 引数が2つ以上なら、`( )` で囲み、`,` で区切ります |
| 引数の型を書く | `(int x) => x * 2` | 型を書くこともできます。ふだんは省略します |
| ステートメント形式 | `x => { int y = x * 2; return y + 1; }` | 本体に `{ }` を書くと、文を複数書けます。戻り値があるデリゲートに入れるときは、`return` が必要です |

`=>` の右側に式を1つだけ書いたものを **式形式のラムダ**（expression lambda）、`{ }` で文を書いたものを **ステートメント形式のラムダ**（statement lambda）と呼びます。ステートメント形式で `return` を書き忘れると、CS1643 エラーになります。

`=>` という記号は、第4章の式形式のプロパティ（`public bool IsDead => Hp <= 0;`）と、第2章の switch 式でも使いました。同じ記号ですが、それぞれ別の構文です。`=>` の左側に引数がある（`x =>` や `() =>`）ならラムダ式、プロパティやメソッドの宣言のすぐ後ろにあるなら式形式のメンバー、`switch { }` の中にあるなら switch 式のパターンと結果の区切り、と見分けてください。

### 外側の変数をキャプチャする

ラムダ式の本体からは、ラムダ式の外側にあるローカル変数や引数を使えます。これを、ラムダ式が変数を **キャプチャ**（capture）すると言います。

```csharp
int bonus = 5;
Func<int, int> addBonus = x => x + bonus;
bonus = 100;
int r = addBonus(10);
```

r は 15 ではなく 110 になります。ラムダ式がキャプチャしているのは、ラムダ式を作ったときの bonus の値（5）のコピーではなく、変数 bonus そのものです。ラムダ式は、呼ばれたときに bonus の今の値を読みます。C で言えば、ラムダ式がローカル変数 bonus へのポインタを持っていて、呼ばれたときにそのポインタの指す先を読むのに近い動きです。

この点は、第1節の `slime.TakeDamage` をデリゲートに入れた場合と違います。メソッドグループでは、作った時点の参照のコピーがデリゲートに入りました。ラムダ式 `() => slime.TakeDamage(10)` では、変数 slime そのものをキャプチャするので、呼ばれた時点で slime が指している敵が攻撃されます。

C でローカル変数へのポインタを返すと、関数が終わった時点でその変数がなくなり、ポインタの指す先が無効になります。C# のラムダ式では、この問題は起きません。キャプチャされた変数は、コンパイラが自動的にヒープ上のオブジェクトへ移すので、メソッドが終わったあとも、ラムダ式がある限り残ります。この性質を使うと、引数の値ごとに違う処理をするラムダ式を、メソッドで作って返せます。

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
| `static Func<int, int> MakeArmor(int armor)` | 戻り値の型が `Func<int, int>` なので、このメソッドはラムダ式（デリゲート）を返します |
| `return damage => damage - armor;` | 引数 armor をキャプチャしたラムダ式を作って返します |
| `MakeArmor(2)` と `MakeArmor(5)` | MakeArmor を呼ぶたびに、引数 armor は別の変数として作られます。leather は armor が 2 の変数を、iron は armor が 5 の変数をキャプチャしています |

ゲームでは、「防御力 2 の鎧」「防御力 5 の鎧」のように、数値だけが違う処理をいくつも作りたいときに使います。演習3の MakeHpAtMost は、この形で書きます。

### for 文の中でキャプチャするときの注意

キャプチャが変数そのものを使うことは、for 文の中でラムダ式を作ったときに問題になります。

```csharp
List<Action> actions = new List<Action>();
for (int i = 0; i < 3; i++)
{
    actions.Add(() => Console.WriteLine(i));
}
actions[0]();
```

この actions[0]() は、0 ではなく 3 を表示します。for 文の `int i` は、for 文全体で1つだけ作られる変数で、ループを回るたびに同じ変数の値が 0、1、2、3 と書き換えられます。3つのラムダ式は、どれも同じ変数 i をキャプチャしています。ラムダ式を呼ぶのはループが終わったあとなので、そのときの i は、ループを抜ける条件になった 3 です。

foreach 文の反復変数（第3章）は、ループを回るたびに新しい変数として作られます（C# 5 からこの仕様です）。そのため、foreach の反復変数をキャプチャした場合は、ラムダ式ごとに別の変数をキャプチャすることになり、この問題は起きません。

for 文の中で、その回の値を使うラムダ式を作りたいときは、ループの中で新しいローカル変数にコピーしてから、その変数をキャプチャします。

```csharp
for (int i = 0; i < 3; i++)
{
    int index = i;                               // ループを回るたびに新しく作られる変数
    actions.Add(() => Console.WriteLine(index));
}
```

この問題は、Unity でボタンに処理を登録するときによく起きます（第7節）。

---

## 4. メソッドに処理を渡す

### 条件を Func で受け取る

デリゲートは、メソッドの引数にもできます。「条件に合う最初の敵を探す」メソッドを、条件を引数で受け取る形で書くと、次のようになります。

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
| `Func<Enemy, bool> condition` | 敵を1体受け取って、条件に合えば true を返すメソッドを受け取ります |
| `if (condition(e))` | 受け取った条件のメソッドを、敵 e で呼びます |
| `return null;` | 見つからなければ null を返します（第5章） |
| `FindFirst(enemies, e => e.IsDead)` | 「倒れている」という条件をラムダ式で渡します |
| `FindFirst(enemies, e => e.Hp <= 10)` | 同じメソッドに、「HP が 10 以下」という別の条件を渡します |

条件を引数にしない場合、FindFirstDead、FindFirstWeak のように、条件ごとにほとんど同じメソッドを書くことになります。条件を引数にすれば、ループを書くのは FindFirst の1か所だけで済みます。演習2の CountIf は、この形で書きます。

### List のメソッドに条件を渡す（読めれば十分）

List には、この形で条件や処理を受け取るメソッドが用意されています。AI のコードではよく使われるので、読めるようにしておいてください。演習では使いません。

| コード | 意味 |
|---|---|
| `enemies.Find(e => e.IsDead)` | 条件に合う最初の要素を返します。見つからなければ、その型の既定値（クラスなら null）を返します |
| `enemies.RemoveAll(e => e.IsDead)` | 条件に合う要素をすべて取り除き、取り除いた数を返します。第3章で説明した、foreach の中で Remove すると InvalidOperationException になる問題を避けられます |
| `enemies.Sort((a, b) => a.Hp.CompareTo(b.Hp))` | Hp の小さい順に並べ替えます。CompareTo は、a が小さければ負の数、同じなら 0、大きければ正の数を返すメソッドです |
| `enemies.ForEach(e => e.TakeDamage(5))` | すべての要素に、同じ処理を実行します |

### 知っておくと読める: LINQ

`using System.Linq;` を書くと、**LINQ**（Language-Integrated Query）と呼ばれる、コレクションを処理するメソッドがたくさん使えるようになります。どれも、条件や処理をラムダ式で受け取ります。

| コード | 意味 |
|---|---|
| `enemies.Where(e => !e.IsDead).ToList()` | 倒れていない敵だけを集めた、新しい List を作ります。`ToList()` を付けないと List にはなりません |
| `enemies.Count(e => e.IsDead)` | 倒れている敵の数を返します |
| `enemies.Sum(e => e.AttackPower)` | 攻撃力の合計を返します |
| `enemies.Any(e => e.Hp <= 10)` | HP が 10 以下の敵が1体でもいれば true を返します |
| `enemies.OrderBy(e => e.Hp).ToList()` | Hp の小さい順に並べた、新しい List を作ります |

LINQ を使うと短く書けますが、呼ぶたびに内部で新しいオブジェクトが作られます。Unity では、毎フレーム呼ばれる Update の中で LINQ を使うと、作られたオブジェクトを片付ける処理（ガベージコレクション）が頻繁に動き、ゲームが一瞬止まる原因になることがあります。AI のコードで Update の中に LINQ があったら、for や foreach で書き直せないかを考えてください。この教材の演習では、LINQ を使わずに書きます。

---

## 5. マルチキャストデリゲート

### += で追加し、-= で削除する

1つのデリゲートの変数には、`+=` で複数のメソッドを登録できます。複数のメソッドを持つデリゲートを、**マルチキャストデリゲート**（multicast delegate）と呼びます。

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
| `Action onJump = PlaySound;` | onJump に PlaySound を入れます |
| `onJump += ShowDust;` | onJump に ShowDust を追加します。PlaySound は残ったままです |
| `onJump();` | 登録されているメソッドを、登録した順にすべて呼びます |
| `onJump -= PlaySound;` | PlaySound を取り除きます |

デリゲートに登録されているメソッドの並びを、**呼び出しリスト**（invocation list）と呼びます。呼び出しリストのメソッドのどれかが例外を出すと、そこで止まり、それより後ろのメソッドは呼ばれません。

戻り値のあるデリゲート（Func）に複数のメソッドを登録して呼ぶと、すべてのメソッドが呼ばれますが、戻り値として受け取れるのは最後に呼ばれたメソッドの戻り値だけです。マルチキャストデリゲートは、ふつう Action のような戻り値のないデリゲートで使います。

### ラムダ式は -= で外せない

`-=` は、呼び出しリストの中から、渡されたデリゲートと等しいものを探して取り除きます。2つのデリゲートが等しいと判断されるのは、同じメソッドを指していて、インスタンスメソッドの場合は同じオブジェクトを指しているときです。メソッドグループの `PlaySound` は、何回書いても同じメソッドを指すので、`-=` で取り除けます。

ラムダ式は、書くたびにコンパイラが別の名前のないメソッドを作ります。そのため、同じ文字のラムダ式を2回書いても、2つは等しくありません。

```csharp
int count = 0;
Action onJump = () => count++;
onJump -= () => count++;   // 上のラムダ式とは別のものなので、何も取り除かれない
onJump();                  // count は 1 になる
```

`-=` で見つからなかったときは、エラーにも警告にもならず、何も起きません。ラムダ式を後で取り除きたいときは、ラムダ式を変数やフィールドに入れておき、`+=` と `-=` の両方で同じ変数を使います。

```csharp
Action handler = () => count++;
onJump += handler;
onJump -= handler;         // 同じデリゲートなので、取り除かれる
```

### 何も登録されていないデリゲートは null

デリゲート型の変数は、メソッドを1つも登録していなければ null です。登録したメソッドを `-=` で全部取り除いた場合も null に戻ります。null のデリゲートを呼ぶと、NullReferenceException になります（第5章）。

```csharp
Action onJump = null;
onJump();              // NullReferenceException
onJump?.Invoke();      // null なら何もしない
```

`onJump()` は、デリゲートの `Invoke` メソッドを呼ぶ書き方を短くしたもので、`onJump.Invoke()` と同じ意味です。`?.` は第5章の null 条件演算子で、onJump が null なら Invoke を呼ばずに何もしません。デリゲートを呼ぶときは、何も登録されていない可能性があるなら `?.Invoke(...)` と書きます。第6節のイベントでは、ほぼ必ずこの書き方を使います。

---

## 6. イベント

### public なデリゲートのフィールドで起きる問題

コインの枚数が変わったことを画面の表示に知らせたいとします。ここまでの知識だけで書くと、次のようになります。

```csharp
public class Wallet
{
    public int Coins { get; private set; }
    public Action<int> CoinsChanged;     // コインの枚数が変わったら呼ぶ

    public void Add(int amount)
    {
        Coins += amount;
        CoinsChanged?.Invoke(Coins);
    }
}
```

この書き方では、Wallet の外のコードが CoinsChanged を自由に使えるので、次の2つの問題が起きます。

| 外のコード | 起きること |
|---|---|
| `wallet.CoinsChanged = UpdateLabel;` | `+=` ではなく `=` で代入すると、それまでに登録されていた、ほかのクラスのメソッドが全部消えます。たとえば効果音のクラスが先に登録していた場合、コインを拾っても音が鳴らなくなります。`=` と `+=` は1文字しか違わないので、書き間違えても気づきにくい不具合です |
| `wallet.CoinsChanged(9999);` | コインの枚数は変わっていないのに、外のコードが「9999 枚になった」と知らせられてしまいます。画面には 9999 枚と表示されますが、Coins は元のままです |

### event を付ける

デリゲート型のフィールドに **`event`** を付けると、クラスの外のコードができることは、`+=` での登録と `-=` での解除だけになります。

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
| `public event Action<int> CoinsChanged;` | Action<int> 型の **イベント** CoinsChanged を宣言します。登録できるのは、int を1つ受け取る、戻り値のないメソッドです |
| `Coins += amount;` | 先にコインの枚数を変えます |
| `CoinsChanged?.Invoke(Coins);` | 登録されているメソッドを、変わったあとの枚数を引数にして、すべて呼びます。これを、イベントを **発生させる**（raise）と言います。誰も登録していなければ CoinsChanged は null なので、`?.` で何もしないようにしています |

この Wallet に対して、外のコードで `wallet.CoinsChanged = UpdateLabel;` や `wallet.CoinsChanged(9999);` と書くと、CS0070 エラーになります。イベントを発生させられるのは、イベントを宣言した Wallet の中だけです。

イベントを発生させる側のクラス（Wallet）を **パブリッシャー**（publisher）、イベントに `+=` でメソッドを登録して知らせを受ける側のクラスを **サブスクライバー**（subscriber）と呼びます。イベントにメソッドを登録することを **購読する**（subscribe）、取り除くことを **購読を解除する**（unsubscribe）と言い、登録されるメソッドを **イベントハンドラー**（event handler）と呼びます。

### イベントを購読する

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
| `wallet.CoinsChanged += OnCoinsChanged;` | wallet の CoinsChanged イベントを購読します。OnCoinsChanged はこのクラスのインスタンスメソッドなので、デリゲートには「OnCoinsChanged」と「この CoinLabel のオブジェクト」の両方が入ります（第1節） |
| `private void OnCoinsChanged(int coins)` | イベントハンドラーです。イベントが Action<int> なので、int を1つ受け取る形にしています。AI のコードでは、イベントハンドラーの名前を `On` で始めることが多いです |
| `wallet.Add(5);` | 下の表の順に処理が進みます |

`wallet.Add(5);` を実行したときの流れは次のとおりです。

| 順番 | 実行される行 | 起きること |
|---|---|---|
| 1 | Wallet の `Coins += amount;` | Coins が 5 になります |
| 2 | Wallet の `CoinsChanged?.Invoke(Coins);` | CoinsChanged には CoinLabel の OnCoinsChanged が登録されているので、それが引数 5 で呼ばれます |
| 3 | CoinLabel の `Text = $"コイン {coins}";` | Text が "コイン 5" になります |
| 4 | Wallet の Add に戻る | Add の処理が終わります |

Wallet のコードには、CoinLabel という名前がどこにも出てきません。Wallet は「枚数が変わった」と知らせるだけで、誰がそれを受け取って何をするかを知りません。コインを拾ったときに効果音も鳴らしたくなったら、効果音のクラスで `wallet.CoinsChanged += ...;` と購読するだけでよく、Wallet を書き換える必要はありません。これが、この章の最初に書いた問題の解決方法です。

ラムダ式で購読することもできます。

```csharp
wallet.CoinsChanged += coins => Console.WriteLine($"コインが {coins} 枚になった");
```

ただし、第5節で説明したとおり、この書き方では、あとで `-=` で購読を解除できません。解除する必要があるなら、メソッドグループで購読するか、ラムダ式を変数やフィールドに入れておきます。

### 購読を解除しないと起きること

パブリッシャーのイベントには、サブスクライバーのオブジェクトへの参照が入っています（第1節）。そのため、サブスクライバーがもう必要なくなっても、購読を解除しない限り、イベントが発生するたびにそのイベントハンドラーが呼ばれ続けます。

たとえば、ショップの画面を開いたときに CoinLabel を作り、画面を閉じたときに CoinLabel を使うのをやめたとします。購読を解除していなければ、画面を閉じたあともコインを拾うたびに OnCoinsChanged が呼ばれます。ショップの画面を10回開いて閉じれば、使われていない CoinLabel が10個、呼ばれ続けます。また、イベントから参照されているオブジェクトは、使われていないと判断されないので、メモリからも片付けられません。Unity では、破棄した GameObject のスクリプトのイベントハンドラーが呼ばれて、MissingReferenceException になる原因にもなります（第7節）。

購読したら、使い終わったときに必ず `-=` で解除する、と組で考えてください。

### 知っておくと読める: EventHandler

.NET のライブラリでは、イベントの型に Action ではなく `EventHandler` や `EventHandler<T>` を使うのが慣習です。

```csharp
public event EventHandler<int> CoinsChanged;

private void OnCoinsChanged(object sender, int coins) { ... }
```

この形のイベントハンドラーは、1つ目の引数 sender に、イベントを発生させたオブジェクトを受け取ります。Unity のゲームのコードでは Action を使うことが多いので、この教材の演習では Action を使います。AI のコードで `(object sender, ...)` という引数を見かけたら、この慣習に従ったイベントハンドラーだと読んでください。

---

## 7. Unity ではこう見える

### ボタンの onClick と UnityEvent

Unity の UI のボタン（Button コンポーネント）には、Inspector に「On Click ()」という欄があります。ここに GameObject とメソッドを登録しておくと、ボタンが押されたときにそのメソッドが呼ばれます。この欄の正体は、Button の `onClick` というフィールドで、型は **UnityEvent** です。UnityEvent は、C# の event と同じく「登録しておいたメソッドを、あとでまとめて呼ぶ」ための Unity のクラスで、Inspector から登録できる点が C# の event と違います。

コードから登録するときは、`+=` ではなく AddListener を使います。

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

| 行 | 意味 |
|---|---|
| `startButton.onClick.AddListener(OnStartClicked);` | ボタンが押されたときに呼ぶメソッドを登録します。AddListener の引数の型は UnityAction で、Action と同じく「引数なし、戻り値なし」のデリゲート型です |
| `onClick.RemoveListener(OnStartClicked);` | 登録したメソッドを取り除きます。C# の `-=` にあたります |

AddListener で登録したものは、Inspector の「On Click ()」の欄には表示されません。また、`onClick.RemoveAllListeners()` で取り除かれるのは AddListener で登録したものだけで、Inspector で登録したものは残ります。ボタンを押したときに思わぬ処理が動くときは、Inspector の欄とコードの AddListener の両方を確かめてください。

### AddListener と for 文

ステージ選択の画面で、ボタンを配列に入れて、for 文でまとめて登録するコードを AI はよく書きます。

```csharp
[SerializeField] Button[] stageButtons;   // 3つのボタンを Inspector で設定してある

void Start()
{
    for (int i = 0; i < stageButtons.Length; i++)
    {
        stageButtons[i].onClick.AddListener(() => LoadStage(i));
    }
}
```

このコードでは、どのボタンを押しても `LoadStage(3)` が呼ばれます。第3節で説明したとおり、3つのラムダ式はどれも同じ変数 i をキャプチャしていて、ボタンが押されるのはループが終わったあとなので、i は 3 になっているからです。ステージは 0・1・2 の3つしかないので、LoadStage の中でステージの配列を引数の番号で読んでいれば、範囲外を読んで IndexOutOfRangeException になります。

直すには、ループの中で `int stageIndex = i;` とコピーしてから、`() => LoadStage(stageIndex)` と書きます。

### OnEnable で購読し、OnDisable で解除する

Unity でイベントを購読するスクリプトは、次の形で書くのが基本です。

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
| `[SerializeField] TMP_Text label;` | 文字を表示する TextMeshPro のコンポーネントです。使うには、ファイルの先頭に `using TMPro;` が必要です |
| `void OnEnable()` | スクリプトが有効になったときに Unity が呼ぶイベント関数（第6章）です。ゲーム開始時のほか、GameObject を非表示から表示に戻したときにも呼ばれます |
| `wallet.CoinsChanged += UpdateLabel;` | 有効になったら購読します |
| `void OnDisable()` | スクリプトが無効になったときに呼ばれます。GameObject を非表示にしたときや、破棄されたときにも呼ばれます |
| `wallet.CoinsChanged -= UpdateLabel;` | 無効になったら購読を解除します。メソッドグループで購読しているので、`-=` で取り除けます |

この形にしておくと、コインの表示を非表示にしている間はイベントを受け取らず、破棄されたあとに UpdateLabel が呼ばれることもありません。OnDisable での解除を書き忘れると、CoinText の GameObject を破棄したあとでも wallet のイベントには UpdateLabel が残ります。そのため、次にコインを拾ったときに破棄済みの label を使おうとして、MissingReferenceException になります。OnEnable と OnDisable がいつ呼ばれるかは、第10章で詳しく扱います。

### static なイベントで、敵が倒れたことを知らせる

スコアを数えるスクリプトが、シーンにいる敵1体1体のイベントを購読するのは手間です。敵が後から出現する場合は、出現するたびに購読する必要もあります。AI はこのとき、static なイベントを使うことがよくあります。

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
| `public static event Action<Enemy> AnyEnemyDied;` | static なイベントです。オブジェクトごとではなく、Enemy クラスに1つだけあります。どの敵が倒れても、このイベントが発生します |
| `AnyEnemyDied?.Invoke(this);` | 倒れた敵自身の参照（第4章の this）を引数にして、イベントを発生させます。受け取った側は、どの敵が倒れたかを知ることができます |
| `Enemy.AnyEnemyDied += AddScore;` | static なイベントは、オブジェクトではなく `クラス名.イベント名` で購読します。ScoreManager は、敵1体1体を知らなくてもスコアを数えられます |

static なイベントは、シーンを読み込み直しても登録されたメソッドが消えません。そのため、OnDisable での解除を書き忘れると、前のシーンで破棄された ScoreManager の AddScore が残り、新しいシーンで敵を倒したときに MissingReferenceException になることがあります。static なイベントを使うコードでは、購読と解除が組になっているかを特に注意して確かめてください。

---

## 8. 演習

```bash
dotnet run
```

最初に実行すると、ほとんどの演習が ❌ になります。仮に書いてある答えがたまたま正解と一致する問題だけは ✅ になります。`Exercises.cs` の `TODO` の部分を書き換えてから、もう一度 `dotnet run` を実行してください。全部 ✅ になれば、この章の演習は完了です。

最初のビルドでは、「イベント 'Health.Changed' は使用されていません」のような警告 CS0067 が出ます。これは、宣言したイベントを発生させるコードがまだないことを知らせる警告で、演習5と演習8を書けば消えます。

演習1〜4 は Exercises クラスの中にあり、演習5〜8 は、その下に演習ごとのクラスとして並んでいます。クラスの宣言の行と、メソッド・プロパティ・イベントの名前・引数・型は変えないでください。採点プログラムがその形を使っているので、変えるとコンパイルエラーになり、全部の演習が採点されなくなります。

演習1〜3 で使う Enemy は、`Types.cs` に書いてあります。演習6〜8 は、演習5 で書く Health を使うので、演習5 を先に解いてください。演習5 が間違っていると、演習6〜8 も ❌ になることがあります。

| 演習 | 内容 | 使う知識 |
|---|---|---|
| 1 | 実行結果の予想 | 第1節・第3節・第5節。メソッドグループとラムダ式の違い、キャプチャ、マルチキャスト。(g)(h) は第5章の復習 |
| 2 | 条件を引数で受け取って数える | 第4節。Func を引数にする。null の要素と null の引数の扱い（第5章） |
| 3 | 条件をラムダ式で書く | 第3節。ラムダ式と、引数をキャプチャしたラムダ式を返すメソッド。境界の値 |
| 4 | ダメージに補正を順にかける | 第2節・第4節。Func の List。0 にそろえる場所（第4章・第6章の復習） |
| 5 | HP の変化をイベントで知らせる | 第6節。イベントを発生させる。購読者がいないときの null（第5章の復習） |
| 6 | 敵を倒したらスコアを加算する | 第6節。イベントを購読する。ラムダ式のキャプチャ |
| 7 | スコアの購読を解除する | 第5節・第6節。ラムダ式を -= で外す方法。Dictionary の無いキー（第3章・第4章の復習） |
| 8 | 敵が全滅したらステージクリア | この章の全体。イベントを受けて、別のイベントを発生させる |

### 演習3 を書く前に

IsAlive と IsStrong は、メソッドではなく、`Func<Enemy, bool>` 型の static フィールドです。

```csharp
public static Func<Enemy, bool> IsAlive = e => false; // TODO
```

`=` の右側のラムダ式を書き換えます。このフィールドは、`Exercises.IsAlive(enemy)` のように、メソッドと同じ形で呼べます。また、`Exercises.CountIf(list, Exercises.IsAlive)` のように、演習2の CountIf に条件として渡すこともできます。

MakeHpAtMost は、第3節の MakeArmor と同じく、引数をキャプチャしたラムダ式を返すメソッドです。「limit 以下」は `<=` です。Hp がちょうど limit の敵が true になるかを確かめてください。

### 演習4 を書く前に（第4章・第6章の復習: 0 にそろえる場所）

第4章の演習3・5と第6章の演習3では、「0 以下なら何もしない」の条件で、書き漏らしや不等号の間違いがありました。演習4の「0 より小さくなったら 0 にする」は、補正を1つかけるたびにするのではなく、すべての補正をかけ終わった最後の結果に対してだけします。damage 10 に [x => x - 20, x => x + 5] をかけたとき、途中で 0 にそろえた場合とそうでない場合で、結果がそれぞれいくつになるかを紙に書いて比べてから書き始めてください。正解は 0 です。

### 演習5 で作るものが、ゲームの中でどう動くか

演習5の Health は、敵やプレイヤーの HP を管理するクラスです。HP バーの表示は Changed を購読して、HP が変わるたびにバーの長さを変えます。倒れたときの演出（爆発のエフェクト、スコアの加算）は Died を購読します。Health は、誰が購読しているかを知りません。

| 時間 | 起きたこと | Hp | 発生するイベント | 理由 |
|---|---|---|---|---|
| 0 秒 | 敵が出現した（`new Health(30)`） | 30 | なし | |
| 1 秒 | まだ誰も購読していないときに、10 ダメージを受けた | 20 | なし（Changed を発生させようとするが、購読者がいない） | 購読者がいなくても、例外を出さずに Hp だけ減らします |
| 2 秒 | HP バーが Changed を、演出係が Died を購読した | 20 | なし | |
| 3 秒 | 5 ダメージを受けた | 15 | Changed(15, 30) | HP バーが 15/30 の長さになります |
| 4 秒 | 攻撃力 0 の攻撃が当たった（`TakeDamage(0)`） | 15 | なし | ダメージのない攻撃は、当たっていない扱いです。Hp が変わらないので、HP バーを描き直す必要もありません |
| 5 秒 | 回復薬で 10 回復した（`Heal(10)`） | 25 | Changed(25, 30) | |
| 6 秒 | もう一度 10 回復した | 30 | Changed(30, 30) | 35 ではなく、MaxHp の 30 で止まります |
| 7 秒 | 満タンのときに 5 回復した | 30 | なし | Hp が変わらないので、Changed は発生させません |
| 8 秒 | 100 ダメージを受けた | 0 | Changed(0, 30)、続けて Died | HP バーを 0 にしてから、倒れた演出を始めます。この順番にすると、倒れた演出の時点で HP バーが空になっています |
| 9 秒 | 倒れたあとで 5 ダメージを受けた | 0 | なし | 倒れた敵への攻撃では何も起きません。Died が2回発生すると、スコアが2回加算されてしまいます |
| 9 秒 | 倒れたあとで 10 回復した | 0 | なし | 倒れた敵は、回復では生き返りません |

### 演習5 を書く前に（第5章の復習: null）

第5節で説明したとおり、誰も購読していないイベントは null です。上の表の 1 秒の行のように、購読者がいないときに `Changed(Hp, MaxHp);` と書いて呼ぶと、NullReferenceException になります。第5章の `?.` を使った書き方を思い出してください。

### 演習6・演習7 で作るものが、ゲームの中でどう動くか

演習6・7の ScoreBoard は、画面の右上に出ているスコアです。敵が出現したときに Watch でその敵を登録しておき、敵が倒れたら、その敵の点数がスコアに加算されます。敵が倒される前に画面の外へ逃げた場合は、Unwatch で登録を取り消します。逃げた敵があとで別の場所で倒されても、プレイヤーが倒したわけではないので、スコアは増えません。

| 時間 | 起きたこと | Score | 理由 |
|---|---|---|---|
| 0 秒 | スライム（100 点）とドラゴン（300 点）が出現し、`Watch(スライム, 100)` と `Watch(ドラゴン, 300)` を呼んだ | 0 | 登録しただけなので、まだ増えません |
| 1 秒 | スライムを倒した | 100 | スライムの Died が発生したので、スライムの点数の 100 を加算します |
| 2 秒 | ドラゴンに 5 ダメージを与えた | 100 | まだ倒れていないので、増えません |
| 3 秒 | ドラゴンを倒した | 400 | ドラゴンの点数の 300 を加算します。敵ごとに、Watch で渡した点数を使います |
| 4 秒 | コウモリ（50 点）が出現し、`Watch(コウモリ, 50)` を呼んだ | 400 | |
| 5 秒 | コウモリが画面の外へ逃げたので、`Unwatch(コウモリ)` を呼んだ | 400 | （演習7） |
| 6 秒 | 逃げたコウモリが、別の場所で罠にかかって倒れた | 400 | 購読を解除したので、コウモリの Died が発生しても加算されません（演習7） |
| 7 秒 | ゴブリン（100 点）が出現したとき、出現の処理の不具合で `Watch(ゴブリン, 100)` が2回呼ばれた。2回目の点数は 999 だった | 400 | （演習7） |
| 8 秒 | ゴブリンを倒した | 500 | 同じ敵を2回 Watch しても、加算は1回だけで、最初の 100 点を使います（演習7） |

スコアを表示する ScoreBoard が2つある場合（たとえば、プレイヤー1とプレイヤー2の画面）、両方が同じ敵を Watch していれば、その敵が倒れたときに両方に点数が加算されます。イベントは、購読しているすべてのイベントハンドラーを呼ぶからです（第5節）。

### 演習7 を書く前に（第3章・第4章の復習: 無いキー）

演習6をラムダ式の購読で書いた場合、そのままでは Unwatch で購読を解除できません（第5節「ラムダ式は -= で外せない」）。解除するには、購読に使ったデリゲートを覚えておく必要があります。ScoreBoard は複数の敵を Watch するので、「どの敵に、どのデリゲートで購読したか」を敵ごとに覚えておく必要があります。第3章で学んだコレクションのうち、どれが向いているかを考えてください。

Unwatch には、Watch していない敵が渡されることもあります。第3章の演習7と第4章の演習7では、Dictionary に登録されていないキーを読んで KeyNotFoundException になりました。同じことが起きないように、読む前に確かめる方法を思い出してください。

### 演習8 で作るものが、ゲームの中でどう動くか

演習8の StageWatcher は、ステージにいる敵を全部倒したらステージクリアにする仕組みです。ステージが始まるときに、そのステージの敵の Health を List で渡して作ります。StageWatcher の Cleared イベントは、「ステージクリア」の文字を出すクラスや、次のステージへ進むボタンを表示するクラスが購読する想定です。

| 時間 | 起きたこと | Remaining | Cleared | 理由 |
|---|---|---|---|---|
| 0 秒 | ステージが始まった。敵A・null・すでに倒れている敵・敵B の List で StageWatcher を作った | 2 | | null と、すでに倒れている敵は数えません |
| 0 秒 | クリアの文字を出すクラスが Cleared を購読した | 2 | | |
| 1 秒 | 敵A を倒した | 1 | 発生しない | まだ敵B が残っています |
| 2 秒 | 倒れた敵A をもう一度攻撃した | 1 | 発生しない | 倒れた敵の Died は2回目は発生しないので（演習5）、Remaining も減りません |
| 3 秒 | 敵B に 3 ダメージを与えた | 1 | 発生しない | まだ倒れていません |
| 4 秒 | 敵B を倒した | 0 | 発生する | 残りが 0 になったので、ステージクリアです。IsCleared も true になります |

敵が1体もいない List や null を渡した場合は、作った時点で Remaining は 0、IsCleared は true です。ただし Cleared イベントは発生させません。コンストラクタの中で発生させても、その時点では StageWatcher がまだ作られている途中で、誰も購読できていないからです。

書き始める前に、次の3点を書き出しておいてください。

1. Health の Died は引数のない Action です。StageWatcher は、どの敵が倒れたかを知らなくても Remaining を正しく減らせるか
2. Died を購読するイベントハンドラーを、メソッドとラムダ式のどちらで書くか。どちらでも書けます
3. Cleared を発生させるときに、購読者がいないとどうなるか（演習5と同じです）

詰まったときは、次の順に試してください。

1. ❌ の行に表示される「あなたの答え」と「正解」を見比べて、どの値がずれているかを確認します。演習5〜8 では、上の時間順の表のどの行と食い違っているかを探します
2. 第6節の「`wallet.Add(5);` を実行したときの流れ」の表と同じように、イベントが発生してからイベントハンドラーが呼ばれて戻るまでの順番を、紙に書き出します
3. それでも分からなければ、Claude Code で `/hint ch08 演習○` と入力します

---

## 9. よくあるエラー

| エラー | 意味 | よくある原因 |
|---|---|---|
| CS0029 | 型を暗黙的に変換できない | `DamageModifier m = Double(10);` のように、メソッドを呼んだ結果（int）をデリゲートに入れようとした。メソッドを入れるときは `()` を付けません |
| CS0428 | メソッドグループを、デリゲートではない型に変換できない | `int x = Double;` のように、`()` を付け忘れてメソッドを呼んでいない |
| CS0123 | デリゲートの形に合うメソッドがない | `Action<int> a = Jump;` のように、引数の数や型がデリゲートと違うメソッドを入れようとした |
| CS1593 | デリゲートの引数の数とラムダ式の引数の数が違う | `Action<int> a = (x, y) => ...;` のように、引数の数を間違えた |
| CS1643 | ラムダ式に、値を返さないコードパスがある | 戻り値のある Func に、`return` のないステートメント形式のラムダ式を入れた |
| CS8773 | その機能は C# 9 では使えない | `var f = () => 1;` のように、ラムダ式を var で受けた。`Func<int> f = () => 1;` と型を書きます |
| CS0070 | イベントは、クラスの外では += と -= の左側にしか書けない | クラスの外から、イベントを呼んだり `=` で代入したりした |
| CS0067（警告） | イベントが一度も使われていない | イベントを宣言したが、発生させるコードがない |
| NullReferenceException（実行時） | null のデリゲートやイベントを呼んだ | 誰も購読していないイベントを、`?.Invoke` を使わずに呼んだ |
| MissingReferenceException（Unity、実行時） | 破棄されたオブジェクトを使おうとした | 破棄した GameObject のスクリプトが、イベントの購読を解除していなかった |

コンパイルエラーは出ないのに結果がおかしいときは、次の原因がよくあります。

- ラムダ式で購読して、同じ形のラムダ式で `-=` している。別のデリゲートなので解除されず、イベントハンドラーが呼ばれ続ける
- 購読するコードが、オブジェクトを有効にするたびに実行されているのに、解除するコードがない。そのため、同じイベントハンドラーが2回、3回と登録され、1回のイベントで何回も呼ばれる
- for 文の中でラムダ式を作り、ループ変数をそのままキャプチャしている。そのため、全部のラムダ式が、ループが終わったときの値を使う
- イベントを発生させてから値を変えている。そのため、イベントハンドラーが古い値を読む
- event を付けていない public なデリゲートのフィールドに、`+=` ではなく `=` で代入している。そのため、ほかのクラスが登録していたメソッドが消える

---

## 10. 確認クイズ

演習が全部 ✅ になったら、コードを実行せずに頭の中で答えを出してから、答えを開いてください。

**Q1.** AI が、コインを拾ったときに表示と効果音を更新するコードを、次のように書きました。CoinLabel と CoinSound をこの順に作ったあとで `wallet.Add(5);` を呼ぶと、表示と効果音はどうなりますか。また、どう直せばよいですか。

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

CoinLabel を作ったあとで CoinSound を作るので、CoinsChanged には最後に代入された PlaySound だけが入っています。`wallet.Add(5);` を呼ぶと効果音は鳴りますが、表示は変わりません。CoinLabel が登録した UpdateText は、CoinSound の `=` による代入で消えています。

直し方は2つあります。

- CoinLabel と CoinSound で、`=` を `+=` に変えます
- Wallet の `public Action<int> CoinsChanged;` を `public event Action<int> CoinsChanged;` に変えます。event にすると、クラスの外で `=` を書いた行が CS0070 エラーになるので、`+=` の書き間違いをコンパイラが見つけてくれます（第6節）

両方を直しておくのが安全です。

</details>

**Q2.**（Unity）第7節のステージ選択のボタンのコードで、AI が for 文を foreach 文に書き換えました。今度は正しく動きますか。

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

foreach の反復変数 button はループを回るたびに新しく作られますが、ラムダ式がキャプチャしているのは button ではなく index です。index は foreach の外で1回だけ宣言された変数なので、3つのラムダ式は同じ変数 index をキャプチャしています。ボタンが押される時点で、index は 3 になっています（第3節）。

直すには、ループの中で `int stageIndex = index;` のように新しい変数にコピーしてから、`() => LoadStage(stageIndex)` と書きます。問題が起きるかどうかは for か foreach かでは決まらず、キャプチャしている変数がループを回るたびに新しく作られているかどうかで決まります。

</details>

**Q3.**（Unity）ショップの画面に、次のスクリプトが付いています。プレイヤーはショップの画面を3回開いて閉じ、4回目に開いた状態でコインを1枚拾いました。効果音は何回鳴りますか。画面を閉じると OnDisable、開くと OnEnable が呼ばれます。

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

4回鳴ります（同時に鳴るので、大きな1回の音に聞こえることもあります）。

OnDisable の `-=` に渡しているラムダ式は、OnEnable で登録したラムダ式とは別のデリゲートなので、何も取り除かれません（第5節）。画面を開くたびに OnEnable で1つずつ登録が増え、4回開いた時点で、同じ処理が4つ登録されています。コインを1枚拾うと、その4つがすべて呼ばれます。

直すには、メソッドを書いて、メソッドグループで購読と解除をします。

```csharp
void OnEnable()  { wallet.CoinsChanged += PlayCoinSound; }
void OnDisable() { wallet.CoinsChanged -= PlayCoinSound; }

void PlayCoinSound(int coins)
{
    audioSource.PlayOneShot(coinSound);
}
```

</details>

**Q4.** AI が書いた Wallet の Add が、次のようになっていました。Coins が 10 のときに `wallet.Add(5);` を呼ぶと、第6節の CoinLabel の Text は何になりますか。

```csharp
public void Add(int amount)
{
    CoinsChanged?.Invoke(Coins);
    Coins += amount;
}
```

<details><summary>答え</summary>

`"コイン 10"` になります。

イベントを発生させた時点では、まだ Coins に amount を足していないので、イベントハンドラーには 10 が渡されます。そのあとで Coins は 15 になりますが、もうイベントは発生しないので、表示は 10 のままです。次にコインを拾うと、今度は 15 と表示され、表示が常に1回分遅れます。

値を変えてからイベントを発生させる順番に直します。イベントハンドラーが引数を使わずに `wallet.Coins` を直接読む場合も、同じ理由で古い値を読んでしまいます。

</details>

**Q5.**（第6章の復習）HP を管理するクラスに、盾を持つ派生クラスを AI が作りました。盾を持った状態で TakeDamage(10) を2回呼ぶと、どうなりますか。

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

`public int Value { get; protected set; } = 30;` の `= 30` は、プロパティの初期値を書く書き方で、コンストラクタで `Value = 30;` と書くのと同じ意味です。

<details><summary>答え</summary>

1回目は盾が壊れるだけで、Value は 30 のままです。2回目で、「Stack overflow.」と表示されてプログラムが止まります。

ShieldHp の TakeDamage の最後の `TakeDamage(damage);` には `base.` が付いていないので、ShieldHp 自身の TakeDamage が呼ばれます。hasShield は false なので、また最後の行に来て、ShieldHp の TakeDamage を呼びます。これが終わりなく続く無限再帰になります（第6章 第3節）。

`base.TakeDamage(damage);` に直すと、Hp の TakeDamage が呼ばれて Value が 20 になります。Value を減らす処理と Died を発生させる処理は Hp の1か所にあるので、ShieldHp では Died を発生させるコードを書く必要がありません。

</details>

---

## まとめ

- デリゲートは、メソッドへの参照を値として入れられる型です。`()` を付けないメソッドの名前（メソッドグループ）を代入して入れ、変数名に `()` を付けて呼びます。インスタンスメソッドを入れると、そのときのオブジェクトの参照も一緒に入ります
- `Action<...>` は戻り値のないメソッド用、`Func<...>` は戻り値のあるメソッド用のデリゲート型です。Func の `< >` の最後の型が、戻り値の型です
- ラムダ式（`x => x * 2`）は、名前のないメソッドをその場で書く書き方です。外側の変数をキャプチャすると、呼ばれた時点の変数の値を使います。for 文のループ変数をキャプチャするときは、ループの中で新しい変数にコピーします
- 条件や処理を Func・Action の引数で受け取ると、条件ごとに同じようなメソッドを書かずに済みます。List の Find・RemoveAll・Sort や LINQ も、この形で条件を受け取ります
- デリゲートには `+=` で複数のメソッドを登録でき、`-=` で取り除けます。ラムダ式は書くたびに別のデリゲートになるので、取り除くときは変数に入れておいたものを使います。何も登録されていないデリゲートは null なので、`?.Invoke(...)` で呼びます
- `event` を付けたデリゲートのフィールドは、クラスの外からは `+=` と `-=` しかできません。パブリッシャーは「何かが起きた」ことを知らせるだけで、誰が受け取るかを知らないので、受け取る側を増やしてもパブリッシャーを書き換えずに済みます。購読したら、使い終わったときに必ず解除します
- Unity のボタンの onClick は UnityEvent で、AddListener と RemoveListener で登録と解除をします。C# のイベントは、OnEnable で購読し、OnDisable で解除するのが基本です

これで Part 1（C# の土台）は終わりです。次の第9章からは Part 2 に入り、Unity のエディタを使います。第9章では、GameObject と Component、MonoBehaviour、Inspector と `[SerializeField]` を扱います。これまで「Unity ではこう見える」の節で読んできたスクリプトを、実際に GameObject に付けて動かします。
