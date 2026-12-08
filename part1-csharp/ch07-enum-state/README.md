# 第7章 enum と状態の管理

## 目次

- [この章のゴール](#この章のゴール)
- [0. C との違い](#0-c-との違い)
- [1. enum の宣言と基本](#1-enum-の宣言と基本)
  - [enum の宣言](#enum-の宣言)
  - [enum の値の使用と比較](#enum-の値の使用と比較)
  - [メンバーの整数値と基底型](#メンバーの整数値と基底型)
  - [enum の既定値](#enum-の既定値)
- [2. enum と整数・文字列の変換](#2-enum-と整数文字列の変換)
  - [キャストによる int との変換](#キャストによる-int-との変換)
  - [未定義の整数値をキャストした場合の挙動](#未定義の整数値をキャストした場合の挙動)
  - [ToString による文字列化](#tostring-による文字列化)
  - [大小比較の仕組みと使いどころ](#大小比較の仕組みと使いどころ)
- [3. enum と switch](#3-enum-と-switch)
  - [switch 文による状態ごとの分岐](#switch-文による状態ごとの分岐)
  - [switch 式による状態ごとの値の選択](#switch-式による状態ごとの値の選択)
  - [switch 式の網羅性の警告（CS8509・CS8524）](#switch-式の網羅性の警告cs8509cs8524)
- [4. enum による状態管理](#4-enum-による状態管理)
  - [複数の bool で状態を持つ場合の問題](#複数の-bool-で状態を持つ場合の問題)
  - [状態遷移表による仕様の整理](#状態遷移表による仕様の整理)
  - [状態遷移処理の一元化](#状態遷移処理の一元化)
  - [状態ごとの経過時間の管理](#状態ごとの経過時間の管理)
- [5. [Flags] 属性によるビットフラグの表現](#5-flags-属性によるビットフラグの表現)
- [6. Unity ではこう見える](#6-unity-ではこう見える)
  - [Inspector での enum の表示](#inspector-での-enum-の表示)
  - [シーン・Prefab への保存形式とメンバー追加時の注意点](#シーンprefab-への保存形式とメンバー追加時の注意点)
  - [Update メソッド内での状態分岐](#update-メソッド内での状態分岐)
  - [Animator への状態の受け渡し](#animator-への状態の受け渡し)
  - [Unity API で使われる enum](#unity-api-で使われる-enum)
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

この章を終えると、次のことができるようになります。

- `enum EnemyState { Idle, Chase, Attack, Dead }` のような列挙型を宣言し、`EnemyState.Chase` のようにメンバーを使えます
- `enum` と `int` をキャストで変換したときの挙動を説明でき、未定義の整数値が入りうる点に注意できます
- `switch` 文と `switch` 式で `enum` の値ごとに処理や値を分けられ、`switch` 式の警告 CS8509・CS8524 の意味を説明できます
- 敵やドアの現在の状態を `enum` のフィールドで持ち、状態遷移表をもとに条件に応じて次の状態へ切り替えるコードを書けます
- Unity の Inspector で `enum` のフィールドがどのように表示・保存されるかを理解し、メンバーの追加位置によって起きる不具合を防げます

ゲームの敵は、プレイヤーに気づく前はその場で待機し、気づいたら追いかけ、近づいたら攻撃し、HP が 0 になったら倒れます。このように、ある時点で必ず決められた候補のどれか1つを取り、条件に応じて別の候補へ切り替わる値を、この章では **状態** と呼びます。ドアの「閉まっている・開いている・鍵がかかっている」や、ゲーム全体の「タイトル画面・プレイ中・ポーズ中・ゲームオーバー」も状態にあたります。

第6章の演習9では、トロールが「ためた時間」をフィールドに保持し、`Tick` のたびにその値を進めました。この章では同じ考え方を使い、「今どの状態にいるか」をフィールドに保持して行動を切り替えます。そのために用いる型が `enum` です。状態自体は `int` や `string`、あるいは複数の `bool` でも表現できますが、`enum` を使うことで仕様上ありえない組み合わせを防ぎ、名前の書き間違いもコンパイラに検出させられます（詳細は第4節で扱います）。

---

## 0. C との違い

C 言語にも `enum` があります。

```c
// C
enum EnemyState { ENEMY_IDLE, ENEMY_CHASE, ENEMY_ATTACK, ENEMY_DEAD };

enum EnemyState s = ENEMY_CHASE;
int n = s;      // そのまま int として使える
s = 7;          // どの名前にも当たらない値も、そのまま入る
```

C の `enum` では、メンバーの名前が外側のスコープ（ファイル全体など）にそのまま公開されます。別の `enum` にも `IDLE` という名前があると衝突するため、`ENEMY_IDLE` のように接頭辞を付けて区別するのが通例です。また、C の `enum` は整数型とほぼ同一視され、`int` との間でキャストなしに代入できます。

C# の `enum` は宣言の見た目が C に似ていますが、型としての扱いに次の違いがあります。

| 項目 | C | C# |
|---|---|---|
| メンバー名の参照方法 | `ENEMY_IDLE` のように名前だけで参照します。衝突を避けるために接頭辞を付けます | `EnemyState.Idle` のように必ず型名を付けて参照します。別の `enum` に `Idle` があっても衝突しないため、接頭辞は付けません |
| `int` との変換 | 代入するだけで暗黙に変換されます | `(int)state` や `(EnemyState)2` のように明示的なキャストが必要です。キャストなしで代入すると CS0266 エラーになります |
| メンバー名の文字列化 | 名前文字列の配列を自分で用意します | `state.ToString()` で `"Chase"` のようなメンバー名を取得できます |
| 内部で使う整数型 | 処理系が決めます（多くは `int` です） | 省略時は `int` です。`enum EnemyState : byte` のように整数型を指定できます |
| 未定義の整数値 | 代入すればそのまま入ります | キャストすればそのまま入ります（第2節）。C と同じく、代入時の範囲検査は行われません |

整数に名前を付けて扱う点では C# も C と共通していますが、C# の `enum` は `int` とは別の型として区別されます。そのため、敵の状態を入れる変数にダメージや HP のような `int` を誤って代入しても、コンパイルエラーとして事前に気づけます。

---

## 1. enum の宣言と基本

**列挙型**（enumeration type）は、あらかじめ定義した名前付き整数定数の集合を表す値型です。C# のキーワードから `enum` と呼ばれます。定義する定数の1つ1つを列挙型の **メンバー** と呼びます。

### enum の宣言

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
| `public enum EnemyState` | `EnemyState` という名前の列挙型を宣言します。クラスと同じく、型名は大文字で始めます。通常は一度に1つの値を表すため単数形にします |
| `Idle,` | 1つ目のメンバーです。値を省略しているため `0` が割り当てられます |
| `Chase,` | 2つ目のメンバーです。直前のメンバーの値に `1` を足した `1` になります |
| `Attack,` と `Dead,` | 同じ規則でそれぞれ `2` と `3` になります。末尾の `,` は省略できますが、書いておくと後からメンバーを足すときに直前の行を編集せずに済みます |

`enum` はクラスの外（名前空間やファイルの最上位）にも、クラスの中にも宣言できます。この章の `Types.cs` のようにクラスの外へ宣言すれば、他のクラスからも `EnemyState` という名前で直接参照できます。クラスの中に宣言した場合は、`Enemy.State` のように外側のクラス名を付けて参照します。

### enum の値の使用と比較

```csharp
EnemyState state = EnemyState.Idle;

if (state == EnemyState.Idle)
{
    state = EnemyState.Chase;
}
```

| 行 | 意味 |
|---|---|
| `EnemyState state = EnemyState.Idle;` | `EnemyState` 型の変数 `state` を宣言し、`Idle` で初期化します。メンバーは `型名.メンバー名` の形で指定します |
| `if (state == EnemyState.Idle)` | `==` 演算子で `state` が `Idle` と等しいかを比較します |
| `state = EnemyState.Chase;` | `state` に `Chase` を代入して状態を切り替えます |

`EnemyState.Chace` のようにメンバー名を書き間違えると、コンパイル時に CS0117 エラーが発生します。状態を `"Chase"` のような `string` で保持していた場合、`state == "Chace"` と書き間違えてもコンパイルは通り、条件が一度も `true` にならない不具合として潜伏します。名前の綴りミスをコンパイラが検出できる点は、`enum` を使う大きな利点です。

また、`enum` は第5章で学んだ **値型** です。変数同士の代入やメソッドへの引数渡しでは値そのものがコピーされ、`null` を代入することはできません。

### メンバーの整数値と基底型

`enum` の各メンバーは、内部では整数値として保持されます。この内部の整数型を列挙型の **基底型**（基になる型、underlying type）と呼びます。指定を省略した場合の基底型は `int` ですが、`enum EnemyState : byte` のように `char` を除く整数数値型（`byte`・`sbyte`・`short`・`ushort`・`int`・`uint`・`long`・`ulong`）を明示的に指定できます。

各メンバーに割り当てる整数値は、宣言時に明示することも可能です。`Types.cs` の `ItemRarity` では次のように番号を指定しています。

```csharp
public enum ItemRarity
{
    Common = 1,
    Rare = 2,
    Epic = 3,
}
```

整数値を明示するのは、その数値自体が外部データと結びついている場合です。たとえばセーブデータにレア度を整数で保存する場合、番号を固定しておけば後からメンバーの並び順を変更しても保存済みデータの意味がずれません。Unity の Inspector で設定した `enum` の値でも同じ問題が生じるため、番号の扱いには注意が必要です（第6節）。

なお、番号を明示したメンバーと省略したメンバーを混在させることもできます。その場合、省略したメンバーには直前のメンバーの整数値に `1` を足した値が割り当てられます。

### enum の既定値

第4章で確認したとおり、フィールドに初期値を代入しない場合、`int` は `0`、`bool` は `false` という既定値になります。すべての値型の既定値は内部のビット表現がすべて `0` の値であるため、`enum` 型のフィールドも何も代入しなければ **基底型の `0` に対応する値** になります。

| `enum` | 整数値 `0` のメンバー | 何も代入しなかったフィールドの値 |
|---|---|---|
| `EnemyState`（番号を省略） | `Idle`（1つ目のメンバー） | `Idle` になります |
| `DoorState`（`Types.cs`。1つ目は `Closed`） | `Closed` | `Closed` になります |
| `ItemRarity`（番号を `1` から指定） | 該当メンバーなし | 整数値 `0` となり、どのメンバーにも対応しません |

最後の行のように `0` に対応するメンバーが存在しない列挙型では、未初期化のフィールドが未定義の値になってしまいます。そのため .NET の設計ガイドラインでも、列挙型には整数値 `0` のメンバーを用意し、既定の状態を表す名前（`None` など）を付けることが推奨されています。

ゲーム開発では、最初のメンバー（整数値 `0`）を「インスタンス生成直後やゲーム開始直後に取りたい初期状態」にしておくと、初期化漏れによる不具合を防げます。`EnemyState` の先頭が `Idle` なのはこのためです。反対に、先頭のメンバーが望む初期状態と異なる場合は、コンストラクタで明示的に初期状態を代入する必要があります（演習6の `Door` がこれにあたります）。

> **練習問題（第1節）**: `Practice.cs` の **練習1（`enum` の宣言・比較・整数値・既定値 `0`）** を解いてください。次のコマンドで第1節の練習問題だけを採点できます。
>
> ```bash
> dotnet run -- p1
> ```

---

## 2. enum と整数・文字列の変換

### キャストによる int との変換

`enum` と `int`（基底型）の間で変換するには、明示的なキャストが必要です。第1章で `int` を `float` へ変換したときの `(float)` と同じ構文を使います。

```csharp
EnemyState state = EnemyState.Attack;
int n = (int)state;                  // 2
EnemyState s2 = (EnemyState)1;       // Chase
```

| 行 | 意味 |
|---|---|
| `int n = (int)state;` | `state` の内部の整数値を取り出します。`Attack` は3つ目のメンバーなので `2` になります |
| `EnemyState s2 = (EnemyState)1;` | 整数値 `1` を `EnemyState` 型へ変換します。`1` に対応するメンバーは `Chase` です |

キャストを省略して `int n = state;` や `EnemyState s2 = 1;` と書くと CS0266 エラーになります。また、`state == 1` のように `enum` と `int` を直接比較した場合も CS0019 エラーになります。

ゲームでは、向きや順番を数値計算で回したいときにキャストを使います。演習3では、向きの整数値に `1` を足して次の向きを求めます。

### 未定義の整数値をキャストした場合の挙動

整数から `enum` へのキャストには注意点があります。どのメンバーにも対応しない整数値をキャストしても、コンパイルエラーにも実行時エラーにもならず、そのまま変数に入ります。

```csharp
EnemyState s = (EnemyState)99;    // コンパイルエラーにも、実行時のエラーにもならない
```

エラーにならない理由は、実行時の `enum` の実体が基底型（既定では `int`）の整数値そのものであり、C# のキャストがそのビット表現を列挙型として再解釈するだけで、定義済みメンバーに一致するかを検査しないからです。この仕組みのおかげで、第5節で扱う `[Flags]` のように複数メンバーを合成した整数値も同じ列挙型の値として表現できます。

一方で、セーブデータやネットワーク通信など外部から受け取った整数値を `enum` へ変換するときは、想定外の数値が混入する可能性を考慮しなければなりません。ある数値がメンバーとして定義されているかどうかは、`Enum.IsDefined(typeof(EnemyState), n)` で確かめられます。この呼び出し方は、コードの中で見かけたときに意味が読めれば十分です。

### ToString による文字列化

`enum` の値に対して `ToString()` を呼ぶと、そのメンバーの名前が文字列として返ります。`$"{state}"` のように文字列補間へ渡した場合も内部で `ToString()` が呼ばれます。

| コード | 結果 |
|---|---|
| `EnemyState.Chase.ToString()` | `"Chase"` を返します |
| `$"状態: {EnemyState.Dead}"` | `"状態: Dead"` を返します |
| `((EnemyState)99).ToString()` | `"99"` を返します。対応するメンバーがないため、整数値がそのまま文字列になります |

`ToString()` が返すのはソースコード上の識別子名そのものです。ログ出力やデバッグ表示にはそのまま使えますが、画面上でプレイヤーに見せる日本語ラベル（「追跡中」など）が必要な場合は、第3節の `switch` を使って値ごとの表示文字列へ変換します（演習2）。

### 大小比較の仕組みと使いどころ

同じ型の `enum` 値同士は `<` や `>=` といった関係演算子で比較できます。このとき比較されるのは、メンバーに割り当てられた基底型の整数値です。

```csharp
bool b = EnemyState.Idle < EnemyState.Dead;   // true（0 < 3）
```

大小比較を使うべきなのは、メンバーの並び順そのものに明確な順序の意味がある列挙型に限られます。`ItemRarity` のように「数値が大きいほどレア度が高い」と定めた型であれば、「Rare 以上のアイテムだけ光らせる」という条件を `item.Rarity >= ItemRarity.Rare` と自然に表現できます。

対照的に、`EnemyState` のような行動状態の並び順には大小の意味がありません。`state > EnemyState.Chase` のような比較を書くと意図が読み取りにくくなるうえ、後からメンバーの順序を変更しただけで判定結果が変わってしまいます。

> **練習問題（第2節）**: `Practice.cs` の **練習2（キャスト・`Enum.IsDefined`・`ToString`・大小比較）** を解いてください。次のコマンドで第2節の練習問題だけを採点できます。
>
> ```bash
> dotnet run -- p2
> ```

---

## 3. enum と switch

### switch 文による状態ごとの分岐

第2章で学んだ `switch` 文は、`enum` の値ごとに処理を振り分ける場面で頻繁に使います。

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
| `switch (state)` | `state` の値に応じて実行する `case` を選びます |
| `case EnemyState.Idle:` | `state` が `Idle` のときの分岐です。`case` ラベルにも型名 `EnemyState.` が必要で、`case Idle:` と書くと CS0103 エラーになります |
| `break;` | 第2章と同じく、各 `case` の終端を示します |
| `case EnemyState.Dead:` と `break;` | 倒れている状態では何もしません。あえて空の `case` を書いておくと、書き忘れではなく「何もしない仕様である」と読み手に伝わります |

`switch` 文では、どの `case` にも一致しない値が渡されてもエラーや警告は出ず、何も実行せずに `switch` を抜けます。したがって、`EnemyState` に後から `Stunned`（気絶）を追加した際に `case` を足し忘れても、コンパイラは教えてくれません。想定外の値や未対応の状態をまとめて処理したい場合は、`default:` を用意します。

### switch 式による状態ごとの値の選択

第2章では `switch` 式を「読めれば十分」としましたが、この章からは自分で書いても構いません。`enum` の値ごとに1つの値を選んで返す処理は、`switch` 式を使うと簡潔に書けます。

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
| `state switch` | `state` の値に応じて結果の値を選びます |
| `EnemyState.Idle => 0f,` | 定数パターン（第2章）です。`state` が `Idle` なら `0f` を返します |
| `EnemyState.Attack => 0.5f,` | 攻撃中はゆっくり前進する速さとして `0.5f` を返します |
| `_ => 0f,` | 破棄パターン（第2章）です。上のどれにも一致しない `Dead` や未定義の整数値に対して `0f` を返します |

C# 9 からは、`EnemyState.Attack or EnemyState.Dead => 0f,` のように `or` パターンで複数の値を1行にまとめられます。「どちらかに一致すればこの値を返す」という指定です。

### switch 式の網羅性の警告（CS8509・CS8524）

`switch` 式は、式として必ず何らかの値を返さなければなりません。そのため、入力として取りうる値の中にどのパターンにも一致しないものが残っていると、コンパイラは警告を出します。入力のすべての値がいずれかのパターンに一致している状態を、**網羅的**（exhaustive）であると言います。

```csharp
float speed = state switch
{
    EnemyState.Idle => 0f,
    EnemyState.Chase => 3.5f,
};
```

| 警告 | 発生する条件 | 上の例での挙動 |
|---|---|---|
| CS8509 | 定義されている `enum` メンバーの中に、どのパターンにも一致しないものが残っています | `Attack` と `Dead` のパターンがないため、この警告が出ます |
| CS8524 | 定義されているメンバーはすべて網羅していますが、未定義の整数値（`(EnemyState)99` など）を受けるパターンがありません | `Attack` と `Dead` を書き足すと CS8509 は消え、代わりにこの警告が出ます |

どちらも警告であるためビルド自体は通りますが、実行時にどのパターンにも一致しない値が渡されると `SwitchExpressionException` 例外が発生します。末尾に `_ =>` を追加すれば、未定義の整数値も含めて網羅的になるため警告は消えます。

なお、CS8509 は列挙型に新しいメンバーを追加したときの変更漏れ検知に役立ちます。`EnemyState` に `Stunned` を追加した際、`_ =>` を書いていない `switch` 式では CS8509 が出るため、対応が必要な箇所をコンパイラが教えてくれます。反対に `_ =>` を書いている `switch` 式では `Stunned` も `_` に吸収されて警告が出ないため、メンバー追加時には `_` の結果が新しい状態にとっても適切かどうかを自分で確認する必要があります。

> **練習問題（第3節）**: `Practice.cs` の **練習3（`switch` 文と `switch` 式による `enum` の分岐）** を解いてください。次のコマンドで第3節の練習問題だけを採点できます。
>
> ```bash
> dotnet run -- p3
> ```

---

## 4. enum による状態管理

### 複数の bool で状態を持つ場合の問題

敵の行動（待機・追跡・攻撃・撃破）を複数の `bool` フィールドで表現しようとすると、次のような定義になりがちです。

```csharp
bool isChasing;
bool isAttacking;
bool isDead;
```

3つの `bool` の組み合わせは 2 × 2 × 2 = 8 通りあります。しかし、ゲーム仕様として有効なのは「すべて `false`（待機中）」「`isChasing` のみ `true`」「`isAttacking` のみ `true`」「`isDead` のみ `true`」の4通りだけです。残りの4通り、たとえば `isAttacking` と `isDead` が同時に `true` になる組み合わせは仕様上ありえない状態です。

にもかかわらず、コードの書き方によってはそのありえない組み合わせが実際に発生します。

```csharp
void Die()
{
    isDead = true;
    // isAttacking = false; を書き忘れた
}
```

攻撃中にこの `Die` を呼ぶと、`isDead` と `isAttacking` が両方 `true` になります。攻撃処理が `if (isAttacking)` だけを見ていた場合、倒れたはずの敵が攻撃を続けてしまいます。複数の `bool` で排他的な状態を持つと、状態を変更するすべての箇所で他の `bool` を漏れなく `false` に戻さなければならず、状態が増えるたびに確認箇所が膨らみます。

この構造的な問題は、状態を1つの `enum` フィールドで持つことで解消できます。

```csharp
EnemyState state;

void Die()
{
    state = EnemyState.Dead;
}
```

`state` には `Idle`・`Chase`・`Attack`・`Dead` のうち1つの値しか入りません。`Dead` を代入した時点で自動的に `Attack` ではなくなるため、複数の状態が同時に成り立つ余地がなくなります。このように、同時に1つしか成り立たない排他的な状態は、1つの `enum` フィールドで管理するのが基本です。

一方で、同時に成り立ちうる独立した属性は別のフィールドに分けます。たとえば「毒を受けている」という状態は待機中でも追跡中でも起こりうるため、`EnemyState` に混ぜず `bool isPoisoned` のように独立して持ちます。もし `ChasePoisoned` のような組み合わせメンバーを `enum` に足したくなったら、同時に成り立つ別の軸を1つの `enum` に押し込めていないかを見直してください。

### 状態遷移表による仕様の整理

ある状態から別の状態へ切り替わることを **状態遷移**（state transition）と呼びます。有限個の状態と、ある出来事によって次の状態へ切り替わる規則で構成される仕組みを **有限状態機械**（finite state machine、FSM）と呼び、ゲーム開発では **ステートマシン** という呼び名も広く使われます。Unity でキャラクターのアニメーションを制御する Animator も、ステートマシンとして設計されています。

ステートマシンを実装する前には、「どの状態のときに、何が起きたら、どの状態へ切り替わり、何を実行するか」を一覧にまとめておくと条件の漏れを防げます。この一覧表を **状態遷移表** と呼びます。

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
| `Normal` | 1 以上のダメージを受け、HP が残った | `Invincible` | HP を減らします |
| `Normal` | 1 以上のダメージを受け、HP が 0 になった | `Dead` | HP を減らします |
| `Invincible` | ダメージを受けた | `Invincible` のまま | 何もしません（無敵のため HP も減りません） |
| `Invincible` | 無敵になってから 2 秒たった | `Normal` | 経過時間をリセットして通常へ戻ります |
| `Dead` | 何が起きても | `Dead` のまま | 何もしません |

このように状態遷移表を先に作ると、「無敵中にダメージを受けたらどうするか」「倒れたあとに時間が経過したらどうするか」といった見落としやすい組み合わせを、コードを書く前に網羅して決められます。

### 状態遷移処理の一元化

上の状態遷移表を C# のクラスとして実装すると、次のようになります。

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
| `public PlayerState State { get; private set; }` | 現在の状態です。初期値を書いていないため、生成直後は整数値 `0` の `Normal` になります（第1節）。クラスの外からは読み取り専用にし、状態の書き換えはこのクラス内に限定しています |
| `private float timeInState;` | 現在の状態に入ってからの経過時間（秒）を保持するフィールドです。無敵時間の 2 秒を計測するために使います |
| `if (damage <= 0 \|\| State != PlayerState.Normal)` | 状態遷移表の「`Invincible` でダメージを受けた」および「`Dead` で何が起きても」に対応します。`Normal` 以外ではダメージを受けません |
| `ChangeState(PlayerState.Dead);` | HP が 0 になったため `Dead` へ遷移します |
| `ChangeState(PlayerState.Invincible);` | HP が残っているため `Invincible` へ遷移します |
| `timeInState += deltaTime;` | `Tick` のたびに、現在の状態での経過時間を加算します |
| `switch (State)` | 現在の状態ごとに `Tick` で行う処理を振り分けます。状態遷移表の「今の状態」の列に対応します |
| `if (timeInState >= 2f)` | 無敵状態に入ってから 2 秒以上経過したら `Normal` へ戻します |
| `private void ChangeState(PlayerState next)` | 状態を切り替える際は必ずこのメソッドを経由します |
| `timeInState = 0f;` | 新しい状態に入った時点で経過時間を 0 から数え直します |

`ChangeState` を用意せずに各所で `State = PlayerState.Invincible;` と直接代入しても構文上は動きます。しかし直接代入を散らすと、状態を変えるすべての場所で `timeInState = 0f;` を書き忘れないように管理しなければなりません。もし `Normal` のまま 5 秒過ごしてからダメージを受け、`timeInState` をリセットせずに `Invincible` へ移った場合、次の `Tick` で `timeInState >= 2f` が即座に成り立ち、無敵時間が一瞬で終わってしまいます。

このように、状態遷移のたびに必ず実行すべき処理（経過時間のリセット、効果音の再生、表示の初期化など）は1つの遷移用メソッドへまとめておきます。実際の Unity プロジェクトでも、`ChangeState`・`SetState`・`TransitionTo` といった名前のメソッドに遷移処理を集約する設計が一般的です。

### 状態ごとの経過時間の管理

上の `Player` のように「現在の状態に入ってからの経過時間」を表すフィールドを1つ用意しておくと、「無敵は 2 秒」「攻撃の予備動作は 0.5 秒」といった時間条件をどの状態でも同じ形で記述できます。

なお、第6章の演習9のトロールでは、たまった時間の端数を次の `Tick` へ持ち越しました。一方、状態遷移を伴う時間管理では、上の `ChangeState` のように端数を持ち越さず `0f` に戻す設計もよく採用されます。どちらの挙動にするかはゲーム仕様によって決まるため、演習では問題文の指定に従って実装してください。

> **練習問題（第4節）**: `Practice.cs` の **練習4（`ChangeState` による状態遷移の一元化と経過時間管理）** を解いてください。次のコマンドで第4節の練習問題だけを採点できます。
>
> ```bash
> dotnet run -- p4
> ```

---

## 5. [Flags] 属性によるビットフラグの表現

ここまでの `enum` は、一度に1つのメンバーだけを表す用途でした。しかし Unity の API には、複数のメンバーを同時に組み合わせられる列挙型も登場します。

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
weakness |= Element.Ice;                            // Ice を追加する
weakness &= ~Element.Fire;                          // Fire を解除する
```

| 行 | 意味 |
|---|---|
| `[Flags]` | 型やメンバーへ付加情報を与える **属性**（attribute）の一種です。この `enum` をビットフラグの組み合わせとして扱うことを示します。Unity の `[SerializeField]` も属性です（第9章） |
| `Fire = 1, Ice = 2, Thunder = 4,` | 各メンバーに 2 の累乗を割り当てます。2進数では `001`・`010`・`100` となり、それぞれが重複しない1つのビットに対応します |
| `Element.Fire \| Element.Thunder` | ビットごとの OR 演算です。内部の整数値は `1 \| 4 = 5` になり、`Fire` と `Thunder` の両方を併せ持つ値になります |
| `(weakness & Element.Fire) != 0` | ビットごとの AND 演算で、`Fire` のビットが立っているかを判定します。`weakness.HasFlag(Element.Fire)` と書くこともできます |
| `weakness \|= Element.Ice;` | 元の値に別のフラグを追加します。`weakness = weakness \| Element.Ice;` と同じ意味です |
| `weakness &= ~Element.Fire;` | `~` でビットを反転してから AND を取ることで、指定したフラグだけを解除します |

ここで注意しておきたいのは、`[Flags]` 属性自体がビット演算を可能にしているわけではない点です。列挙型の実体は整数であるため、属性がなくても `|` や `&` 自体は実行できます。`[Flags]` を付ける目的は、「この列挙型は複数ビットの合成値を表す」という情報を実行時やツールへ伝えることにあり、たとえば `weakness.ToString()` を呼んだときに `"5"` ではなく `"Fire, Thunder"` と整形されるようになります。

これは C 言語で `#define` を並べて作っていたビットマスクを、型安全な `enum` として表現したものです。Unity では `Rigidbody2D` の移動や回転の制限を指定する `RigidbodyConstraints2D` がこの形式で定義されています。この節の内容は Unity の API を読めるようになれば十分であり、章末の総合演習では使用しません。練習問題で基本の操作だけを軽く確認しておきます。

> **練習問題（第5節）**: `Practice.cs` の **練習5（`[Flags]` 属性とビットフラグの基本操作）** を解いてください。次のコマンドで第5節の練習問題だけを採点できます。
>
> ```bash
> dotnet run -- p5
> ```

---

## 6. Unity ではこう見える

### Inspector での enum の表示

```csharp
public class Enemy : MonoBehaviour
{
    [SerializeField] EnemyState startState = EnemyState.Idle;
}
```

`[SerializeField]` を付けた `enum` フィールドは、Unity の Inspector 上でドロップダウン（選択肢の一覧から1つを選ぶ欄）として表示され、列挙型のメンバー名が一覧に並びます。状態を `int` で持った場合は単なる数値入力欄になるため、「`2` がどの状態だったか」を記憶する必要があり、未定義の `7` といった値も入力できてしまいます。`enum` を使えば定義済みのメンバー以外を選べなくなるため、Inspector 上の設定ミスを防げます（Inspector と `[SerializeField]` は第9章で詳しく扱います）。

### シーン・Prefab への保存形式とメンバー追加時の注意点

Unity のシリアライザーは、Inspector で設定した `enum` フィールドの値をメンバー名ではなく **基底型の整数値** としてシーンファイル（`.unity`）や Prefab（`.prefab`）に保存します。この仕組みにより、番号を明示していない `enum` の途中にメンバーを挿入すると、次のような不具合が起きます。

1. シーンに敵を10体配置し、そのうち3体の `startState` を Inspector で `Chase`（整数値 `1`）に設定します
2. 後から `EnemyState` の `Idle` と `Chase` の間に `Patrol`（巡回）を挿入します

```csharp
public enum EnemyState
{
    Idle,     // 0
    Patrol,   // 1  ← 挿入したメンバー
    Chase,    // 2  ← 1 から 2 にずれた
    Attack,   // 3
    Dead,     // 4
}
```

3. シーンファイルには3体の `startState` が整数値 `1` として保存されたままです。現在の `1` は `Patrol` に対応するため、3体は意図せず `Patrol` として動作し始め、Inspector の表示も `Patrol` に変わります

このずれはコンパイルエラーにも警告にもならないため、気づかないまま放置されがちです。Inspector で設定する `enum` にメンバーを追加するときは、末尾に追記するか、第1節のように各メンバーの整数値を明示して既存メンバーの番号を変えないようにします。

### Update メソッド内での状態分岐

第4節の `Player` を Unity のスクリプトとして書くと、次のようになります。Unity では `Tick` の代わりに、毎フレーム呼ばれる `Update` メソッドの中で状態ごとの処理を行います（`Update` と `Time.deltaTime` は第10章で扱います）。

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

    // TakeDamage は第4節の Player と同じため省略します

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
| `PlayerState state;` | 現在の状態です。初期値を省略しているため、開始直後は整数値 `0` の `Normal` になります。`[SerializeField]` がないため Inspector には表示されません |
| `timeInState += Time.deltaTime;` | `Time.deltaTime` は前フレームからの経過時間（秒）です。第4節の `Tick` の `deltaTime` と同じ役割を持ちます |
| `switch (state)` | 第4節と同じく、現在の状態ごとにフレーム処理を切り替えます |
| `spriteRenderer.enabled = (int)(timeInState / 0.1f) % 2 == 0;` | 無敵中は 0.1 秒ごとにスプライトの表示・非表示を切り替えて点滅させます。`timeInState / 0.1f` を `int` にキャストすると 0.1 秒ごとに 0・1・2… と増える整数が得られ、偶数のときだけ表示されます |
| `spriteRenderer.enabled = true;` | 状態遷移時に表示状態を元に戻します。点滅の非表示タイミングで `Normal` へ戻ったときにキャラクターが消えたままになる不具合を防ぎます |

点滅のように「その状態にとどまっている間ずっと繰り返す処理」を `Update` の `switch` 内に置き、表示の復帰のように「状態が切り替わるときに1回だけ行う処理」を `ChangeState` に集約しておくと、処理の役割が明確になり保守しやすくなります。

### Animator への状態の受け渡し

Unity の Animator でキャラクターのアニメーション（待機・走る・攻撃など）を切り替える際、スクリプト側の `enum` を整数パラメーターとして渡すことがあります。

```csharp
animator.SetInteger("State", (int)state);
```

Animator 側に `"State"` という名前の `int` パラメーターを用意しておき、第2節で学んだキャストで `enum` の整数値を渡しています。この方式では Animator 側の遷移条件（「`State` が `2` なら攻撃アニメーションへ遷移する」など）が `enum` の整数値と一致している必要があるため、前の小節と同様にメンバーの途中挿入で番号がずれると別のアニメーションが再生されます。

### Unity API で使われる enum

Unity の標準 API でも多数の `enum` が使われています。次の表の `rb` は `Rigidbody2D` コンポーネントを指します（第12章）。

| コード | `enum` 型 | 意味 |
|---|---|---|
| `rb.AddForce(Vector2.up * 5f, ForceMode2D.Impulse);` | `ForceMode2D` | 力の加え方を指定します。`Impulse` は瞬間的に速度変化を与えるモードで、ジャンプなどで使います |
| `rb.bodyType = RigidbodyType2D.Kinematic;` | `RigidbodyType2D` | 物理演算での扱い方を指定します。`Kinematic` にすると重力や衝突による外力では動かなくなります |
| `rb.constraints = RigidbodyConstraints2D.FreezeRotation;` | `RigidbodyConstraints2D` | 第5節の `[Flags]` が付いた `enum` です。`FreezeRotation` は回転を固定します |

Unity のスクリプトやサンプルコードで知らない型名を見かけたときは、Unity スクリプトリファレンスでその型を調べてみてください。`enum` であれば、選択できるメンバー一覧とそれぞれの役割が掲載されています。

---

## 7. 演習

この章の課題は、節ごとの短い確認問題（`Practice.cs`）と、章末の総合演習（`Exercises.cs`）の2段構成になっています。採点コマンドは次のとおりです。

| コマンド | 採点対象 |
|---|---|
| `dotnet run` | 練習問題（`Practice.cs`）と総合演習（`Exercises.cs`）のすべてを採点し、小計と合計を表示します |
| `dotnet run -- p` | 練習問題すべてを採点します（`dotnet run -- practice` でも同じです） |
| `dotnet run -- p1` | 第1節の練習問題だけを採点します（`p1`〜`p5` を指定できます） |
| `dotnet run -- ex` | 総合演習すべてを採点します（`dotnet run -- exercises` でも同じです） |
| `dotnet run -- ex1` | 演習1だけを採点します（`ex1`〜`ex8` を指定できます） |

最初に実行すると、ほとんどの項目が ❌ になります（仮の戻り値がたまたま正解と一致する項目だけ ✅ になります）。`Practice.cs` と `Exercises.cs` の `TODO` を書き換えてから採点コマンドを実行し、すべて ✅ になればこの章の課題は完了です。

`Exercises.cs` では、演習1〜5 が `Exercises` クラスの中にあり、演習6〜8 はその下に演習ごとのクラスとして並んでいます。クラスの宣言行（`public class Door` など）や、メソッド・プロパティの名前・引数・戻り値の型は変更しないでください。採点プログラムがそのシグネチャを参照しているため、変更するとコンパイルエラーになり全体が採点されなくなります。

練習問題と総合演習で使う `enum`（`EnemyState`・`Direction`・`ItemRarity`・`DoorState`・`TrapState`・`StatusEffect`）と、`Item`・`GameRules`・`IDamageable`・`ITickable` は `Types.cs` に定義されています。`Types.cs` は書き換えずに中身を確認して使ってください。`GameRules` には演習4と演習8で使う距離・時間の定数がまとめてあり、`GameRules.AttackRange` のようにクラス名を付けて参照します。

| 演習 | 難易度 | 内容 | 使う知識 |
|---|---|---|---|
| 1 | ★☆☆ 基礎 | 実行結果の予想 | 第1節・第2節の整数値・キャスト・`ToString`・既定値・大小比較を使います |
| 2 | ★☆☆ 基礎 | 状態を画面に出す文字列にする | 第3節の `switch` 文または `switch` 式と、未定義値の扱いを使います |
| 3 | ★☆☆ 基礎 | 向きを90度回す | 第2節の `enum` と `int` のキャストと、第1章の `%` を使います |
| 4 | ★★☆ 標準 | 距離と HP から状態を決める | 第1節の `enum` と、`if` を調べる順番・境界の値（第4章・第6章の復習）を使います |
| 5 | ★★☆ 標準 | 状態ごとの敵の数 | `Dictionary` のキーに `enum` を使い、未登録キーの扱い（第3章・第4章の復習）を確認します |
| 6 | ★★☆ 標準 | 鍵のかかるドア | 第4節の状態遷移と失敗時の挙動、初期状態の設定（第4章の復習）を使います |
| 7 | ★★★ 応用・設計 | 一定の間隔で作動する罠 | 第4節の状態ごとの経過時間管理と状態遷移、第6章の `ITickable` を使います |
| 8 | ★★★ 応用・設計 | 警備兵の行動制御（敵 AI） | この章全体（距離・時間・ダメージによる状態遷移）と第6章の `IDamageable` を組み合わせます |

### 演習3 を書く前に

`TurnRight` は、向きの整数値に `1` を足し、`4` になったら `0` に戻す計算です。第1章で学んだ剰余演算子 `%` を使うと、`if` を書かずに1式で表せます。

一方、`TurnLeft` で整数値から `1` を引いた値をそのまま `%` に渡すと、`Up`（整数値 `0`）のときに問題が起きます。C 言語と同じく、C# の `%` は左辺が負の数のとき結果も負の数になるため、`-1 % 4` は `-1` になります。第2節で確認したとおり `(Direction)(-1)` は実行時エラーにならず未定義の値になってしまいます。実装したら、`Up` を渡したときの途中計算の値を紙に書き出し、負の数になっていないかを確かめてください。

### 演習4 を書く前に（第4章・第6章の復習: 境界の値）

第4章の演習3・5では「0 以下なら何もしない」の条件漏れ、第6章の演習3では `<= 0` とすべき箇所を `== 0` としてしまうミスがありました。演習4には「0 以下」「1.5 以下」「8 以下」という3つの境界があります。

コードを書く前に、次の表の「返すべき状態」の列を問題文の規則から自分で埋めてください。実装が終わったら、各 `if` の条件へ表の値を当てはめ、想定どおりの結果になるかを1行ずつ確かめます。

| hp | distance | 返すべき状態 |
|---|---|---|
| 1 | 100 | |
| 0 | 100 | |
| -1 | 100 | |
| 30 | 1.5 | |
| 30 | 1.6 | |
| 30 | 8 | |
| 30 | 8.1 | |

「以下」は `<=`、「より小さい（未満）」は `<` です。問題文がどちらの言葉を使っているかを正確に読み取ってください。また、`if` を判定する順番も結果に影響します。たとえば `hp` が `0` で `distance` が `1` のときは `Attack` の条件と `Dead` の条件の両方を満たしますが、優先して返すべき状態は `Dead` です。

### 演習5 を書く前に（第3章・第4章の復習: 無いキー）

第3章の演習7と第4章の演習7では、`Dictionary` にまだ登録されていないキーを読み出そうとして `KeyNotFoundException` が発生しました。`counts[state]++` は「`counts[state]` を読み取り、1 を足して書き戻す」という手順で動くため、`state` のキーが存在しないと読み取りの段階で例外になります。ある状態の敵を初めて見つけたときと、2体目以降を見つけたときで処理が異なる点に注意してください。

`Dictionary` のキーには `enum` も指定できます。`Dictionary<EnemyState, int>` は、キーが `EnemyState`、値が `int` の `Dictionary` です。

### 演習6 で作るものが、ゲームの中でどう動くか

演習6の `Door` は、ダンジョンにある鍵付きのドアです。プレイヤーは鍵で施錠を解除してからドアを開けて通り、通ったあとでドアを閉めて鍵をかけ直すこともできます。

状態遷移表は次のとおりです。表にない組み合わせの操作はすべて失敗とします。

| 今の状態 | 操作 | 次の状態 | 戻り値 |
|---|---|---|---|
| `Locked` | `Unlock()` | `Closed` | `true` |
| `Closed` | `Open()` | `Open` | `true` |
| `Open` | `Close()` | `Closed` | `true` |
| `Closed` | `Lock()` | `Locked` | `true` |
| 上の4行のどれにも当たらない組み合わせ | — | 変わりません | `false` |

時間順に並べると、次のように動作します。

| 時間 | 起きたこと | `State` | 戻り値 | 理由 |
|---|---|---|---|---|
| 0 秒 | ドアが置かれた（`new Door()`） | `Locked` | — | このドアは初期状態で鍵がかかっている仕様です |
| 1 秒 | プレイヤーがドアを開けようとした（`Open()`） | `Locked` | `false` | 鍵がかかっているため開きません。画面には「鍵がかかっている」と表示する想定です |
| 2 秒 | 鍵を使った（`Unlock()`） | `Closed` | `true` | 鍵が開きますが、ドア自体は閉まったままです |
| 3 秒 | もう一度、鍵を使った（`Unlock()`） | `Closed` | `false` | すでに鍵が開いているため何も起きません。`false` が返ることで、呼び出し側は鍵アイテムを消費せずに済みます |
| 4 秒 | ドアを開けた（`Open()`） | `Open` | `true` | 閉まっていて鍵もかかっていないため開きます |
| 5 秒 | 開いたまま鍵をかけようとした（`Lock()`） | `Open` | `false` | 開いたドアには鍵をかけられません。ここで `State` を `Locked` にすると、見た目と内部状態が食い違ってしまいます |
| 6 秒 | ドアを閉めた（`Close()`） | `Closed` | `true` | 開いているドアを閉めます |
| 7 秒 | 鍵をかけた（`Lock()`） | `Locked` | `true` | 閉まっているドアに鍵をかけます |

操作が失敗したときに `State` を変えないことと、`false` を返すことの両方が必要です。呼び出し側（プレイヤーのスクリプトなど）はその戻り値を見て、「成功したら効果音を鳴らす」「失敗したらメッセージを表示する」といった後続処理を判断します。

ドアが2つある場合、それぞれのインスタンスは独立して状態を持ちます。ドアA の鍵を開けても、ドアB の `State` は `Locked` のままです。

### 演習6 を書く前に（第4章の復習: 初期状態）

第4章の演習8では、初期状態（`new` した直後の状態）が仕様と合っていない点を見落とすことがありました。演習6では、書き始める前に次の2点を確認してください。

1. `Types.cs` の `DoorState` の定義順を確認し、`Door` のコンストラクタで何も代入しなかった場合に `new Door()` 直後の `State` が何になるかを確かめます（第1節「enum の既定値」）
2. その値が上の表の「0 秒」の行と一致するかを確かめ、一致しない場合はどこでどの値を代入すべきかを決めます

### 演習7 で作るものが、ゲームの中でどう動くか

演習7の `Trap` は、床から一定の間隔でトゲが出る罠です。プレイヤーはトゲが引っ込んでいる間に通り抜けます。予告なしにトゲが出ると回避できないため、作動直前の 1 秒間は床を赤く光らせて予告します（`Warning`）。

`Trap` の状態は、`Off` → `Warning` → `On` → `Off` → … の順に一方向で循環します。

| 状態 | とどまる時間 | `IsDangerous` | 画面で起きていること |
|---|---|---|---|
| `Off` | 2 秒 | `false` | トゲは引っ込んでおり、安全に通り抜けられます |
| `Warning` | 1 秒 | `false` | 床が赤く光ります。まだ安全ですが、間もなくトゲが出ます |
| `On` | 1.5 秒 | `true` | トゲが出ており、触れるとダメージを受けます |

| 時間 | 起きたこと | `State` | 状態に入ってからの時間 | 理由 |
|---|---|---|---|---|
| 0 秒 | 罠が置かれた（`new Trap()`） | `Off` | 0 | 初期状態は `Off` です |
| 1 秒 | `Tick(1)` | `Off` | 1 | `Off` は 2 秒続くため、まだ切り替わりません |
| 2 秒 | `Tick(1)` | `Warning` | 0 | `Off` で 2 秒経過したため `Warning` へ切り替わり、経過時間を 0 に戻します |
| 2.5 秒 | `Tick(0.5)` | `Warning` | 0.5 | `Warning` の途中で 0.5 秒経過します |
| 3 秒 | `Tick(0.5)` | `On` | 0 | `Warning` で 1 秒経過したため `On` へ切り替わり、`IsDangerous` が `true` になります |
| 4 秒 | `Tick(1)` | `On` | 1 | `On` の途中で 1 秒経過します |
| 4.25 秒 | `Tick(0.25)` | `On` | 1.25 | `On` の途中で 1.25 秒経過します |
| 4.5 秒 | `Tick(0.25)` | `Off` | 0 | `On` で 1.5 秒経過したため `Off` へ戻ります |
| 9.5 秒 | `Tick(5)` | `Warning` | 0 | 5 秒経過しても、1回の `Tick` で切り替わるのは1回だけです。`Off` の 2 秒を超えた 3 秒分は持ち越しません |
| 14.5 秒 | `Tick(5)` | `On` | 0 | 次の状態へ1回だけ切り替わります |
| 19.5 秒 | `Tick(5)` | `Off` | 0 | 次の状態へ1回だけ切り替わります |
| 21 秒 | `Tick(1.5)` | `Off` | 1.5 | 端数を持ち越していないため経過時間は 1.5 秒となり、まだ切り替わりません |

Unity では `Tick` にあたる `Update` が 1 秒間に何十回も呼ばれるため、通常 `deltaTime` は 0.02 秒前後になります。表の 9.5 秒の行のように大きな `deltaTime` が渡されるのは、読み込みなどで一時的に処理が止まった場合です。そのような状況でも挙動が確定するように、「1回の `Tick` で切り替わるのは多くても1回」と定めています。

罠が複数ある場合、それぞれのインスタンスは独立して時間を計測します。罠A を `Tick` しても罠B の `State` は変わりません。

書き始める前に、次の2点を紙やメモに整理しておいてください。

1. 「状態に入ってからの時間」を保持するために、`Trap` にどの型のフィールドが必要か
2. 「今の状態にとどまる時間」と「次の状態」はどちらも現在の状態から決まります。これを簡潔に書くために第3節のどの構文が使えるか

### 演習8 で作るものが、ゲームの中でどう動くか

演習8の `Guard` は、見張りをしている警備兵の敵キャラクターです。プレイヤーが近づくと気づいて追いかけ、近距離まで来たら剣を構えて 1 秒ためてから攻撃します。プレイヤーは警備兵が剣を構えている 1 秒の間に離れれば、攻撃を回避できます。

状態遷移表は次のとおりです。距離の `8` は `GameRules.ChaseRange`、`1.5` は `GameRules.AttackRange`、時間の `1 秒` は `GameRules.AttackPrepTime` を参照します。

| 今の状態 | 起きたこと | 次の状態 | そのときにすること |
|---|---|---|---|
| `Idle` | `Tick` で `distance` が 8 以下 | `Chase` | 追いかけ始めます |
| `Idle` | 1 以上のダメージを受け、`Hp` が残った | `Chase` | `Hp` を減らします。待機中に攻撃されたためプレイヤーに気づきます |
| `Chase` | `Tick` で `distance` が 1.5 以下 | `Attack` | 攻撃の準備時間を 0 から数え始めます |
| `Chase` | `Tick` で `distance` が 8 より大きい | `Idle` | プレイヤーを見失い待機へ戻ります |
| `Attack` | `Tick` で `distance` が 1.5 より大きい | `Chase` | 攻撃の準備時間を 0 に戻し、準備していた攻撃を取りやめます |
| `Attack` | `Tick` で `distance` が 1.5 以下 | `Attack` のまま | 準備時間に `deltaTime` を足し、1 秒以上になったら攻撃（`AttackCount` を 1 増加）して準備時間を 0 に戻します |
| `Chase` か `Attack` | 1 以上のダメージを受け、`Hp` が残った | 変わりません | `Hp` を減らします |
| `Idle`・`Chase`・`Attack` | 1 以上のダメージを受け、`Hp` が 0 になった | `Dead` | `Hp` を減らします（0 未満にはしません） |
| どの状態でも | 0 以下のダメージを受けた | 変わりません | 何もしません |
| `Dead` | 何が起きても | `Dead` のまま | 何もしません |

時間順に並べると、次のように動作します。

| 時間 | 起きたこと | `State` | `Hp` | `AttackCount` | 攻撃の準備時間 | 理由 |
|---|---|---|---|---|---|---|
| 0 秒 | 警備兵が出現した（`new Guard()`） | `Idle` | 30 | 0 | 0 | コンストラクタで `Hp` が 30 に初期化されます |
| 0.5 秒 | `Tick(0.5, 10)` | `Idle` | 30 | 0 | 0 | 10 は 8 より大きいため、まだ気づきません |
| 1 秒 | `Tick(0.5, 8)` | `Chase` | 30 | 0 | 0 | 8 は「8 以下」に含まれるため、気づいて追いかけ始めます |
| 1.5 秒 | `Tick(0.5, 5)` | `Chase` | 30 | 0 | 0 | 1.5 より遠く 8 以下のため、追跡を続けます |
| 2 秒 | `Tick(0.5, 1.5)` | `Attack` | 30 | 0 | 0 | 1.5 は「1.5 以下」に含まれるため剣を構えます。`Attack` へ切り替わった `Tick` では準備時間を進めません |
| 2.5 秒 | `Tick(0.5, 1)` | `Attack` | 30 | 0 | 0.5 | 準備時間が 0.5 秒進みます |
| 3 秒 | `Tick(0.5, 1)` | `Attack` | 30 | 1 | 0 | 準備時間が 1 秒に達したため攻撃し、準備時間を 0 に戻します |
| 3.75 秒 | `Tick(0.75, 1)` | `Attack` | 30 | 1 | 0.75 | 次の攻撃の準備を進めます |
| 4.25 秒 | `Tick(0.5, 2)` | `Chase` | 30 | 1 | 0 | プレイヤーが離れたため攻撃を取りやめて追いかけます。準備していた 0.75 秒はリセットされます |
| 4.75 秒 | `Tick(0.5, 1)` | `Attack` | 30 | 1 | 0 | 再び攻撃範囲に入ったため剣を構えます |
| 5.25 秒 | `Tick(0.5, 1)` | `Attack` | 30 | 1 | 0.5 | 準備時間は 0 から数え直しのため、まだ攻撃しません。4.25 秒でリセットしていないと 1.25 秒となり即座に攻撃してしまいます |
| 5.75 秒 | `Tick(0.5, 1)` | `Attack` | 30 | 2 | 0 | 2回目の攻撃を行います |
| 6.25 秒 | `Tick(0.5, 20)` | `Chase` | 30 | 2 | 0 | 一気に遠くへ離れても、1回の `Tick` で切り替わるのは1回だけのため、`Attack` から `Idle` へは直接飛びません |
| 6.75 秒 | `Tick(0.5, 20)` | `Idle` | 30 | 2 | 0 | `Chase` の状態で距離が 8 より大きいため見失います |
| 7 秒 | `TakeDamage(0)` | `Idle` | 30 | 2 | 0 | 0 以下のダメージでは何も起きません |
| 7 秒 | `TakeDamage(-3)` | `Idle` | 30 | 2 | 0 | 負のダメージで `Hp` が増えないようにします |
| 7 秒 | `TakeDamage(5)` | `Chase` | 25 | 2 | 0 | 待機中に攻撃されたため、気づいて追いかけ始めます |
| 8 秒 | `TakeDamage(100)` | `Dead` | 0 | 2 | 0 | `Hp` は 0 未満にならず、0 になった時点で `Dead` へ切り替わります |
| 9 秒 | `Tick(1, 1)` | `Dead` | 0 | 2 | 0 | 倒れた警備兵はプレイヤーが近くにいても攻撃しません |

`Guard` は第6章の `IDamageable` を実装しているため、第6章の演習7の `HitAll` のような範囲攻撃でも他の敵や木箱と同様にダメージを与えられます。

書き始める前に、次の4点を確認しておいてください。

1. 攻撃の準備時間を保持するために、`Guard` にどの型のフィールドが必要か
2. `Tick` の中で現在の `State` ごとに処理を振り分ける構文として何を使うか。`if (State == EnemyState.Idle && ...)` と `if (State == EnemyState.Chase && ...)` を上から並べると、`Idle` から `Chase` へ切り替えた直後に同じ `Tick` 内で `Chase` の判定も走ってしまいます。「1回の `Tick` で切り替わるのは1回だけ」を守れる分岐構造（`switch` や `if / else if`）を選びます
3. `TakeDamage` で「何もしない場合」「`Hp` を減らす」「`Dead` にする」「`Idle` なら `Chase` にする」をどの順番で実行すべきかを、上の表の 7 秒と 8 秒の行で確かめます
4. 距離と時間の数値には `1.5` や `8` を直接書かず、`GameRules` の定数を使います

詰まったときは、次の順に確認してください。

1. ❌ の行に表示される「あなたの答え」と「正解」を見比べ、どの値がずれているかを特定します。演習6〜8 では時間順の表のどの行と食い違っているかを探します
2. 自分のコードに表の入力を当てはめ、`State` と各フィールドの変化を1行ずつ紙に書き出します
3. それでも解決しない場合は、`/hint ch07 練習N` または `/hint ch07 演習N` を入力して段階的なヒントを確認してください

---

## 8. よくあるエラー

| エラー | 意味 | よくある原因 |
|---|---|---|
| CS0266 | 型を暗黙的に変換できません | `EnemyState s = 2;` や `int n = state;` のように、`enum` と `int` の間でキャストを書かずに代入しています。`(EnemyState)2` や `(int)state` と明示します |
| CS0019 | その演算子をこの型の組み合わせには使えません | `state == 1` のように `enum` と `int` を直接比較しています。`state == EnemyState.Chase` と書きます |
| CS0117 | その型に指定したメンバーが存在しません | `EnemyState.Chace` のようにメンバー名を書き間違えています |
| CS0103 | 指定した名前が見つかりません | `case Idle:` のように型名を付けずにメンバー名だけを書いています。`case EnemyState.Idle:` と書きます |
| CS0163 | `case` の処理が次の `case` へ流れ落ちています | `case` の末尾に `break;` を書き忘れています（第2章） |
| CS8509（警告） | `switch` 式に未対応の `enum` メンバーが残っています | `enum` にメンバーを追加したあと、`switch` 式へパターンを足し忘れています（第3節） |
| CS8524（警告） | `switch` 式に未定義の整数値を受けるパターンがありません | 定義済みメンバーはすべて書いていますが、`_ =>` を書いていません（第3節） |
| `SwitchExpressionException`（実行時） | `switch` 式でどのパターンにも一致しない値が渡されました | CS8509 や CS8524 の警告が出ていた `switch` 式に、パターンのない値が渡されています |
| `KeyNotFoundException`（実行時） | `Dictionary` に未登録のキーを読み出そうとしました | キーの存在を確認せずに `counts[state]++` を実行しています（第3章） |

コンパイルエラーが出ないのに結果がおかしい場合は、次の原因が考えられます。

- 状態を切り替えたときに「状態に入ってからの時間」を `0` に戻しておらず、次の状態が想定より早く終わっています（第4節）
- `switch` 文に新しく追加した `enum` メンバーの `case` を足し忘れています。`switch` 文は警告を出さないため、その状態の処理が黙ってスキップされます（第3節）
- 状態を複数の `bool` で管理しており、切り替え時に別の `bool` を `false` に戻し忘れてありえない組み合わせになっています（第4節）
- 複数の `if` を独立して上から並べたため、1回の `Update` や `Tick` の中で状態が2回以上切り替わっています
- Unity で Inspector に公開している `enum` の途中にメンバーを挿入したため、シーンや Prefab に保存済みの整数値とメンバーの対応がずれています（第6節）
- `enum` フィールドに初期値を代入しておらず、整数値 `0` のメンバーが初期状態になっています。その値が仕様の初期状態と異なっています（第1節）

---

## 9. 確認クイズ

演習がすべて ✅ になったら、コードを実行せずに頭の中で答えを考えてから解答を開いてください。

**Q1.** 敵の行動を次のように `bool` フィールドで書いたとします。`Update` は毎フレーム呼ばれ、`distance` はプレイヤーまでの距離です。プレイヤーが距離 `1` まで近づき、次に距離 `5` まで下がり、最後に距離 `20` まで離れたとします。それぞれのフレームが終わった時点で、`isChasing` と `isAttacking` はどのような値になっていますか。また、距離 `20` まで離れたとき画面上では何が起きますか。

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

| `distance` | `isChasing` | `isAttacking` | 理由 |
|---|---|---|---|
| 1 | `false` | `true` | 1つ目の `if` で `isChasing` が `true` になったあと、2つ目の `if` で `isAttacking` が `true`、`isChasing` が `false` になります |
| 5 | `true` | `true` | 1つ目の `if` で `isChasing` が `true` になります。2つ目の `if` には当てはまらないため、`isAttacking` は前フレームの `true` のまま残ります |
| 20 | `false` | `true` | 3つ目の `if` で `isChasing` は `false` になりますが、`isAttacking` を `false` に戻す処理がないため `true` のままになります |

距離 `20` まで離れても `isAttacking` が `true` のまま残るため、攻撃処理が `if (isAttacking)` で動いていれば、敵は遠く離れたプレイヤーに向かって攻撃を続けます。距離 `5` のフレームでも、追跡と攻撃が同時に `true` というありえない組み合わせになっています。

状態を `EnemyState state;` の1つのフィールドで持ち、`state = EnemyState.Chase;` のように代入する設計へ直せば、`Chase` を代入した時点で自動的に `Attack` ではなくなるため、この不具合は起きません（第4節）。

</details>

**Q2.**（Unity）最初、`EnemyState` は `{ Idle, Chase, Attack, Dead }` と定義されていました。シーンには Inspector で `startState` を `Idle` に設定した敵A と、`Attack` に設定した敵B が置いてあります。また、別のスクリプトに `EnemyState state;`（`[SerializeField]` なし、初期値の代入なし）というフィールドがあります。後から「気絶（`Stunned`）を先頭に置こう」と考えて、次のように変更したとします。

```csharp
public enum EnemyState { Stunned, Idle, Chase, Attack, Dead }
```

ゲームを開始すると、敵A の `startState`、敵B の `startState`、`EnemyState state;` の値はそれぞれ何になりますか。また、どのように修正すべきでしょうか。

<details><summary>答え</summary>

| 値 | 変更前 | 変更後 | 理由 |
|---|---|---|---|
| 敵A の `startState` | `Idle`（整数値 `0`） | `Stunned` | シーンには整数値 `0` が保存されています。変更後の `0` は `Stunned` です（第6節） |
| 敵B の `startState` | `Attack`（整数値 `2`） | `Chase` | シーンには整数値 `2` が保存されています。変更後の `2` は `Chase` です |
| `EnemyState state;` | `Idle` | `Stunned` | 何も代入していないフィールドの既定値は整数値 `0` です（第1節）。`0` が `Stunned` に変わったため、開始直後から気絶状態になります |

`Stunned` は末尾へ追加して `{ Idle, Chase, Attack, Dead, Stunned }` とします。こうすれば既存メンバーの整数値が変わらず、整数値 `0` の `Idle` も既定値のまま保たれます。並び順と独立して番号を固定したい場合は、`Idle = 0, Chase = 1, ...` のように整数値を明示します。

</details>

**Q3.**（第6章の復習）次のコードを実行すると、最後に何が表示されますか。`EnemyState` は `Types.cs` のものを使います。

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

- `State` には何も代入していないため、既定値である整数値 `0` の `Idle` になります（第1節）。したがって `State.ToString()` は `"Idle"` を返します
- `Ninja` の `Label` には `override` が付いていないため、`StateEnemy` の `Label` を隠ぺいする別メソッドになっています（ビルド時には警告 CS0114 が出ます）。隠ぺいされたメソッドは変数の型によって選ばれます（第6章 第3節）
- `a` の変数の型は `StateEnemy` であるため `StateEnemy.Label()` が呼ばれ、`"Idle"` になります
- `b` の変数の型は `Ninja` であるため `Ninja.Label()` が呼ばれ、`"？？？"` になります

このまま `List<StateEnemy>` に入れて全員の `Label` を表示すると、忍者の正体が隠れません。意図どおり実行時の型に応じて呼び分けるには、`Ninja` のメソッドを `public override string Label()` に修正します。

</details>

**Q4.** `EnemyState` の末尾に `Stunned` を追加しました。次の3つのコードのうち、ビルドしたときに新しく警告が出るのはどれですか。また、警告が出ないものは `Stunned` が渡されたときにどう動きますか。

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

- (A) は `switch` 文です。`switch` 文は未対応のメンバーがあっても警告を出さず、`Stunned` のときは何も実行されません。気絶中に何もしない仕様であれば問題ありませんが、気絶専用の処理が必要なら `case` を追加します
- (B) では `Stunned` が `_` に一致し、速さは `0f` になります。気絶中に動かない仕様であれば意図どおりの結果になります
- (C) でも `Stunned` が `_` に一致し、アイコンは `"?"` になります。気絶中に専用のアイコン（たとえば `"＠"`）を表示したい場合は、パターンを追加する必要があります

もし (C) に `_ =>` がなければ、追加前は CS8524、追加後は CS8509 が出て対応漏れに気づけます。`_ =>` があると警告が消えるため、`enum` にメンバーを追加したときは、その `enum` を使う `switch` を確認し、`_` の結果が新メンバーに対しても適切かを点検する必要があります。

</details>

**Q5.** トゲの罠を次のように書いたとします。`Off` は 3 秒、`Warning` は 1 秒、`On` は 2.5 秒続く仕様です。実際にゲームを動かすと、`On` は何秒続きますか。また、どのように修正すべきでしょうか。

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

`On` は約 1.5 秒しか続きません。

`Warning` から `On` へ切り替える箇所で `timer = 0f;` を書き忘れています。そのため、`On` に入った時点で `timer` は `Warning` で計測した 1 秒のままになっています。`On` の終了条件は `timer >= 2.5f` であるため、`On` に入ってから 2.5 - 1 = 1.5 秒で `Off` へ戻ってしまい、トゲが出ている時間が仕様より 1 秒短くなります。

その箇所へ `timer = 0f;` を足すだけでも直りますが、第4節のように `ChangeState` メソッドを作り、状態遷移を必ず1か所へ集約しておけば同じ書き忘れを構造的に防げます。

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

- `enum`（列挙型）は、あらかじめ定めた名前付き整数定数（メンバー）の集合を表す値型です。メンバーは `EnemyState.Chase` のように型名を付けて参照するため、綴りの誤りをコンパイル時に検出できます
- メンバーの内部表現は既定で `int`（基底型）であり、番号を省略すると先頭から 0・1・2… が割り当てられます。未初期化のフィールドは整数値 `0` の値になるため、初期状態としたいメンバーを先頭に置くか、コンストラクタで明示的に初期化します
- `enum` と `int` の相互変換には明示的なキャストが必要です。キャスト時に定義済みメンバーかどうかの検査は行われないため、未定義の整数値もそのまま入ります。`ToString()` はメンバー名を返し、未定義の整数値では数字の文字列を返します
- `enum` の値ごとの処理分岐には `switch` 文、値の選択には `switch` 式を使います。`switch` 式では定義済みメンバーの漏れで CS8509、未定義の整数値の漏れで CS8524 の警告が出ますが、`switch` 文では警告が出ません
- 同時に1つしか成り立たない状態は、複数の `bool` ではなく1つの `enum` フィールドで管理します。状態遷移表で仕様を整理し、遷移に伴う処理（経過時間のリセットなど）は `ChangeState` のようなメソッド1か所にまとめます
- Unity では、`[SerializeField]` を付けた `enum` は Inspector でドロップダウン表示され、シーンや Prefab には基底型の整数値として保存されます。途中にメンバーを挿入すると保存済みの値とずれるため、末尾に追加するか整数値を明示して固定します

次の第8章では、**デリゲート・イベント・ラムダ** を扱います。この章の演習8で警備兵が倒れたとき、実際のゲームではスコアの加算、残り敵数表示の更新、効果音の再生など複数の処理が連動します。これらをすべて `Guard` の `ChangeState` に直接書いてしまうと、`Guard` がスコア管理や UI、サウンドのクラスに依存してしまい再利用できません。第8章では、`Guard` は「倒れた」という通知を出すだけにとどめ、受け取り側がそれぞれの処理を登録する仕組み（イベント）を学びます。
