# 第7章 enum と状態の管理

## 目次

- [この章のゴール](#この章のゴール)
- [0. C との違い（先にまとめ）](#0-c-との違い先にまとめ)
- [1. enum の書き方](#1-enum-の書き方)
  - [enum を宣言する](#enum-を宣言する)
  - [enum の値を使う](#enum-の値を使う)
  - [メンバーの番号と、基になる型](#メンバーの番号と基になる型)
  - [enum の既定値は 0](#enum-の既定値は-0)
- [2. enum と整数・文字列の変換](#2-enum-と整数文字列の変換)
  - [キャストで int と変換する](#キャストで-int-と変換する)
  - [どのメンバーにも当たらない番号も入る](#どのメンバーにも当たらない番号も入る)
  - [ToString でメンバーの名前を取り出す](#tostring-でメンバーの名前を取り出す)
  - [大小を比べる](#大小を比べる)
- [3. enum と switch](#3-enum-と-switch)
  - [switch 文で、状態ごとに処理を分ける](#switch-文で状態ごとに処理を分ける)
  - [switch 式で、状態ごとに値を選ぶ](#switch-式で状態ごとに値を選ぶ)
  - [switch 式の網羅性の警告（CS8509・CS8524）](#switch-式の網羅性の警告cs8509cs8524)
- [4. 状態を enum で持つ](#4-状態を-enum-で持つ)
  - [bool を並べて状態を持つと起きること](#bool-を並べて状態を持つと起きること)
  - [状態遷移表を書いてから、コードにする](#状態遷移表を書いてからコードにする)
  - [状態を切り替える処理を1か所にまとめる](#状態を切り替える処理を1か所にまとめる)
  - [状態に入ってからの時間を数える](#状態に入ってからの時間を数える)
- [5. 知っておくと読める: [Flags] の enum](#5-知っておくと読める-flags-の-enum)
- [6. Unity ではこう見える](#6-unity-ではこう見える)
  - [Inspector では、enum はドロップダウンになる](#inspector-ではenum-はドロップダウンになる)
  - [Inspector で設定した enum の値は、番号で保存される](#inspector-で設定した-enum-の値は番号で保存される)
  - [Update の中の switch](#update-の中の-switch)
  - [Animator に状態を伝える](#animator-に状態を伝える)
  - [Unity の API に出てくる enum](#unity-の-api-に出てくる-enum)
- [7. 演習](#7-演習)
  - [演習3 を書く前に](#演習3-を書く前に)
  - [演習4 を書く前に（第4章・第6章の復習: 境界の値）](#演習4-を書く前に第4章第6章の復習-境界の値)
  - [演習5 を書く前に（第3章・第4章の復習: 無いキー）](#演習5-を書く前に第3章第4章の復習-無いキー)
  - [演習6 で作るものが、ゲームの中でどう動くか](#演習6-で作るものがゲームの中でどう動くか)
  - [演習6 を書く前に（第4章の復習: 初期状態）](#演習6-を書く前に第4章の復習-初期状態)
  - [演習7 で作るものが、ゲームの中でどう動くか](#演習7-で作るものがゲームの中でどう動くか)
  - [演習8 で作るものが、ゲームの中でどう動くか](#演習8-で作るものがゲームの中でどう動くか)
- [8. よくあるエラー](#8-よくあるエラー)
- [9. 確認クイズ](#9-確認クイズ)
- [まとめ](#まとめ)

## この章のゴール

この章を終えたとき、次のことができるようになっていることを目指します。

- `enum EnemyState { Idle, Chase, Attack, Dead }` のような enum を宣言し、`EnemyState.Chase` のようにメンバーを使える
- enum と int をキャストで変換したときに何が起きるかを説明でき、どのメンバーにも当たらない番号が入りうることに注意できる
- switch 文と switch 式で、enum の値ごとに処理や値を分けられる。switch 式の警告 CS8509・CS8524 が何を知らせているのかを説明できる
- 敵やドアの「今どの状態にいるか」を enum のフィールドで持ち、状態遷移表をもとに、条件に応じて次の状態に切り替えるコードを書ける
- Unity の Inspector で enum のフィールドがどう表示され、どう保存されるかを理解し、enum の途中にメンバーを足したときに起きる不具合に気づける

ゲームの敵は、プレイヤーに気づく前はその場で待機し、気づいたら追いかけ、近づいたら攻撃し、HP が 0 になったら倒れます。このように、ある時点では必ずどれか1つに決まっていて、条件によって別のものに切り替わる値を、この章では **状態** と呼びます。ドアの「閉まっている・開いている・鍵がかかっている」や、ゲーム全体の「タイトル画面・プレイ中・ポーズ中・ゲームオーバー」も状態です。

第6章の演習9では、トロールが「ためた時間」をフィールドで覚えておき、Tick のたびにその値を進めました。この章では、同じように「今どの状態にいるか」をフィールドで覚えておきます。そのために使う型が enum です。状態は int や string や bool の組み合わせでも持てますが、第4節で説明するように、enum で持つと、ありえない状態の組み合わせになる不具合が起きなくなり、名前の書き間違いもコンパイラが見つけてくれます。

---

## 0. C との違い（先にまとめ）

C にも enum があります。

```c
// C
enum EnemyState { ENEMY_IDLE, ENEMY_CHASE, ENEMY_ATTACK, ENEMY_DEAD };

enum EnemyState s = ENEMY_CHASE;
int n = s;      // そのまま int として使える
s = 7;          // どの名前にも当たらない値も、そのまま入る
```

C の enum のメンバーの名前は、ファイル全体で共有されます。別の enum にも `IDLE` という名前があると衝突するので、`ENEMY_IDLE` のように接頭辞を付けて区別するのが普通です。また、C の enum は int とほとんど同じものとして扱われ、int との間で自由に代入できます。

C# の enum は、宣言の形は C と同じですが、次の点が違います。

| 項目 | C | C# |
|---|---|---|
| メンバーの名前の使い方 | `ENEMY_IDLE` のように名前だけで使います。名前の衝突を避けるために接頭辞を付けます | `EnemyState.Idle` のように、必ず型の名前を付けて使います。別の enum に `Idle` があっても衝突しないので、接頭辞は付けません |
| int との変換 | 代入するだけで変換されます | `(int)state` や `(EnemyState)2` のように、キャストを書く必要があります。書かずに代入すると CS0266 エラーになります |
| 名前を文字列にする | 名前の文字列を並べた配列を自分で用意します | `state.ToString()` で、`"Chase"` のようなメンバーの名前の文字列が得られます |
| 内部で使う整数の型 | 処理系が決めます（多くは int） | 指定しなければ int です。`enum EnemyState : byte` のように指定することもできます |
| どの名前にも当たらない値 | 代入すれば入ります | キャストすれば入ります（第2節）。C と同じく、入れたときに検査はされません |

C# の enum も、整数に名前を付けて使う仕組みという点では C と同じです。違うのは、C# の enum が int とは別の型として扱われることです。そのため、敵の状態を入れる変数に、ダメージや HP のような int をうっかり代入すると、コンパイルエラーで気づけます。

---

## 1. enum の書き方

**列挙型**（enumeration type）は、決まった数の名前付き定数のどれかを値として持つ型です。C# のキーワードから、enum とも呼ばれます。名前付き定数の1つ1つを、列挙型の **メンバー** と呼びます。

### enum を宣言する

```csharp
public enum EnemyState
{
    Idle,
    Chase,
    Attack,
    Dead,
}
```

| 行 | 意味 |
|---|---|
| `public enum EnemyState` | EnemyState という名前の列挙型を宣言します。クラスと同じく、型の名前は大文字で始めます。状態は一度に1つしか持たないので、名前は単数形にします |
| `Idle,` | 1つ目のメンバーです。番号を書いていないので、0 になります |
| `Chase,` | 2つ目のメンバーです。1つ前のメンバーの番号に 1 を足した 1 になります |
| `Attack,` と `Dead,` | 同じ規則で、2 と 3 になります。最後のメンバーのあとの `,` は、書いても書かなくても構いません。書いておくと、メンバーを足すときに前の行を直さずに済みます |

enum は、クラスの外（ファイルのいちばん外側）にも、クラスの中にも宣言できます。この章の Types.cs のようにクラスの外に宣言すると、どこからでも `EnemyState` という名前で使えます。クラスの中に宣言した場合は、`Enemy.State` のように、外側のクラスの名前を付けて使います。

### enum の値を使う

```csharp
EnemyState state = EnemyState.Idle;

if (state == EnemyState.Idle)
{
    state = EnemyState.Chase;
}
```

| 行 | 意味 |
|---|---|
| `EnemyState state = EnemyState.Idle;` | EnemyState 型の変数 state を作り、Idle を入れます。メンバーは `型の名前.メンバーの名前` の形で書きます |
| `if (state == EnemyState.Idle)` | `==` で、state が Idle かどうかを比べます |
| `state = EnemyState.Chase;` | state を Chase に変えます。これが「状態を切り替える」処理のいちばん単純な形です |

`EnemyState.Chace` のようにメンバーの名前を書き間違えると、CS0117 エラーになります。もし状態を `"Chase"` のような string で持っていたら、`state == "Chace"` と書き間違えてもコンパイルエラーにならず、その if が一度も true にならないだけです。enum を使う理由の1つは、この書き間違いをコンパイラに見つけてもらえることです。

enum は、第5章で学んだ **値型** です。代入すると値がコピーされ、null を入れることはできません。

### メンバーの番号と、基になる型

enum のメンバーは、内部では整数として持たれています。この整数の型を、enum の **基になる型**（underlying type）と呼びます。指定しなければ int です。

メンバーの番号は、自分で付けることもできます。Types.cs の ItemRarity は、番号を明示しています。

```csharp
public enum ItemRarity
{
    Common = 1,
    Rare = 2,
    Epic = 3,
}
```

番号を明示するのは、番号そのものに意味があるときです。たとえば、セーブデータにレア度を番号で保存する場合、あとでメンバーの並び順を変えても、保存済みの番号の意味が変わらないようにしておく必要があります。Unity では、Inspector で設定した enum の値が同じ理由で問題になります（第6節）。

番号を明示したメンバーと、明示していないメンバーを混ぜることもできます。その場合、明示していないメンバーは、1つ前のメンバーの番号に 1 を足した値になります。

### enum の既定値は 0

第4章で、フィールドに何も代入しなければ、int は 0、bool は false という **既定値** になると説明しました。enum のフィールドも同じで、何も代入しなければ **番号が 0 の値** になります。

| enum | 番号が 0 のメンバー | 何も代入しなかったフィールドの値 |
|---|---|---|
| EnemyState（番号を書いていない） | Idle（1つ目のメンバー） | Idle |
| DoorState（Types.cs。1つ目は Closed） | Closed | Closed |
| ItemRarity（番号を 1 から付けている） | ありません | 番号 0 の値です。どのメンバーにも当たりません |

最後の行のように、番号が 0 のメンバーがない enum では、何も代入しなかったフィールドが、どのメンバーにも当たらない値になります。Microsoft の .NET の設計ガイドラインでも、enum には番号が 0 のメンバーを用意し、既定の状態として扱える名前（`None` など）にすることが推奨されています。

ゲームでは、1つ目のメンバー（番号 0）を「new した直後や、ゲームを始めた直後にそうなっていてほしい状態」にしておくと、初期状態の設定漏れが起きにくくなります。EnemyState の1つ目が Idle なのは、そのためです。反対に、1つ目のメンバーが望む初期状態でない場合は、コンストラクタなどで明示的に代入する必要があります。演習6のドアは、こちらの場合にあたります。

---

## 2. enum と整数・文字列の変換

### キャストで int と変換する

enum と int の間で変換するには、キャストが必要です。第1章で int を float に変換したときの `(float)` と同じ書き方です。

```csharp
EnemyState state = EnemyState.Attack;
int n = (int)state;                  // 2
EnemyState s2 = (EnemyState)1;       // Chase
```

| 行 | 意味 |
|---|---|
| `int n = (int)state;` | state の番号を取り出します。Attack は3つ目のメンバーなので 2 です |
| `EnemyState s2 = (EnemyState)1;` | 番号 1 を EnemyState として扱います。番号 1 のメンバーは Chase です |

キャストを書かずに `int n = state;` や `EnemyState s2 = 1;` と書くと、CS0266 エラーになります。また、`state == 1` のように enum と int を直接比べると、CS0019 エラーになります。

ゲームでは、enum を番号にして計算したいときにキャストを使います。演習3では、向きの番号に 1 を足して、隣の向きを求めます。

### どのメンバーにも当たらない番号も入る

キャストには注意点があります。どのメンバーにも当たらない番号をキャストしても、エラーにならずにそのまま入ります。

```csharp
EnemyState s = (EnemyState)99;    // コンパイルエラーにも、実行時のエラーにもならない
```

C# は、キャストのときに「その番号のメンバーがあるか」を調べません。C の enum に 7 を代入できるのと同じです。そのため、外から受け取った番号（セーブデータから読み込んだ番号など）を enum にキャストするときは、範囲外の値が入っている可能性を考えておく必要があります。番号がメンバーとして定義されているかは、`Enum.IsDefined(typeof(EnemyState), n)` で確かめられます。この書き方は、読めれば十分です。

### ToString でメンバーの名前を取り出す

enum の値に `ToString()` を呼ぶと、メンバーの名前の文字列が返ります。`$"{state}"` のように文字列補間に入れたときも、ToString が呼ばれます。

| コード | 結果 |
|---|---|
| `EnemyState.Chase.ToString()` | `"Chase"` です |
| `$"状態: {EnemyState.Dead}"` | `"状態: Dead"` です |
| `((EnemyState)99).ToString()` | `"99"` です。どのメンバーにも当たらないので、番号がそのまま文字列になります |

ToString で得られるのは、コードに書いたメンバーの名前そのものです。デバッグのためにログに出すときには便利ですが、プレイヤーに見せる文字列（「追跡中」など）にしたいときは、第3節の switch で、値ごとに表示する文字列を選びます。演習2でこれを書きます。

### 大小を比べる

enum の値どうしは、`<` や `>` でも比べられます。比べられるのは番号の大小です。

```csharp
bool b = EnemyState.Idle < EnemyState.Dead;   // true（0 < 3）
```

この比較は、番号の並び順に意味がある enum でだけ使います。ItemRarity のように「番号が大きいほどレア度が高い」と決めてある enum なら、「Rare 以上のアイテムだけ光らせる」という条件を `item.Rarity >= ItemRarity.Rare` と書けます。一方、EnemyState の並び順には特に意味がないので、`state > EnemyState.Chase` のような比較は、読む人には何を確かめたいのかが分かりません。さらに、あとでメンバーの並び順を変えると、結果が変わってしまいます。

---

## 3. enum と switch

### switch 文で、状態ごとに処理を分ける

第2章の switch 文は、enum と組み合わせて使うことの多い構文です。

```csharp
switch (state)
{
    case EnemyState.Idle:
        Console.WriteLine("周りを見回す");
        break;
    case EnemyState.Chase:
        Console.WriteLine("プレイヤーに向かって走る");
        break;
    case EnemyState.Attack:
        Console.WriteLine("剣を振る");
        break;
    case EnemyState.Dead:
        break;
}
```

| 行 | 意味 |
|---|---|
| `switch (state)` | state の値によって処理を分けます |
| `case EnemyState.Idle:` | state が Idle のときの処理の始まりです。case ラベルにも `EnemyState.` を付けます。`case Idle:` と書くと、CS0103 エラーになります |
| `break;` | 第2章と同じく、各 case の最後に必要です |
| `case EnemyState.Dead:` と `break;` | 倒れているときは何もしません。何もしない状態の case も書いておくと、書き忘れたのではなく「何もしないと決めた」ことが読む人に伝わります |

switch 文では、どの case にも当たらない値が来ても、エラーにも警告にもなりません。何も実行されずに switch を抜けるだけです。そのため、EnemyState にあとから `Stunned`（気絶）を足したときに、この switch に case を足し忘れても、気絶した敵が何もしないだけで、コンパイラは教えてくれません。どの case にも当たらない値のときに何かしたい場合は、第2章と同じく `default:` を書きます。

### switch 式で、状態ごとに値を選ぶ

第2章では、switch 式は「読めれば十分」としました。この章からは、自分で書いても構いません。enum の値ごとに値を1つ選ぶ処理は、switch 式で短く書けます。

```csharp
float speed = state switch
{
    EnemyState.Idle => 0f,
    EnemyState.Chase => 3.5f,
    EnemyState.Attack => 0.5f,
    _ => 0f,
};
```

| 行 | 意味 |
|---|---|
| `state switch` | state の値によって、結果の値を選びます |
| `EnemyState.Idle => 0f,` | 定数パターン（第2章）です。state が Idle なら、結果は 0f です |
| `EnemyState.Attack => 0.5f,` | 攻撃中は、ゆっくり前に出る速さにします |
| `_ => 0f,` | 破棄パターン（第2章）です。上のどれにも当たらなかった値、つまり Dead と、どのメンバーにも当たらない値では 0f です |

C# 9 からは、`EnemyState.Attack or EnemyState.Dead => 0f,` のように、`or` で複数のパターンをまとめて書けます。AI のコードで見かけたら、「どちらかに当たれば、この行の結果になる」と読んでください。

### switch 式の網羅性の警告（CS8509・CS8524）

switch 式は、必ず値を1つ返す必要があります。そのため、どのパターンにも当たらない値がありうるとき、コンパイラは警告を出します。入力のすべての値がどれかのパターンに当たることを、switch 式が **網羅的**（exhaustive）であると言います。

```csharp
float speed = state switch
{
    EnemyState.Idle => 0f,
    EnemyState.Chase => 3.5f,
};
```

| 警告 | 出る場面 | この例では |
|---|---|---|
| CS8509 | enum のメンバーの中に、どのパターンにも当たらないものがある | Attack と Dead のパターンがないので、この警告が出ます |
| CS8524 | メンバーはすべて書いたが、どのメンバーにも当たらない値（`(EnemyState)99` など）に当たるパターンがない | Attack と Dead のパターンを書き足すと、CS8509 は消えて、代わりにこの警告が出ます |

どちらも警告なのでビルドは通ります。しかし、実行中にどのパターンにも当たらない値が来ると、例外（.NET では SwitchExpressionException）が発生します。最後に `_ =>` を書けば、どちらの警告も出なくなります。

CS8509 は、enum にメンバーを足したときに役に立ちます。EnemyState に Stunned を足すと、Stunned のパターンがない switch 式のすべてで CS8509 が出るので、直す必要がある場所が分かります。ただし、`_ =>` を書いてある switch 式では、Stunned は `_` に当たるので警告は出ません。`_` の結果が Stunned にとっても正しいかどうかは、自分で確かめる必要があります。

---

## 4. 状態を enum で持つ

### bool を並べて状態を持つと起きること

AI に「敵が待機・追跡・攻撃をするようにして」と頼むと、次のように bool を並べたコードが出てくることがあります。

```csharp
bool isChasing;
bool isAttacking;
bool isDead;
```

3つの bool の組み合わせは 2 × 2 × 2 = 8 通りあります。しかし、ゲームとして意味があるのは、全部 false（待機中）、isChasing だけ true、isAttacking だけ true、isDead だけ true の4通りだけです。残りの4通り、たとえば isAttacking と isDead が両方 true という組み合わせは、ゲームの中ではありえない状態です。

それでも、コードの書き方によっては、この組み合わせになります。

```csharp
void Die()
{
    isDead = true;
    // isAttacking = false; を書き忘れた
}
```

この Die を攻撃中に呼ぶと、isDead と isAttacking が両方 true になります。攻撃の処理が `if (isAttacking)` だけを見ていると、倒れたはずの敵が攻撃を続けます。bool で状態を持つと、状態を変えるすべての場所で、ほかの bool を正しく false にしているかを確かめる必要があり、bool を1つ足すたびに確かめる場所が増えます。

enum で持つと、この問題は起きません。

```csharp
EnemyState state;

void Die()
{
    state = EnemyState.Dead;
}
```

state には、Idle・Chase・Attack・Dead のうち1つの値しか入りません。Dead を代入した時点で、state は Attack ではなくなります。同時に1つしか成り立たないものは、bool を並べずに、enum のフィールド1つで持つのが基本です。

ただし、同時に成り立ってよいものは別々に持ちます。たとえば「毒を受けている」は、待機中でも追跡中でも成り立つので、EnemyState のメンバーにはせず、`bool isPoisoned` のように別のフィールドにします。もし EnemyState に `ChasePoisoned` のようなメンバーを足したくなったら、同時に成り立つものを1つの enum に入れてしまっていないかを確かめてください。

### 状態遷移表を書いてから、コードにする

状態が別の状態に切り替わることを **状態遷移**（state transition）と呼びます。決まった数の状態と、状態遷移の規則で動く仕組みを **有限状態機械**（finite state machine、FSM）と呼び、ゲーム開発では **ステートマシン** と呼ぶことが多いです。Unity の Animator（キャラクターのアニメーションを切り替える機能）も、ステートマシンとして作られています。

ステートマシンをコードにする前に、「どの状態のときに、何が起きたら、どの状態に切り替わるか」を表にしておくと、書き漏れに気づきやすくなります。この表を **状態遷移表** と呼びます。

例として、ダメージを受けると 2 秒間無敵になるプレイヤーを考えます。状態は次の3つです。

```csharp
public enum PlayerState
{
    Normal,       // 通常
    Invincible,   // 無敵（ダメージを受けた直後）
    Dead,         // 倒れた
}
```

| 今の状態 | 起きたこと | 次の状態 | そのときにすること |
|---|---|---|---|
| Normal | 1 以上のダメージを受けて、HP が残った | Invincible | HP を減らします |
| Normal | 1 以上のダメージを受けて、HP が 0 になった | Dead | HP を減らします |
| Invincible | ダメージを受けた | Invincible のまま | 何もしません。無敵なので HP も減りません |
| Invincible | 無敵になってから 2 秒たった | Normal | |
| Dead | 何が起きても | Dead のまま | 何もしません |

表を書くと、「無敵中にダメージを受けたらどうなるか」「倒れたあとに時間がたったらどうなるか」のように、仕様を考えた人が決めていなかった組み合わせに気づけます。AI にステートマシンを書いてもらうときも、この表を一緒に渡すと、意図どおりのコードが返ってきやすくなります。

### 状態を切り替える処理を1か所にまとめる

この表をコードにすると、次のようになります。

```csharp
public class Player
{
    public PlayerState State { get; private set; }
    public int Hp { get; private set; }

    private float timeInState;   // 今の状態に入ってからの時間（秒）

    public Player()
    {
        Hp = 3;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || State != PlayerState.Normal)
        {
            return;
        }

        Hp -= damage;
        if (Hp <= 0)
        {
            Hp = 0;
            ChangeState(PlayerState.Dead);
        }
        else
        {
            ChangeState(PlayerState.Invincible);
        }
    }

    public void Tick(float deltaTime)
    {
        timeInState += deltaTime;

        switch (State)
        {
            case PlayerState.Normal:
                break;
            case PlayerState.Invincible:
                if (timeInState >= 2f)
                {
                    ChangeState(PlayerState.Normal);
                }
                break;
            case PlayerState.Dead:
                break;
        }
    }

    private void ChangeState(PlayerState next)
    {
        State = next;
        timeInState = 0f;
    }
}
```

| 行 | 意味 |
|---|---|
| `public PlayerState State { get; private set; }` | 今の状態です。何も代入していないので、new した直後は番号 0 の Normal です（第1節）。クラスの外からは読むだけにして、状態を変えられるのはこのクラスの中だけにしています |
| `private float timeInState;` | 今の状態に入ってから何秒たったかを覚えておくフィールドです。無敵の 2 秒を数えるのに使います |
| `if (damage <= 0 \|\| State != PlayerState.Normal)` | 状態遷移表の「Invincible でダメージを受けた」と「Dead で何が起きても」の行です。Normal 以外の状態では、ダメージを受けません |
| `ChangeState(PlayerState.Dead);` | HP が 0 になったら、Dead に切り替えます |
| `ChangeState(PlayerState.Invincible);` | HP が残ったら、Invincible に切り替えます |
| `timeInState += deltaTime;` | Tick のたびに、今の状態に入ってからの時間を進めます |
| `switch (State)` | 今の状態ごとに、Tick でする処理を分けます。状態遷移表の「今の状態」の列に対応します |
| `if (timeInState >= 2f)` | 無敵になってから 2 秒たったら、Normal に戻します |
| `private void ChangeState(PlayerState next)` | 状態を切り替えるときは、必ずこのメソッドを通すことにしています |
| `timeInState = 0f;` | 新しい状態に入ったので、時間を 0 から数え直します |

ChangeState を作らずに `State = PlayerState.Invincible;` と直接代入しても、コードは動きます。ただしその場合、代入するすべての場所に `timeInState = 0f;` も書く必要があります。1か所でも書き忘れると、前の状態で数えていた時間が残ったまま、次の状態が始まります。たとえば、Normal のまま 5 秒過ごしたあとでダメージを受けると、timeInState が 5 のまま Invincible に入ります。すると次の Tick で `timeInState >= 2f` が true になり、すぐに Normal に戻ります。プレイヤーから見ると、無敵時間が一瞬で終わる不具合です。

状態を切り替えるときに毎回すること（時間を 0 に戻す、効果音を鳴らす、アニメーションを切り替える、など）は、このように1つのメソッドにまとめておきます。AI のコードでは、このメソッドが `ChangeState`、`SetState`、`TransitionTo` のような名前で出てきます。

### 状態に入ってからの時間を数える

上の Player のように「今の状態に入ってから何秒たったか」を数えるフィールドを1つ持っておくと、「無敵は 2 秒」「攻撃の予備動作は 0.5 秒」のような、状態ごとの時間の規則を同じ形で書けます。

第6章の演習9のトロールでは、ためた時間の端数を次の Tick に持ち越しました。状態の切り替えでは、上の ChangeState のように、端数を持ち越さずに 0 に戻す書き方がよく使われます。どちらにするかはゲームの仕様で決まることなので、演習では問題文にどちらにするかを書いています。

---

## 5. 知っておくと読める: [Flags] の enum

ここまでの enum の値は、どれか1つのメンバーでした。Unity の API には、複数のメンバーを同時に持てる enum も出てきます。

```csharp
[Flags]
public enum Element
{
    None = 0,
    Fire = 1,
    Ice = 2,
    Thunder = 4,
}

Element weakness = Element.Fire | Element.Thunder;
bool weakToFire = (weakness & Element.Fire) != 0;   // true
```

| 行 | 意味 |
|---|---|
| `[Flags]` | **属性**（attribute）と呼ばれる、型やメンバーに付ける追加の情報です。`[Flags]` は、この enum をビットの組み合わせとして使うことを表します。付けると、ToString の結果が `"Fire, Thunder"` のようになります。Unity の `[SerializeField]` も属性です（第9章） |
| `Fire = 1, Ice = 2, Thunder = 4,` | 各メンバーの番号を、2 の累乗にしています。2進数では 001、010、100 なので、それぞれが別のビットを表します |
| `Element.Fire \| Element.Thunder` | ビットごとの OR です。番号は 1 \| 4 = 5 になり、火と雷の両方を持つ値になります |
| `(weakness & Element.Fire) != 0` | ビットごとの AND で、Fire のビットが立っているかを調べます。`weakness.HasFlag(Element.Fire)` と書くこともできます |

C で `#define` を並べて書いていたビットマスクを、enum で書いたものです。Unity では、Rigidbody2D のどの方向の動きを止めるかを表す RigidbodyConstraints2D が、この形の enum です。この節の書き方は、読めれば十分です。演習では使いません。

---

## 6. Unity ではこう見える

### Inspector では、enum はドロップダウンになる

```csharp
public class Enemy : MonoBehaviour
{
    [SerializeField] EnemyState startState = EnemyState.Idle;
}
```

`[SerializeField]` を付けた enum のフィールドは、Inspector でドロップダウン（選択肢の一覧から1つを選ぶ欄）として表示されます。選択肢には、enum のメンバーの名前が並びます。状態を int で持った場合は、Inspector に数字を入力する欄が表示されるだけなので、「2 は何の状態だったか」を覚えておく必要があり、どの状態にも当たらない 7 のような値も入力できてしまいます。enum なら、メンバーの中からしか選べません。Inspector と `[SerializeField]` は第9章で扱います。

### Inspector で設定した enum の値は、番号で保存される

Unity は、Inspector で設定した enum の値を、メンバーの名前ではなく番号で、シーンや Prefab のファイルに保存します。これが原因で、次のような不具合が起きます。

1. シーンに敵を10体置き、そのうち3体の startState を Inspector で Chase（番号 1）に設定しました
2. あとで、EnemyState の Idle と Chase の間に Patrol（巡回）を足しました

```csharp
public enum EnemyState
{
    Idle,     // 0
    Patrol,   // 1  ← 足したメンバー
    Chase,    // 2  ← 1 から 2 に変わった
    Attack,   // 3
    Dead,     // 4
}
```

3. シーンのファイルには、3体の startState が番号 1 として保存されています。番号 1 は今は Patrol なので、3体は Patrol として動き始めます。Inspector を開いても、Patrol と表示されます

コンパイルエラーも警告も出ないので、気づきにくい不具合です。Inspector で設定する enum にメンバーを足すときは、最後に足すか、第1節のように番号を明示して、すでにあるメンバーの番号を変えないようにします。AI に enum のメンバーを足してもらったときも、途中に挿入していないかを確かめてください。

### Update の中の switch

第4節の Player を Unity のスクリプトにすると、次のようになります。Unity では、Tick の代わりに、毎フレーム呼ばれる Update の中で状態ごとの処理をします（Update と Time.deltaTime は第10章で扱います）。

```csharp
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int maxHp = 3;
    [SerializeField] float invincibleTime = 2f;
    [SerializeField] SpriteRenderer spriteRenderer;

    PlayerState state;
    int hp;
    float timeInState;

    void Start()
    {
        hp = maxHp;
    }

    void Update()
    {
        timeInState += Time.deltaTime;

        switch (state)
        {
            case PlayerState.Normal:
                break;
            case PlayerState.Invincible:
                spriteRenderer.enabled = (int)(timeInState / 0.1f) % 2 == 0;
                if (timeInState >= invincibleTime)
                {
                    ChangeState(PlayerState.Normal);
                }
                break;
            case PlayerState.Dead:
                break;
        }
    }

    // TakeDamage は第4節の Player と同じなので省略します

    void ChangeState(PlayerState next)
    {
        state = next;
        timeInState = 0f;
        spriteRenderer.enabled = true;
    }
}
```

| 行 | この章の知識で読むと |
|---|---|
| `PlayerState state;` | 今の状態です。何も代入していないので、ゲームを始めた直後は番号 0 の Normal です。`[SerializeField]` を付けていないので、Inspector には表示されません |
| `timeInState += Time.deltaTime;` | Time.deltaTime は、前のフレームから経った時間（秒）です。第4節の Tick の deltaTime と同じ役割です |
| `switch (state)` | 第4節と同じく、今の状態ごとに処理を分けます |
| `spriteRenderer.enabled = (int)(timeInState / 0.1f) % 2 == 0;` | 無敵中は、0.1 秒ごとにキャラクターの画像の表示と非表示を切り替えて、点滅させます。timeInState を 0.1 で割って int にキャストすると、0、1、2、… と 0.1 秒ごとに 1 ずつ増える数になります。それが偶数のときだけ表示します |
| `spriteRenderer.enabled = true;` | 状態が切り替わったら、画像をいったん表示に戻します。点滅の途中で Normal に戻ったときに、画像が消えたままになるのを防ぎます |

点滅のように「その状態の間ずっと続ける処理」は Update の switch の中に、画像を表示に戻すような「状態が切り替わるときに1回だけする処理」は ChangeState の中に書く、と分けておくと、あとで読むときにどこに何が書いてあるかを探しやすくなります。

### Animator に状態を伝える

Unity の Animator を使うと、キャラクターのアニメーション（待機・走る・攻撃など）を切り替えられます。スクリプトの状態を Animator に伝えるときに、AI は次のように書くことがあります。

```csharp
animator.SetInteger("State", (int)state);
```

Animator 側に "State" という名前の int のパラメーターを作っておき、そこに enum の番号を渡しています。第2節のキャストを使っています。この書き方では、Animator 側の「State が 2 なら攻撃のアニメーションにする」という設定が、enum の番号と一致している必要があります。前の小節と同じく、enum の途中にメンバーを足すと番号がずれて、違うアニメーションが再生されます。

### Unity の API に出てくる enum

Unity の API にも、enum がたくさん出てきます。rb は Rigidbody2D です（第12章）。

| コード | enum | 意味 |
|---|---|---|
| `rb.AddForce(Vector2.up * 5f, ForceMode2D.Impulse);` | ForceMode2D | 力の加え方です。Impulse は、一瞬で勢いを与えます。ジャンプによく使います |
| `rb.bodyType = RigidbodyType2D.Kinematic;` | RigidbodyType2D | 物理演算での扱い方です。Kinematic にすると、重力や衝突で動かされなくなります |
| `rb.constraints = RigidbodyConstraints2D.FreezeRotation;` | RigidbodyConstraints2D | 第5節の [Flags] の enum です。FreezeRotation は、回転を止めます |

AI のコードで知らない型の名前が出てきたら、スクリプトリファレンスでその型のページを開いてください。enum であれば、選べるメンバーの一覧と、それぞれの意味が載っています。

---

## 7. 演習

```bash
dotnet run
```

最初に実行すると、ほとんどの演習が ❌ になります。仮に書いてある答えがたまたま正解と一致する問題だけは ✅ になります。`Exercises.cs` の `TODO` の部分を書き換えてから、もう一度 `dotnet run` を実行してください。全部 ✅ になれば、この章の演習は完了です。

演習1〜5 は Exercises クラスの中にあり、演習6〜8 は、その下に演習ごとのクラスとして並んでいます。クラスの宣言の行（`public class Door` など）と、メソッドやプロパティの名前・引数・戻り値の型は変えないでください。採点プログラムがその形を使っているので、変えるとコンパイルエラーになり、全部の演習が採点されなくなります。

演習で使う enum（EnemyState・Direction・ItemRarity・DoorState・TrapState）と、Item・GameRules・IDamageable は、`Types.cs` に書いてあります。Types.cs は書き換えず、中身を読んで使ってください。GameRules には、演習4と演習8で使う距離と時間の数値がまとめてあります。`GameRules.AttackRange` のように、クラスの名前を付けて使います。

| 演習 | 内容 | 使う知識 |
|---|---|---|
| 1 | 実行結果の予想 | 第1節・第2節。番号、キャスト、ToString、既定値、大小の比較 |
| 2 | 状態を画面に出す文字列にする | 第3節。switch 文か switch 式と、どのメンバーにも当たらない値の扱い |
| 3 | 向きを90度回す | 第2節。enum と int のキャストと、第1章の `%` |
| 4 | 距離と HP から状態を決める | 第1節。if を調べる順番と、境界の値（第4章・第6章の復習） |
| 5 | 状態ごとの敵の数 | Dictionary のキーに enum を使う。無いキーの扱い（第3章・第4章の復習） |
| 6 | 鍵のかかるドア | 第4節。状態遷移と、操作が失敗したときの状態。初期状態（第4章の復習） |
| 7 | 一定の間隔で作動する罠 | 第4節。状態に入ってからの時間を数えて、次の状態に切り替える |
| 8 | 警備兵の AI | この章の全体。距離・時間・ダメージで状態を切り替える。第6章のインターフェース |

### 演習3 を書く前に

TurnRight は、向きの番号に 1 を足し、4 になったら 0 に戻す計算です。第1章の `%` を使うと、if を使わずに書けます。

TurnLeft では、番号から 1 を引く計算をそのまま `%` と組み合わせると、Up（番号 0）のときに問題が起きます。C と同じく、C# の `%` は、左側が負の数のときは結果も負の数になります（`-1 % 4` は `-1` です）。第2節で説明したとおり、`(Direction)(-1)` はエラーにならず、どのメンバーにも当たらない値になります。書いたら、Up を渡したときに計算の途中の値がいくつになるかを紙に書いて、負の数になっていないかを確かめてください。

### 演習4 を書く前に（第4章・第6章の復習: 境界の値）

第4章の演習3・5では「0 以下なら何もしない」の条件を書き漏らし、第6章の演習3では `<= 0` とすべきところを `== 0` と書いていました。演習4には、「0 以下」「1.5 以下」「8 以下」という3つの境界があります。

書く前に、次の表の「返すべき状態」の列を、問題文の規則から自分で埋めてください。書き終えたら、自分のコードの各 if の条件に表の値を入れて、表と同じ結果になるかを1行ずつ確かめます。

| hp | distance | 返すべき状態 |
|---|---|---|
| 1 | 100 | |
| 0 | 100 | |
| -1 | 100 | |
| 30 | 1.5 | |
| 30 | 1.6 | |
| 30 | 8 | |
| 30 | 8.1 | |

「以下」は `<=`、「より小さい（未満）」は `<` です。問題文がどちらの言葉を使っているかを確かめてください。また、if を調べる順番も結果に影響します。hp が 0 で distance が 1 のとき、Attack の条件と Dead の条件の両方に当てはまりますが、返すべきなのは Dead です。

### 演習5 を書く前に（第3章・第4章の復習: 無いキー）

第3章の演習7と第4章の演習7では、Dictionary にまだ登録されていないキーを読もうとして、KeyNotFoundException になりました。`counts[state]++` は、「counts[state] を読んで、1 を足して、書き戻す」という処理なので、state のキーがまだ無いと、読む段階で例外になります。ある状態の敵を初めて見つけたときと、2体目以降を見つけたときで、することが違う点に注意してください。

Dictionary のキーには、enum も使えます。`Dictionary<EnemyState, int>` は、キーが EnemyState、値が int の Dictionary です。

### 演習6 で作るものが、ゲームの中でどう動くか

演習6の Door は、ダンジョンにある鍵付きのドアです。プレイヤーは鍵を使って鍵を開け、ドアを開けて通ります。通ったあとで、ドアを閉めて鍵をかけ直すこともできます。

状態遷移表は次のとおりです。表にない組み合わせの操作は、すべて失敗です。

| 今の状態 | 操作 | 次の状態 | 戻り値 |
|---|---|---|---|
| Locked | `Unlock()` | Closed | true |
| Closed | `Open()` | Open | true |
| Open | `Close()` | Closed | true |
| Closed | `Lock()` | Locked | true |
| 上の4行のどれにも当たらない組み合わせ | | 変わりません | false |

時間順に並べると、次のようになります。

| 時間 | 起きたこと | State | 戻り値 | 理由 |
|---|---|---|---|---|
| 0 秒 | ドアが置かれた（`new Door()`） | Locked | | このドアは、最初は鍵がかかっているからです |
| 1 秒 | プレイヤーがドアを開けようとした（`Open()`） | Locked | false | 鍵がかかっているので開きません。画面には「鍵がかかっている」と表示する想定です |
| 2 秒 | 鍵を使った（`Unlock()`） | Closed | true | 鍵が開きました。ドアはまだ閉まっています |
| 3 秒 | もう一度、鍵を使った（`Unlock()`） | Closed | false | もう鍵は開いているので、何も起きません。false が返るので、呼び出した側は鍵のアイテムを減らさずに済みます |
| 4 秒 | ドアを開けた（`Open()`） | Open | true | |
| 5 秒 | 開いたまま鍵をかけようとした（`Lock()`） | Open | false | 開いたドアには鍵をかけられません。ここで State を Locked にしてしまうと、画面ではドアが開いているのに、State は「閉まっていて鍵がかかっている」という食い違いが起きます |
| 6 秒 | ドアを閉めた（`Close()`） | Closed | true | |
| 7 秒 | 鍵をかけた（`Lock()`） | Locked | true | |

操作が失敗したときに State を変えないことと、false を返すことは、どちらも必要です。呼び出した側（プレイヤーのスクリプトなど）は、戻り値を見て「開いたら効果音を鳴らす」「失敗したらメッセージを出す」のように、することを決めます。

ドアが2つある場合、それぞれのドアは別々に状態を持ちます。ドアA の鍵を開けても、ドアB は Locked のままです。

### 演習6 を書く前に（第4章の復習: 初期状態）

第4章の演習8では、初期状態（new した直後の状態）がゲームの仕様と合っていないことに、2回続けて気づけませんでした（第6章の演習8では、正しく書けています）。演習6では、次の2点を書く前に確かめてください。

1. Types.cs の DoorState の並び順を見て、Door のコンストラクタで何も代入しなかった場合、new した直後の State が何になるか（第1節「enum の既定値は 0」）
2. その値は、上の表の「0 秒」の行と合っているか。合っていなければ、どこで何を代入すればよいか

### 演習7 で作るものが、ゲームの中でどう動くか

演習7の Trap は、床から一定の間隔でトゲが出る罠です。プレイヤーは、トゲが引っ込んでいる間に通り抜けます。トゲが急に出るとプレイヤーはよけられないので、出る直前の 1 秒間は床を赤く光らせて予告します（Warning）。

Trap の状態は、Off → Warning → On → Off → … の順に、この順番だけで切り替わります。

| 状態 | とどまる時間 | IsDangerous | 画面で起きていること |
|---|---|---|---|
| Off | 2 秒 | false | トゲは引っ込んでいます。通り抜けられます |
| Warning | 1 秒 | false | 床が赤く光っています。まだ通れますが、もうすぐトゲが出ます |
| On | 1.5 秒 | true | トゲが出ています。触れるとダメージを受けます |

| 時間 | 起きたこと | State | 状態に入ってからの時間 | 理由 |
|---|---|---|---|---|
| 0 秒 | 罠が置かれた（`new Trap()`） | Off | 0 | |
| 1 秒 | `Tick(1)` | Off | 1 | Off には 2 秒とどまるので、まだ切り替わりません |
| 2 秒 | `Tick(1)` | Warning | 0 | Off に入ってから 2 秒たったので Warning に切り替わり、時間を 0 に戻します |
| 2.5 秒 | `Tick(0.5)` | Warning | 0.5 | |
| 3 秒 | `Tick(0.5)` | On | 0 | Warning に入ってから 1 秒たったので、On に切り替わります。IsDangerous が true になります |
| 4 秒 | `Tick(1)` | On | 1 | |
| 4.25 秒 | `Tick(0.25)` | On | 1.25 | |
| 4.5 秒 | `Tick(0.25)` | Off | 0 | On に入ってから 1.5 秒たったので、Off に戻ります |
| 9.5 秒 | `Tick(5)` | Warning | 0 | 5 秒たまっても、1回の Tick で切り替わるのは1回だけです。Off にとどまる 2 秒を超えた 3 秒ぶんは、持ち越しません |
| 14.5 秒 | `Tick(5)` | On | 0 | |
| 19.5 秒 | `Tick(5)` | Off | 0 | |
| 21 秒 | `Tick(1.5)` | Off | 1.5 | 端数を持ち越していないので、Off に入ってからの時間は 1.5 秒です。まだ切り替わりません |

Unity では、Tick にあたる Update が 1 秒に何十回も呼ばれるので、1回の deltaTime は 0.02 秒前後です。そのため、ふだんは1回の Tick で2つ以上の状態を飛び越えることはありません。表の 9.5 秒の行のように大きな deltaTime が来るのは、読み込みなどでゲームが一時的に止まったときです。そのような場合にも動きが決まっているように、「1回の Tick で切り替わるのは1回だけ」と決めています。

罠が2つある場合、それぞれの罠は別々に時間を数えます。罠A を Tick しても、罠B の State は変わりません。

書き始める前に、次の2点を書き出しておいてください。

1. 「状態に入ってからの時間」を覚えておくために、Trap にどんな型のフィールドが必要か
2. 「今の状態にとどまる時間」と「次の状態」は、どちらも今の状態によって決まります。これを書くのに、第3節のどの書き方が使えるか

### 演習8 で作るものが、ゲームの中でどう動くか

演習8の Guard は、見張りをしている警備兵の敵です。プレイヤーが近づくと気づいて追いかけ、すぐ近くまで来たら剣を構え、1 秒ためてから攻撃します。プレイヤーは、警備兵が剣を構えてから攻撃するまでの 1 秒の間に離れれば、攻撃をよけられます。

状態遷移表は次のとおりです。距離の 8 は GameRules.ChaseRange、1.5 は GameRules.AttackRange、1 秒は GameRules.AttackPrepTime です。

| 今の状態 | 起きたこと | 次の状態 | そのときにすること |
|---|---|---|---|
| Idle | Tick で、distance が 8 以下 | Chase | |
| Idle | 1 以上のダメージを受けて、Hp が残った | Chase | Hp を減らします。待機中に攻撃されたので、プレイヤーに気づきます |
| Chase | Tick で、distance が 1.5 以下 | Attack | 攻撃の準備時間を 0 から数え始めます |
| Chase | Tick で、distance が 8 より大きい | Idle | プレイヤーを見失いました |
| Attack | Tick で、distance が 1.5 より大きい | Chase | 攻撃の準備時間を 0 に戻します。準備していた攻撃は取りやめます |
| Attack | Tick で、distance が 1.5 以下 | Attack のまま | 準備時間に deltaTime を足します。1 秒以上になったら攻撃し（AttackCount を 1 増やし）、準備時間を 0 に戻します |
| Chase か Attack | 1 以上のダメージを受けて、Hp が残った | 変わりません | Hp を減らします |
| Idle か Chase か Attack | 1 以上のダメージを受けて、Hp が 0 になった | Dead | Hp を減らします。Hp は 0 より下にしません |
| どの状態でも | 0 以下のダメージを受けた | 変わりません | 何もしません |
| Dead | 何が起きても | Dead のまま | 何もしません |

時間順に並べると、次のようになります。

| 時間 | 起きたこと | State | Hp | AttackCount | 攻撃の準備時間 | 理由 |
|---|---|---|---|---|---|---|
| 0 秒 | 警備兵が出現した（`new Guard()`） | Idle | 30 | 0 | 0 | |
| 0.5 秒 | `Tick(0.5, 10)` | Idle | 30 | 0 | 0 | 10 は 8 より大きいので、まだ気づきません |
| 1 秒 | `Tick(0.5, 8)` | Chase | 30 | 0 | 0 | 8 は「8 以下」に入るので、気づいて追いかけ始めます |
| 1.5 秒 | `Tick(0.5, 5)` | Chase | 30 | 0 | 0 | 1.5 より遠く、8 以下なので、追いかけ続けます |
| 2 秒 | `Tick(0.5, 1.5)` | Attack | 30 | 0 | 0 | 1.5 は「1.5 以下」に入るので、剣を構えます。Attack に切り替わった Tick では、準備時間を数えません |
| 2.5 秒 | `Tick(0.5, 1)` | Attack | 30 | 0 | 0.5 | |
| 3 秒 | `Tick(0.5, 1)` | Attack | 30 | 1 | 0 | 準備時間が 1 秒になったので攻撃し、準備時間を 0 に戻します |
| 3.75 秒 | `Tick(0.75, 1)` | Attack | 30 | 1 | 0.75 | 次の攻撃の準備をしています |
| 4.25 秒 | `Tick(0.5, 2)` | Chase | 30 | 1 | 0 | プレイヤーが離れたので、攻撃を取りやめて追いかけます。準備していた 0.75 秒は消えます |
| 4.75 秒 | `Tick(0.5, 1)` | Attack | 30 | 1 | 0 | |
| 5.25 秒 | `Tick(0.5, 1)` | Attack | 30 | 1 | 0.5 | 準備時間は 0 から数え直しなので、まだ攻撃しません。4.25 秒の行で準備時間を 0 に戻していないと、0.75 + 0.5 = 1.25 秒になって攻撃してしまいます |
| 5.75 秒 | `Tick(0.5, 1)` | Attack | 30 | 2 | 0 | |
| 6.25 秒 | `Tick(0.5, 20)` | Chase | 30 | 2 | 0 | プレイヤーが一気に遠くへ離れました。1回の Tick で切り替わるのは1回だけなので、Attack から Idle には直接切り替わりません |
| 6.75 秒 | `Tick(0.5, 20)` | Idle | 30 | 2 | 0 | Chase で 8 より遠いので、見失いました |
| 7 秒 | `TakeDamage(0)` | Idle | 30 | 2 | 0 | 何も起きません |
| 7 秒 | `TakeDamage(-3)` | Idle | 30 | 2 | 0 | 何も起きません。Hp が 33 に増えてもいけません |
| 7 秒 | `TakeDamage(5)` | Chase | 25 | 2 | 0 | 待機中に攻撃されたので、気づいて追いかけ始めます |
| 8 秒 | `TakeDamage(100)` | Dead | 0 | 2 | 0 | Hp は 0 より下になりません。Hp が 0 になったので倒れます |
| 9 秒 | `Tick(1, 1)` | Dead | 0 | 2 | 0 | 倒れた警備兵は、プレイヤーがすぐ近くにいても攻撃しません |

Guard は第6章の IDamageable を実装しているので、第6章の演習7の HitAll のような範囲攻撃でも、敵や木箱と同じようにダメージを与えられます。

書き始める前に、次の4点を書き出しておいてください。

1. 攻撃の準備時間を覚えておくために、Guard にどんな型のフィールドが必要か
2. Tick の中で、今の State ごとに処理を分けるには、何を使うか。if を上から順に並べて `if (State == EnemyState.Idle && ...)` `if (State == EnemyState.Chase && ...)` と書くと、Idle から Chase に切り替えた直後に、同じ Tick の中で Chase の if も調べられてしまいます。「1回の Tick で切り替わるのは1回だけ」を守れる書き方を考えてください
3. TakeDamage で、「何もしない場合」「Hp を減らす」「Dead にする」「Idle なら Chase にする」を、どの順番で書けばよいか。上の表の 7 秒と 8 秒の行で確かめてください
4. 距離と時間の数値は、1.5 や 8 を直接書かずに、GameRules の定数を使うこと

詰まったときは、次の順に試してください。

1. ❌ の行に表示される「あなたの答え」と「正解」を見比べて、どの値がずれているかを確認します。演習6〜8 では、上の時間順の表のどの行と食い違っているかを探します
2. 自分のコードに表の値を入れて、State と各フィールドの値がどう変わるかを1行ずつ紙に書き出します
3. それでも分からなければ、Claude Code で `/hint ch07 演習○` と入力します

---

## 8. よくあるエラー

| エラー | 意味 | よくある原因 |
|---|---|---|
| CS0266 | 型を暗黙的に変換できない | `EnemyState s = 2;` や `int n = state;` のように、enum と int の間でキャストを書かずに代入した。`(EnemyState)2` や `(int)state` と書きます |
| CS0019 | その演算子を、この型の組み合わせには使えない | `state == 1` のように、enum と int を直接比べた。`state == EnemyState.Chase` と書きます |
| CS0117 | その型に、そのメンバーがない | `EnemyState.Chace` のように、メンバーの名前を書き間違えた |
| CS0103 | その名前が見つからない | `case Idle:` のように、型の名前を付けずにメンバーの名前だけを書いた。`case EnemyState.Idle:` と書きます |
| CS0163 | case の処理が次の case に続いている | case の最後に `break;` を書き忘れた（第2章） |
| CS8509（警告） | switch 式で、どのパターンにも当たらない enum のメンバーがある | enum にメンバーを足したのに、switch 式にパターンを足していない（第3節） |
| CS8524（警告） | switch 式で、どのメンバーにも当たらない値のパターンがない | メンバーはすべて書いたが、`_ =>` を書いていない（第3節） |
| SwitchExpressionException（実行時） | switch 式で、どのパターンにも当たらない値が来た | CS8509 か CS8524 の警告が出ていた switch 式に、パターンのない値が渡された |
| KeyNotFoundException（実行時） | Dictionary に登録されていないキーを読んだ | `counts[state]++` を、state のキーが登録されているかを確かめずに実行した（第3章） |

コンパイルエラーは出ないのに結果がおかしいときは、次の原因がよくあります。

- 状態を切り替えたときに、「状態に入ってからの時間」を 0 に戻していない。そのため、次の状態がすぐに終わる（第4節）
- switch 文に、新しく足した enum のメンバーの case がない。switch 文では警告が出ないので、その状態のときに何も起きない（第3節）
- 状態を bool を並べて持っていて、切り替えるときにほかの bool を false にし忘れている。そのため、ありえない組み合わせになる（第4節）
- if を上から順に並べて状態を切り替えていて、1回の Update や Tick の中で、状態が2回以上切り替わっている
- Unity で、Inspector で設定する enum の途中にメンバーを足した。そのため、保存済みの番号の意味がずれる（第6節）
- enum のフィールドに何も代入しておらず、番号 0 のメンバーが初期状態になっている。それが望む初期状態と違う（第1節）

---

## 9. 確認クイズ

演習が全部 ✅ になったら、コードを実行せずに頭の中で答えを出してから、答えを開いてください。

**Q1.** AI が、敵の行動を次のように bool で書きました。Update は毎フレーム呼ばれ、distance はプレイヤーまでの距離です。プレイヤーが距離 1 まで近づき、次に距離 5 まで下がり、最後に距離 20 まで離れたとします。それぞれのフレームが終わった時点で、isChasing と isAttacking はどうなっていますか。また、距離 20 まで離れたとき、ゲームの画面では何が起きますか。

```csharp
bool isChasing;
bool isAttacking;

void Update()
{
    float distance = /* プレイヤーまでの距離 */;

    if (distance <= 8f)
    {
        isChasing = true;
    }
    if (distance <= 1.5f)
    {
        isAttacking = true;
        isChasing = false;
    }
    if (distance > 8f)
    {
        isChasing = false;
    }
}
```

<details><summary>答え</summary>

| distance | isChasing | isAttacking | 理由 |
|---|---|---|---|
| 1 | false | true | 1つ目の if で isChasing が true になりますが、2つ目の if で isAttacking が true、isChasing が false になります |
| 5 | true | true | 1つ目の if で isChasing が true になります。2つ目の if には当てはまらないので、isAttacking は前のフレームの true のままです |
| 20 | false | true | 3つ目の if で isChasing は false になりますが、isAttacking を false にする行がどこにもないので、true のままです |

距離 20 まで離れても isAttacking が true のままなので、攻撃の処理が `if (isAttacking)` で動いていれば、敵は遠く離れたプレイヤーに向かって攻撃を続けます。距離 5 のフレームでは、追跡と攻撃の両方が true という、ありえない組み合わせにもなっています。

状態を `EnemyState state;` の1つで持ち、`state = EnemyState.Chase;` のように代入する形に直せば、Chase を代入した時点で Attack ではなくなるので、この不具合は起きません（第4節）。

</details>

**Q2.**（Unity）最初、EnemyState は `{ Idle, Chase, Attack, Dead }` でした。シーンには、Inspector で startState を Idle に設定した敵A と、Attack に設定した敵B が置いてあります。また、別のスクリプトに `EnemyState state;`（`[SerializeField]` なし、何も代入していない）というフィールドがあります。AI が「気絶を最初に書いたほうが分かりやすい」と言って、次のように変えました。

```csharp
public enum EnemyState { Stunned, Idle, Chase, Attack, Dead }
```

ゲームを始めると、敵A の startState、敵B の startState、`EnemyState state;` の値は、それぞれ何になりますか。どう直せばよいですか。

<details><summary>答え</summary>

| 値 | 変更前 | 変更後 | 理由 |
|---|---|---|---|
| 敵A の startState | Idle（番号 0） | Stunned | シーンには番号 0 として保存されています。番号 0 は、今は Stunned です（第6節） |
| 敵B の startState | Attack（番号 2） | Chase | シーンには番号 2 として保存されています。番号 2 は、今は Chase です |
| `EnemyState state;` | Idle | Stunned | 何も代入していないフィールドは、番号 0 の値になります（第1節）。番号 0 が Stunned になったので、ゲームを始めた直後から気絶しています |

Stunned は最後に足します。`{ Idle, Chase, Attack, Dead, Stunned }` にすれば、すでにあるメンバーの番号は変わらず、番号 0 の Idle が既定値のままになります。番号に意味を持たせたい場合は、`Idle = 0, Chase = 1, ...` のように番号を明示しておくと、並び順を変えても番号が変わりません。

</details>

**Q3.**（第6章の復習）最後に何が表示されますか。EnemyState は Types.cs のものです。

```csharp
public class StateEnemy
{
    public EnemyState State { get; protected set; }

    public virtual string Label()
    {
        return State.ToString();
    }
}

public class Ninja : StateEnemy
{
    public string Label()
    {
        return "？？？";   // 正体を隠す
    }
}

StateEnemy a = new Ninja();
Ninja b = new Ninja();
Console.WriteLine($"{a.Label()} {b.Label()}");
```

<details><summary>答え</summary>

`Idle ？？？` と表示されます。

- State には何も代入していないので、番号 0 の Idle です（第1節）。`State.ToString()` は `"Idle"` を返します
- Ninja の Label には override が付いていないので、StateEnemy の Label を隠ぺいする、別のメソッドになっています（ビルドすると警告 CS0114 が出ます）。隠ぺいされたメソッドは、変数の型で選ばれます（第6章 第3節）
- a の変数の型は StateEnemy なので、StateEnemy の Label が実行され、`"Idle"` になります
- b の変数の型は Ninja なので、Ninja の Label が実行され、`"？？？"` になります

`List<StateEnemy>` に入れて全員の Label を表示すると、忍者も正体が表示されてしまいます。意図どおりにするには、Ninja の Label を `public override string Label()` にします。

</details>

**Q4.** EnemyState に、最後のメンバーとして Stunned を足しました。次の3つのコードのうち、ビルドしたときに新しく警告が出るのはどれですか。警告が出ないものは、Stunned のときにどう動きますか。

```csharp
// (A)
switch (state)
{
    case EnemyState.Idle: Wander(); break;
    case EnemyState.Chase: MoveToPlayer(); break;
    case EnemyState.Attack: Swing(); break;
    case EnemyState.Dead: break;
}

// (B)
float speed = state switch
{
    EnemyState.Chase => 3.5f,
    EnemyState.Attack => 0.5f,
    _ => 0f,
};

// (C)
string icon = state switch
{
    EnemyState.Idle => "…",
    EnemyState.Chase => "！",
    EnemyState.Attack => "⚔",
    EnemyState.Dead => "×",
    _ => "?",
};
```

<details><summary>答え</summary>

3つとも、新しい警告は出ません。

- (A) は switch 文です。switch 文は、どの case にも当たらない値があっても警告を出しません。Stunned のときは何も実行されません。気絶中に何もしないのが仕様どおりならこのままでよいですが、そうでなければ case を足します
- (B) は、Stunned が `_` に当たるので、速さは 0f になります。気絶中は動かないので、この結果は正しいです
- (C) も、Stunned が `_` に当たるので、アイコンは "?" になります。気絶中は "?" ではなく、たとえば "＠" のような専用のアイコンを出したいはずなので、パターンを足す必要があります

もし (C) に `_ =>` の行がなければ、Stunned を足す前は CS8524、足したあとは CS8509 が出て、パターンの足し忘れに気づけました。`_ =>` を書くと警告がすべて消えるので、enum にメンバーを足したときは、その enum を使っている switch を自分で探して、`_` の結果がそのメンバーにとっても正しいかを確かめる必要があります。

</details>

**Q5.** AI が、トゲの罠を次のように書きました。Off は 3 秒、Warning は 1 秒、On は 2.5 秒続く仕様です。実際にゲームを動かすと、On は何秒続きますか。また、どう直せばよいですか。

```csharp
void Update()
{
    timer += Time.deltaTime;

    switch (state)
    {
        case TrapState.Off:
            if (timer >= 3f)
            {
                state = TrapState.Warning;
                timer = 0f;
            }
            break;
        case TrapState.Warning:
            if (timer >= 1f)
            {
                state = TrapState.On;
            }
            break;
        case TrapState.On:
            if (timer >= 2.5f)
            {
                state = TrapState.Off;
                timer = 0f;
            }
            break;
    }
}
```

<details><summary>答え</summary>

On は約 1.5 秒しか続きません。

Warning から On に切り替えるところで、`timer = 0f;` を書き忘れています。そのため、On に入った時点で timer は 1 秒（Warning の間に数えた時間）のままです。On の条件は `timer >= 2.5f` なので、On に入ってから 2.5 - 1 = 1.5 秒で Off に戻ります。プレイヤーから見ると、トゲが出ている時間が仕様より 1 秒短くなります。

その場で `timer = 0f;` を足しても直りますが、第4節のように ChangeState を作り、状態を切り替えるときは必ずそこを通すようにすると、同じ書き忘れが起きなくなります。

```csharp
void ChangeState(TrapState next)
{
    state = next;
    timer = 0f;
}
```

</details>

---

## まとめ

- enum は、決まった数の名前付き定数（メンバー）のどれかを値として持つ型です。メンバーは `EnemyState.Chase` のように、型の名前を付けて使います。名前を書き間違えるとコンパイルエラーになります
- メンバーは内部では整数で、番号を書かなければ上から 0、1、2、… になります。enum のフィールドに何も代入しなければ、番号 0 の値になるので、1つ目のメンバーを初期状態にしておくと設定漏れが起きにくくなります
- enum と int の変換には、`(int)state` や `(EnemyState)2` のキャストが必要です。キャストでは、どのメンバーにも当たらない番号もそのまま入ります。ToString はメンバーの名前を返し、どのメンバーにも当たらない値では番号を返します
- enum の値ごとに処理を分けるには switch 文を、値を選ぶには switch 式を使います。switch 式では、パターンの足りない enum のメンバーがあると CS8509、どのメンバーにも当たらない値のパターンがないと CS8524 の警告が出ます。switch 文では警告が出ません
- 同時に1つしか成り立たない状態は、bool を並べずに enum のフィールド1つで持ちます。状態遷移表を書いてからコードにし、状態を切り替える処理は ChangeState のようなメソッド1つにまとめて、「状態に入ってからの時間」を 0 に戻すなどの処理をそこに書きます
- Unity では、enum のフィールドは Inspector でドロップダウンになり、番号で保存されます。途中にメンバーを足すと保存済みの値の意味がずれるので、メンバーは最後に足すか、番号を明示します

次の第8章では、**デリゲート・イベント・ラムダ** を扱います。この章の演習8で警備兵が倒れたとき、ゲームではスコアを加算したり、画面の敵の数の表示を減らしたり、効果音を鳴らしたりします。これらを全部 Guard の ChangeState の中に書くと、Guard がスコアや画面表示のクラスまで知っている必要があり、Guard を別のゲームで使い回せなくなります。第8章では、Guard は「状態が Dead に変わった」ことを知らせるだけにして、知らせを受けたい側がそれぞれの処理を登録する仕組み（イベント）を学びます。
