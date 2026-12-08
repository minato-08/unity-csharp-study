# 第7章 enum と状態の管理

## 目次

- [この章のゴール](#この章のゴール)
- [0. C との違い](#0-c-との違い)
- [1. enum の宣言と基本](#1-enum-の宣言と基本)
  - [enum の宣言と使用](#enum-の宣言と使用)
  - [メンバーの整数値と基底型](#メンバーの整数値と基底型)
  - [enum の既定値](#enum-の既定値)
- [2. enum と整数・文字列の変換](#2-enum-と整数文字列の変換)
  - [int とのキャストと未定義値](#int-とのキャストと未定義値)
  - [ToString による文字列化](#tostring-による文字列化)
  - [大小比較の仕組みと使いどころ](#大小比較の仕組みと使いどころ)
- [3. enum と switch](#3-enum-と-switch)
  - [switch 文による状態ごとの分岐](#switch-文による状態ごとの分岐)
  - [switch 式による状態ごとの値の選択](#switch-式による状態ごとの値の選択)
  - [switch 式の網羅性の警告（CS8509・CS8524）](#switch-式の網羅性の警告cs8509cs8524)
- [4. enum による状態管理](#4-enum-による状態管理)
  - [複数の bool で状態を持つ場合の問題](#複数の-bool-で状態を持つ場合の問題)
  - [状態遷移表による仕様の整理](#状態遷移表による仕様の整理)
  - [状態遷移処理の一元化と経過時間の管理](#状態遷移処理の一元化と経過時間の管理)
- [5. [Flags] 属性によるビットフラグの表現](#5-flags-属性によるビットフラグの表現)
- [6. Unity ではこう見える](#6-unity-ではこう見える)
  - [Inspector での enum の表示](#inspector-での-enum-の表示)
  - [シーン・Prefab への保存形式とメンバー追加時の注意点](#シーンprefab-への保存形式とメンバー追加時の注意点)
  - [Update メソッド内での状態分岐](#update-メソッド内での状態分岐)
  - [Animator への状態の受け渡し](#animator-への状態の受け渡し)
  - [Unity API で使われる enum](#unity-api-で使われる-enum)
- [7. 演習](#7-演習)
  - [実装前の注意点（演習3〜6）](#実装前の注意点演習36)
  - [演習6 で作るものが、ゲームの中でどう動くか](#演習6-で作るものがゲームの中でどう動くか)
  - [演習7 で作るものが、ゲームの中でどう動くか](#演習7-で作るものがゲームの中でどう動くか)
  - [演習8 で作るものが、ゲームの中でどう動くか](#演習8-で作るものがゲームの中でどう動くか)
- [8. よくあるエラー](#8-よくあるエラー)
- [9. 確認クイズ](#9-確認クイズ)
- [まとめ](#まとめ)

## この章のゴール

- `enum EnemyState { Idle, Chase, Attack, Dead }` のような列挙型を宣言し、`EnemyState.Chase` のようにメンバーを使えます
- `enum` と `int` をキャストで変換したときの挙動を説明でき、未定義の整数値が入りうる点に注意できます
- `switch` 文と `switch` 式で `enum` の値ごとに処理や値を分けられ、`switch` 式の警告 CS8509・CS8524 の意味を説明できます
- 敵やドアの現在の状態を `enum` のフィールドで持ち、状態遷移表をもとに条件に応じて次の状態へ切り替えるコードを書けます
- Unity の Inspector で `enum` のフィールドがどのように表示・保存されるかを理解し、メンバーの追加位置によって起きる不具合を防げます

ゲームの敵は、待機し、プレイヤーに気づいたら追いかけ、近づいたら攻撃し、HP が 0 になったら倒れます。ある時点で決められた候補のどれか1つを取り、条件に応じて別の候補へ切り替わる値を **状態** と呼びます。ドアの開閉・施錠や画面遷移（タイトル・プレイ中・ポーズ・ゲームオーバー）も状態にあたります。

第6章の演習9では経過時間をフィールドに保持しましたが、この章では「今どの状態にいるか」を `enum` フィールドに保持して行動を切り替えます。状態は `int`・`string`・複数の `bool` でも表せますが、`enum` ならありえない組み合わせや綴りミスをコンパイル時に防げます（第4節）。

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

C ではメンバー名が外側のスコープへ公開されるため、他の `enum` との衝突を避ける接頭辞（`ENEMY_` 等）を付けるのが通例で、`int` とも暗黙に変換されます。C# の `enum` とは次の違いがあります。

| 項目 | C | C# |
|---|---|---|
| メンバー名の参照 | `ENEMY_IDLE` のように名前だけで参照し、接頭辞で衝突を避けます | `EnemyState.Idle` のように型名を付けます。別型と衝突しないため接頭辞は不要です |
| `int` との変換 | 暗黙に変換されます | `(int)state` や `(EnemyState)2` のように明示キャストが必要です（省略すると CS0266） |
| 文字列化 | 文字列配列を自前で用意します | `state.ToString()` で `"Chase"` のようにメンバー名を得られます |
| 内部の整数型 | 処理系依存（多くは `int`） | 既定は `int` です。`enum EnemyState : byte` のように指定できます |
| 未定義の整数値 | そのまま入ります | キャストすればそのまま入ります（第2節）。代入時の範囲検査はありません |

C# の `enum` は `int` とは別の型として区別されるため、敵の状態を入れる変数へ HP などの `int` を誤って代入してもコンパイルエラーで検出できます。

---

## 1. enum の宣言と基本

**列挙型**（enumeration type、`enum`）は、あらかじめ定義した名前付き整数定数の集合を表す値型です。定義する定数の1つ1つを **メンバー** と呼びます。

### enum の宣言と使用

```csharp
public enum EnemyState
{
    Idle,     // 0（先頭で省略すると 0）
    Chase,    // 1（直前 + 1）
    Attack,   // 2
    Dead,     // 3（末尾の , は省略可だが、追記時の編集を減らせる）
}

EnemyState state = EnemyState.Idle;   // 型名.メンバー名 で指定する
if (state == EnemyState.Idle) { state = EnemyState.Chase; }
```

型名は大文字で始め、通常は一度に1つの値を表すため単数形にします。クラスの外（`Types.cs` のようなファイル最上位や名前空間）にもクラスの中にも宣言でき、クラス内に置いた場合は `Enemy.State` のように外側のクラス名を付けて参照します。

`EnemyState.Chace` のようにメンバー名を書き間違えると CS0117 エラーになります。状態を `"Chase"` のような `string` で持つと、`state == "Chace"` と綴りを誤ってもコンパイルが通り、条件が一度も成り立たない不具合として潜伏します。綴りミスをコンパイラが検出できる点が `enum` の利点です。また `enum` は **値型**（第5章）であるため、代入や引数渡しでは値そのものがコピーされ、`null` は代入できません。

### メンバーの整数値と基底型

各メンバーは内部では整数値として保持され、その整数型を **基底型**（underlying type）と呼びます。省略時は `int` ですが、`enum EnemyState : byte` のように `char` を除く整数数値型（`byte`・`sbyte`・`short`・`ushort`・`int`・`uint`・`long`・`ulong`）を指定できます。

各メンバーの整数値は宣言時に明示でき、番号を省略したメンバーには直前の値に `1` を足した値が割り当てられます。

```csharp
public enum ItemRarity
{
    Common = 1,
    Rare = 2,
    Epic = 3,
}
```

整数値を明示するのは、セーブデータなど外部データと数値が結びついている場合です。番号を固定しておけば後から並び順を変えても保存済みデータの意味がずれません（Unity の Inspector の保存形式でも同様、第6節）。

### enum の既定値

すべての値型の既定値は内部ビットがすべて `0` の値であるため、未初期化の `enum` フィールドは **基底型の `0` に対応する値** になります。

| `enum` | 整数値 `0` のメンバー | 未初期化フィールドの値 |
|---|---|---|
| `EnemyState`（番号を省略） | `Idle`（先頭メンバー） | `Idle` |
| `DoorState`（`Types.cs`。先頭は `Closed`） | `Closed` | `Closed` |
| `ItemRarity`（番号を `1` から指定） | 該当メンバーなし | 整数値 `0`（どのメンバーにも対応しない未定義値） |

`0` に対応するメンバーがないと未初期化フィールドが未定義値になるため、.NET の設計ガイドラインでも整数値 `0` に既定の状態（`None` 等）を置くことが推奨されています。ゲーム開発では先頭（`0`）を初期状態にしたいメンバー（`EnemyState.Idle` 等）にしておくと初期化漏れを防げます。先頭と異なる初期状態にしたい場合はコンストラクタで明示的に代入します（演習6の `Door`）。

> **練習（第1節）**: `Practice.cs` の練習1（`enum` の宣言・比較・整数値・既定値 `0`）を解き、`dotnet run -- p1` で確認してください。

---

## 2. enum と整数・文字列の変換

### int とのキャストと未定義値

`enum` と基底型（既定は `int`）の相互変換には明示的なキャストが必要です。キャストを省くと CS0266 エラー、`state == 1` のように `enum` と `int` を直接比較すると CS0019 エラーになります。

```csharp
EnemyState state = EnemyState.Attack;
int n = (int)state;               // 2（Attack の整数値）
EnemyState s2 = (EnemyState)1;    // Chase
EnemyState s3 = (EnemyState)99;   // 未定義値でもコンパイル・実行時エラーにならずそのまま入る
```

未定義の整数値をキャストしてもエラーにならない理由は、実行時の `enum` の実体が基底型の整数値そのものであり、キャストがそのビット表現を列挙型として再解釈するだけで定義済みメンバーとの一致を検査しないからです。この仕組みのおかげで、第5節の `[Flags]` で複数メンバーを合成した整数値も同じ列挙型として表せます。

外部（セーブデータや通信）からの整数値を変換する際は、想定外の数値が混入しないよう `Enum.IsDefined(typeof(EnemyState), n)` で定義済みか判定できます。向きや順番を数値計算で回す用途にもキャストを使います（演習3）。

### ToString による文字列化

`ToString()`（および文字列補間 `$"{state}"`）はソースコード上のメンバー名を返します。

| コード | 結果 |
|---|---|
| `EnemyState.Chase.ToString()` | `"Chase"` |
| `$"状態: {EnemyState.Dead}"` | `"状態: Dead"` |
| `((EnemyState)99).ToString()` | `"99"`（対応メンバーがないため整数値の文字列になる） |

ログやデバッグ表示にはそのまま使えますが、プレイヤーに見せる日本語ラベル（「追跡中」等）は第3節の `switch` で変換します（演習2）。

### 大小比較の仕組みと使いどころ

同じ型の `enum` 同士は `<` や `>=` で基底型の整数値を比較できます（例: `EnemyState.Idle < EnemyState.Dead` は `0 < 3` で `true`）。大小比較は `ItemRarity` のように並び順自体に順序の意味がある型（`item.Rarity >= ItemRarity.Rare`）に限って使います。`EnemyState` のような行動状態に `state > EnemyState.Chase` と書くと意図が読み取りにくいうえ、並びを変えただけで判定結果が崩れます。

> **練習（第2節）**: `Practice.cs` の練習2（キャスト・`Enum.IsDefined`・`ToString`・大小比較）を解き、`dotnet run -- p2` で確認してください。

---

## 3. enum と switch

### switch 文による状態ごとの分岐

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
        break;   // 何もしない仕様であることを明示
}
```

`case` ラベルにも型名が必要で、`case Idle:` と書くと CS0103 エラーになります。`Dead` のように空の `case` を書くと書き忘れではなく「何もしない仕様」と伝わります。なお `switch` 文はどの `case` にも一致しない値が渡されてもエラーも警告も出さずに抜けるため、`EnemyState` に後から `Stunned` を足したときの書き忘れをコンパイラは教えてくれません。未対応の値をまとめて扱うには `default:` を用意します。

### switch 式による状態ごとの値の選択

`enum` の値ごとに1つの値を選ぶ処理は `switch` 式で簡潔に書けます。C# 9 からは `EnemyState.Attack or EnemyState.Dead => 0f,` のように `or` パターンで複数メンバーを1行にまとめられます。

```csharp
float speed = state switch
{
    EnemyState.Idle => 0f,
    EnemyState.Chase => 3.5f,
    EnemyState.Attack => 0.5f,
    _ => 0f,   // 破棄パターン: Dead や未定義の整数値を受ける
};
```

### switch 式の網羅性の警告（CS8509・CS8524）

`switch` 式は必ず値を返す必要があるため、取りうるすべての値がいずれかのパターンに一致している状態（**網羅的**、exhaustive）でないと警告が出ます。たとえば `float speed = state switch { EnemyState.Idle => 0f, EnemyState.Chase => 3.5f };` には次の警告が関わります。

| 警告 | 発生する条件 | 上の例での挙動 |
|---|---|---|
| CS8509 | 定義済みメンバーの中に未一致のものが残っている | `Attack` と `Dead` がないため発生 |
| CS8524 | 定義済みメンバーはすべて網羅しているが、未定義整数値（`(EnemyState)99` 等）を受けるパターンがない | `Attack` と `Dead` を足すと CS8509 が消え、代わりに発生 |

ビルド自体は通りますが、実行時に未一致の値が渡されると `SwitchExpressionException` が発生します。末尾に `_ =>` を置くと未定義整数値も含めて網羅的になり警告は消えます。

CS8509 はメンバー追加時の対応漏れ検知に役立ちます。`Stunned` を追加した際、`_ =>` のない `switch` 式では CS8509 が出るため変更箇所に気づけますが、`_ =>` がある `switch` 式では `Stunned` も `_` に吸収されるため、`_` の結果が新状態にも適切かを自分で点検する必要があります。

> **練習（第3節）**: `Practice.cs` の練習3（`switch` 文と `switch` 式による `enum` の分岐）を解き、`dotnet run -- p3` で確認してください。

---

## 4. enum による状態管理

### 複数の bool で状態を持つ場合の問題

敵の行動を3つの `bool` で持つと組み合わせは 8 通りになりますが、仕様上有効なのは「すべて `false`（待機）」と各1つだけが `true` の 4 通りだけです。残りの 4 通り（`isAttacking` と `isDead` が同時に `true` 等）はありえない状態ですが、書き忘れで実際に発生します。

```csharp
bool isChasing, isAttacking, isDead;

void Die()
{
    isDead = true;
    // isAttacking = false; を書き忘れると、倒れた敵が攻撃を続けてしまう
}
```

複数の `bool` では状態を変える全箇所で他の `bool` を漏れなく `false` に戻す必要があります。これを1つの `enum` フィールド（`EnemyState state;`）へ置き換えれば、`state = EnemyState.Dead;` を代入した時点で自動的に `Attack` ではなくなるため、矛盾した組み合わせが構造上起きません。

一方で、「毒を受けている」のように待機中でも追跡中でも同時に成り立ちうる独立した属性は、`EnemyState` に混ぜず `bool isPoisoned` のように別フィールドへ分けます。`ChasePoisoned` のような合成メンバーを足したくなったら、別の軸を1つの `enum` に押し込めていないかを見直してください。

### 状態遷移表による仕様の整理

ある状態から別の状態へ切り替わることを **状態遷移**（state transition）、有限個の状態と遷移規則で構成される仕組みを **有限状態機械**（FSM、**ステートマシン**）と呼びます（Unity の Animator もステートマシンです）。実装前に「今の状態・起きたこと・次の状態・実行すること」を **状態遷移表** に整理しておくと条件の漏れを防げます。ダメージを受けると 2 秒間無敵になるプレイヤー（`PlayerState`：`Normal`, `Invincible`, `Dead`）の例を示します。

| 今の状態 | 起きたこと | 次の状態 | そのときにすること |
|---|---|---|---|
| `Normal` | 1 以上のダメージを受け、HP が残った | `Invincible` | HP を減らします |
| `Normal` | 1 以上のダメージを受け、HP が 0 になった | `Dead` | HP を減らします |
| `Invincible` | ダメージを受けた | `Invincible` のまま | 何もしません（無敵のため HP も減りません） |
| `Invincible` | 無敵になってから 2 秒たった | `Normal` | 経過時間をリセットして通常へ戻ります |
| `Dead` | 何が起きても | `Dead` のまま | 何もしません |

### 状態遷移処理の一元化と経過時間の管理

```csharp
public enum PlayerState { Normal, Invincible, Dead }

public class Player
{
    public PlayerState State { get; private set; }
    public int Hp { get; private set; }
    private float timeInState;   // 今の状態に入ってからの経過時間（秒）

    public Player() { Hp = 3; }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || State != PlayerState.Normal) { return; }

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
            case PlayerState.Dead:
                break;
            case PlayerState.Invincible:
                if (timeInState >= 2f) { ChangeState(PlayerState.Normal); }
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

設計のポイントは次の3点です。

- **`State` の初期値と保護**: 初期値を省略しているため生成直後は `0` の `Normal` になり、`private set` で外部からの書き換えを防ぎます
- **ガード条件**: `if (damage <= 0 || State != PlayerState.Normal)` が、`Invincible`・`Dead` 時のダメージ無効に対応します
- **`ChangeState` への集約と経過時間管理**: 遷移のたびに必ず行う処理（経過時間のリセット、効果音再生、表示の初期化など）を1メソッドへ集約します。各所で `State = ...;` と直接代入すると、`timeInState = 0f;` の書き忘れにより `Normal` で 5 秒過ごした直後に無敵へ入った瞬間 `timeInState >= 2f` が即座に成り立ち、無敵が一瞬で終わってしまいます。なお、第6章の演習9では経過時間の端数を持ち越しましたが、状態遷移を伴う時間管理では上の `ChangeState` のように端数を持ち越さず `0f` へ戻す設計も一般的であり、どちらにするかは仕様に従います

> **練習（第4節）**: `Practice.cs` の練習4（`ChangeState` による状態遷移の一元化と経過時間管理）を解き、`dotnet run -- p4` で確認してください。

---

## 5. [Flags] 属性によるビットフラグの表現

Unity の API には、複数のメンバーを同時に組み合わせられる列挙型も登場します。

```csharp
[Flags]
public enum Element
{
    None = 0,
    Fire = 1,     // 001（2 の累乗で 1 メンバー = 1 ビット）
    Ice = 2,      // 010
    Thunder = 4,  // 100
}

Element weakness = Element.Fire | Element.Thunder;   // OR で合成（1 | 4 = 5）
bool weakToFire = (weakness & Element.Fire) != 0;    // AND で判定（HasFlag でも可）
weakness |= Element.Ice;                             // フラグを追加
weakness &= ~Element.Fire;                           // 反転 AND で解除
```

`[Flags]` は型やメンバーへ付加情報を与える **属性**（attribute）の一種です（`[SerializeField]` も属性、第9章）。`[Flags]` 自体がビット演算を可能にしているわけではなく、列挙型の実体は整数であるため属性がなくても `|` や `&` は実行できます。`[Flags]` の役割は「複数ビットの合成値を表す型である」と実行時やツールへ伝えることにあり、たとえば `weakness.ToString()` が `"5"` ではなく `"Fire, Thunder"` と整形されます。

C 言語の `#define` ビットマスクを型安全な `enum` で表現したもので、Unity では `RigidbodyConstraints2D` がこの形式です。章末の総合演習では使用せず、Unity API を読めるレベルを確認するにとどめます。

> **練習（第5節）**: `Practice.cs` の練習5（`[Flags]` 属性とビットフラグの基本操作）を解き、`dotnet run -- p5` で確認してください。

---

## 6. Unity ではこう見える

### Inspector での enum の表示

```csharp
public class Enemy : MonoBehaviour
{
    [SerializeField] EnemyState startState = EnemyState.Idle;
}
```

`[SerializeField]` を付けた `enum` フィールドは Inspector 上でメンバー名を選ぶドロップダウンになり、`int` の数値入力欄と違って番号を記憶する必要がなく未定義の数値も入力できません（第9章）。

### シーン・Prefab への保存形式とメンバー追加時の注意点

Unity のシリアライザーは Inspector で設定した `enum` の値をメンバー名ではなく **基底型の整数値** としてシーン（`.unity`）や Prefab（`.prefab`）に保存します。番号を明示していない `enum` の途中にメンバーを挿入すると、既存データの意味がずれます。

1. シーンの敵3体の `startState` を Inspector で `Chase`（整数値 `1`）に設定します
2. 後から `Idle` と `Chase` の間に `Patrol` を挿入します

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

3. シーンには整数値 `1` が保存されたままなので、3体は意図せず `Patrol` に変わります

このずれはコンパイルエラーにも警告にもなりません。Inspector で使う `enum` にメンバーを追加するときは末尾へ追記するか、第1節のように全メンバーの整数値を明示して既存番号を固定します。

### Update メソッド内での状態分岐

第4節の `Player` を Unity スクリプトにすると、`Tick` の代わりに毎フレーム呼ばれる `Update` と `Time.deltaTime`（前フレームからの経過秒数、第10章）を使います。

```csharp
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int maxHp = 3;
    [SerializeField] float invincibleTime = 2f;
    [SerializeField] SpriteRenderer spriteRenderer;

    PlayerState state;   // 初期値省略で 0（Normal）。[SerializeField] なしのため Inspector 非表示
    int hp;
    float timeInState;

    void Start() { hp = maxHp; }

    void Update()
    {
        timeInState += Time.deltaTime;
        switch (state)
        {
            case PlayerState.Normal:
            case PlayerState.Dead:
                break;
            case PlayerState.Invincible:
                spriteRenderer.enabled = (int)(timeInState / 0.1f) % 2 == 0;  // 0.1 秒ごとに点滅
                if (timeInState >= invincibleTime) { ChangeState(PlayerState.Normal); }
                break;
        }
    }

    // TakeDamage は第4節の Player と同様のため省略
    void ChangeState(PlayerState next)
    {
        state = next;
        timeInState = 0f;
        spriteRenderer.enabled = true;   // 非表示タイミングで無敵が終わっても消えたままにしない
    }
}
```

点滅のように「その状態にとどまる間ずっと繰り返す処理」は `Update` の `switch` に置き、表示復帰のように「遷移時に1回だけ行う処理」は `ChangeState` へ集約すると責務が分離されます。

### Animator への状態の受け渡し

Animator でアニメーションを切り替える際、`animator.SetInteger("State", (int)state);` のように `enum` の整数値を `int` パラメーターとして渡すことがあります。Animator 側の遷移条件は整数値で結ばれているため、前の小節と同様に途中のメンバー挿入で番号がずれると別のアニメーションが再生されます。

### Unity API で使われる enum

Unity の標準 API でも多数の `enum` が使われます（`rb` は `Rigidbody2D`、第12章）。知らない型名を見かけたら Unity スクリプトリファレンスでメンバー一覧を確認してください。

| コード | `enum` 型 | 意味 |
|---|---|---|
| `rb.AddForce(Vector2.up * 5f, ForceMode2D.Impulse);` | `ForceMode2D` | 力の加え方。`Impulse` は瞬間的に速度変化を与える（ジャンプ等） |
| `rb.bodyType = RigidbodyType2D.Kinematic;` | `RigidbodyType2D` | 物理演算の扱い。`Kinematic` は重力や衝突の外力で動かなくなる |
| `rb.constraints = RigidbodyConstraints2D.FreezeRotation;` | `RigidbodyConstraints2D` | `[Flags]` 付きの `enum`。`FreezeRotation` は回転を固定する |

---

## 7. 演習

節ごとの練習問題（`Practice.cs`）と章末の総合演習（`Exercises.cs`）の `TODO` を実装し、次のコマンドで採点します。すべて ✅ になれば完了です。

```bash
dotnet run -- p1   # 第1節の練習のみ（p1〜p5）
dotnet run -- p    # 練習問題すべて（practice も可）
dotnet run -- ex1  # 演習1のみ（ex1〜ex8）
dotnet run -- ex   # 総合演習すべて（exercises も可）
dotnet run         # 練習問題と総合演習のすべて
```

- クラス宣言行や、メソッド・プロパティの名前・引数・戻り値の型は変更しないでください
- 共通の `enum`（`EnemyState`・`Direction`・`ItemRarity`・`DoorState`・`TrapState`・`StatusEffect`）と `Item`・`GameRules`・`IDamageable`・`ITickable` は `Types.cs` に定義されています（編集不要）。距離や時間の定数は `GameRules.AttackRange` のように参照します

| 演習 | 難易度 | 内容 | 使う知識 |
|---|---|---|---|
| 1 | ★☆☆ 基礎 | 実行結果の予想 | 整数値・キャスト・`ToString`・既定値・大小比較（第1・2節） |
| 2 | ★☆☆ 基礎 | 状態を画面に出す文字列にする | `switch` 文／`switch` 式と未定義値の扱い（第3節） |
| 3 | ★☆☆ 基礎 | 向きを90度回す | `enum` と `int` のキャスト、`%`（第2節・第1章） |
| 4 | ★★☆ 標準 | 距離と HP から状態を決める | `enum`、`if` の判定順と境界値（第1節） |
| 5 | ★★☆ 標準 | 状態ごとの敵の数 | `Dictionary<EnemyState, int>` と未登録キーの扱い（第3章） |
| 6 | ★★☆ 標準 | 鍵のかかるドア | 状態遷移と失敗時の挙動、初期状態の設定（第4節） |
| 7 | ★★★ 応用・設計 | 一定の間隔で作動する罠 | 経過時間管理と状態遷移、`ITickable`（第4節・第6章） |
| 8 | ★★★ 応用・設計 | 警備兵の行動制御（敵 AI） | 距離・時間・ダメージによる状態遷移、`IDamageable`（本章全体・第6章） |

### 実装前の注意点（演習3〜6）

- **演習3（負の剰余）**: C# の `%` は C 言語と同様に左辺が負なら結果も負になります（`-1 % 4` は `-1`）。`TurnLeft(Direction.Up)` で `0 - 1` をそのまま `% 4` に渡すと未定義値 `(Direction)(-1)` がエラーなく返ってしまうため、負にならない計算にしてください。
- **演習4（境界値と優先順位）**: 「以下」は `<=`、「未満」は `<` です。境界は `hp <= 0`、`distance <= 1.5`、`distance <= 8` の3か所で、`hp = 0, distance = 1` のように複数条件を満たす場合は `Dead` を最優先にします。
- **演習5（`Dictionary` の未登録キー）**: `counts[state]++` は読み取りを伴うため、キーが未登録だと `KeyNotFoundException` が発生します。初回と2体目以降を `ContainsKey` で分けて扱ってください。
- **演習6（`DoorState` の既定値）**: `Types.cs` で `DoorState` の先頭（`0`）は `Closed` ですが、仕様の初期状態は `Locked` です。コンストラクタで明示的に初期化します。

### 演習6 で作るものが、ゲームの中でどう動くか

ダンジョンの鍵付きドア `Door` です。状態遷移表にない操作はすべて失敗とし、`State` を変えずに `false` を返します（呼び出し側が戻り値で効果音や鍵消費の有無を判断します）。複数の `Door` インスタンスは互いに独立して状態を持ちます。

| 今の状態 | 操作 | 次の状態 | 戻り値 |
|---|---|---|---|
| `Locked` | `Unlock()` | `Closed` | `true` |
| `Closed` | `Open()` | `Open` | `true` |
| `Open` | `Close()` | `Closed` | `true` |
| `Closed` | `Lock()` | `Locked` | `true` |
| 上記以外の組み合わせ | — | 変わりません | `false` |

| 時間 | 起きたこと | `State` | 戻り値 | 理由 |
|---|---|---|---|---|
| 0 秒 | ドアが置かれた（`new Door()`） | `Locked` | — | 初期状態で鍵がかかっている仕様 |
| 1 秒 | ドアを開けようとした（`Open()`） | `Locked` | `false` | 鍵がかかっているため開かない |
| 2 秒 | 鍵を使った（`Unlock()`） | `Closed` | `true` | 鍵が開くがドア自体は閉まったまま |
| 3 秒 | もう一度鍵を使った（`Unlock()`） | `Closed` | `false` | 開錠済みのため失敗し、鍵アイテムを消費せずに済む |
| 4 秒 | ドアを開けた（`Open()`） | `Open` | `true` | 閉まっていて鍵もかかっていないため開く |
| 5 秒 | 開いたまま鍵をかけようとした（`Lock()`） | `Open` | `false` | 開いたドアには施錠できない |
| 6 秒 | ドアを閉めた（`Close()`） | `Closed` | `true` | 開いているドアを閉める |
| 7 秒 | 鍵をかけた（`Lock()`） | `Locked` | `true` | 閉まっているドアに鍵をかける |

### 演習7 で作るものが、ゲームの中でどう動くか

床から一定間隔でトゲが出る罠 `Trap` です。状態は `Off` → `Warning`（作動前の 1 秒予告）→ `On` → `Off` → … の順に一方向で循環します。

| 状態 | とどまる時間 | `IsDangerous` | 画面で起きていること |
|---|---|---|---|
| `Off` | 2 秒 | `false` | トゲは引っ込んでおり安全に通り抜けられる |
| `Warning` | 1 秒 | `false` | 床が赤く光る（まだ安全だが間もなく作動） |
| `On` | 1.5 秒 | `true` | トゲが出ており触れるとダメージを受ける |

| 時間 | 起きたこと | `State` | 状態に入ってからの時間 | 理由 |
|---|---|---|---|---|
| 0 秒 | 罠が置かれた（`new Trap()`） | `Off` | 0 | 初期状態は `Off` |
| 1 秒 | `Tick(1)` | `Off` | 1 | `Off` は 2 秒続くため切り替わらない |
| 2 秒 | `Tick(1)` | `Warning` | 0 | 2 秒経過で `Warning` へ移り経過時間を 0 に戻す |
| 2.5 秒 | `Tick(0.5)` | `Warning` | 0.5 | `Warning` の途中で 0.5 秒経過 |
| 3 秒 | `Tick(0.5)` | `On` | 0 | 1 秒経過で `On` へ移り `IsDangerous` が `true` |
| 4 秒 | `Tick(1)` | `On` | 1 | `On` の途中で 1 秒経過 |
| 4.25 秒 | `Tick(0.25)` | `On` | 1.25 | `On` の途中で 1.25 秒経過 |
| 4.5 秒 | `Tick(0.25)` | `Off` | 0 | 1.5 秒経過で `Off` へ戻る |
| 9.5 秒 | `Tick(5)` | `Warning` | 0 | 大きな `deltaTime` でも 1 回の `Tick` の遷移は 1 回だけで、超過した 3 秒分は持ち越さない |
| 14.5 秒 | `Tick(5)` | `On` | 0 | 次の状態へ 1 回だけ切り替わる |
| 19.5 秒 | `Tick(5)` | `Off` | 0 | 次の状態へ 1 回だけ切り替わる |
| 21 秒 | `Tick(1.5)` | `Off` | 1.5 | 端数を持ち越していないため 1.5 秒となりまだ切り替わらない |

読み込み等で一時的に大きな `deltaTime` が渡された場合にも挙動を確定させるため、「1 回の `Tick` の遷移は多くても 1 回」と定めています。複数の `Trap` インスタンスは独立して時間を計測します。

### 演習8 で作るものが、ゲームの中でどう動くか

見張りをする警備兵 `Guard` です。近づくプレイヤーを追いかけ、近距離では 1 秒間剣を構えてから攻撃します（構えの間に離れれば回避できます）。定数は `GameRules`（`ChaseRange` = 8、`AttackRange` = 1.5、`AttackPrepTime` = 1）を参照し、`IDamageable` を実装します。

| 今の状態 | 起きたこと | 次の状態 | そのときにすること |
|---|---|---|---|
| `Idle` | `Tick` で `distance <= 8` | `Chase` | 追いかけ始める |
| `Idle` | 1 以上のダメージを受け `Hp` が残った | `Chase` | `Hp` を減らし気づいて追いかけ始める |
| `Chase` | `Tick` で `distance <= 1.5` | `Attack` | 攻撃準備時間を 0 から数え始める |
| `Chase` | `Tick` で `distance > 8` | `Idle` | 見失い待機へ戻る |
| `Attack` | `Tick` で `distance > 1.5` | `Chase` | 準備時間を 0 に戻し攻撃を取りやめる |
| `Attack` | `Tick` で `distance <= 1.5` | `Attack` のまま | 準備時間に `deltaTime` を足し、1 秒以上で `AttackCount++` して準備時間を 0 に戻す |
| `Chase`・`Attack` | 1 以上のダメージを受け `Hp` が残った | 変わりません | `Hp` を減らす |
| `Idle`・`Chase`・`Attack` | 1 以上のダメージを受け `Hp` が 0 になった | `Dead` | `Hp` を 0 にする（0 未満にしない） |
| どの状態でも | 0 以下のダメージを受けた | 変わりません | 何もしない |
| `Dead` | 何が起きても | `Dead` のまま | 何もしない |

| 時間 | 起きたこと | `State` | `Hp` | `AttackCount` | 攻撃準備時間 | 理由 |
|---|---|---|---|---|---|---|
| 0 秒 | 警備兵が出現（`new Guard()`） | `Idle` | 30 | 0 | 0 | コンストラクタで `Hp` が 30 |
| 0.5 秒 | `Tick(0.5, 10)` | `Idle` | 30 | 0 | 0 | 10 > 8 のため気づかない |
| 1 秒 | `Tick(0.5, 8)` | `Chase` | 30 | 0 | 0 | 8 以下に含まれるため追跡開始 |
| 1.5 秒 | `Tick(0.5, 5)` | `Chase` | 30 | 0 | 0 | 追跡を続ける |
| 2 秒 | `Tick(0.5, 1.5)` | `Attack` | 30 | 0 | 0 | 1.5 以下のため剣を構える（遷移した `Tick` では準備時間を進めない） |
| 2.5 秒 | `Tick(0.5, 1)` | `Attack` | 30 | 0 | 0.5 | 準備時間が 0.5 秒進む |
| 3 秒 | `Tick(0.5, 1)` | `Attack` | 30 | 1 | 0 | 1 秒に達し攻撃、準備時間を 0 に戻す |
| 3.75 秒 | `Tick(0.75, 1)` | `Attack` | 30 | 1 | 0.75 | 次の攻撃の準備を進める |
| 4.25 秒 | `Tick(0.5, 2)` | `Chase` | 30 | 1 | 0 | 離れたため攻撃を取りやめ 0.75 秒をリセット |
| 4.75 秒 | `Tick(0.5, 1)` | `Attack` | 30 | 1 | 0 | 再び攻撃範囲に入り剣を構える |
| 5.25 秒 | `Tick(0.5, 1)` | `Attack` | 30 | 1 | 0.5 | 0 から数え直しのためまだ攻撃しない |
| 5.75 秒 | `Tick(0.5, 1)` | `Attack` | 30 | 2 | 0 | 2 回目の攻撃 |
| 6.25 秒 | `Tick(0.5, 20)` | `Chase` | 30 | 2 | 0 | 1 回の `Tick` の遷移は 1 回だけのため `Idle` へ直接飛ばない |
| 6.75 秒 | `Tick(0.5, 20)` | `Idle` | 30 | 2 | 0 | `Chase` で距離が 8 より大きいため見失う |
| 7 秒 | `TakeDamage(0)` | `Idle` | 30 | 2 | 0 | 0 以下のダメージは無視 |
| 7 秒 | `TakeDamage(-3)` | `Idle` | 30 | 2 | 0 | 負のダメージで `Hp` は増えない |
| 7 秒 | `TakeDamage(5)` | `Chase` | 25 | 2 | 0 | 待機中に攻撃されたため追跡開始 |
| 8 秒 | `TakeDamage(100)` | `Dead` | 0 | 2 | 0 | `Hp` は 0 で止まり `Dead` へ移る |
| 9 秒 | `Tick(1, 1)` | `Dead` | 0 | 2 | 0 | 倒れた後は攻撃しない |

`Tick` で独立した `if` を上から並べると 1 回の `Tick` で 2 回遷移してしまうため、`switch (State)` で分岐してください。詰まったときは ❌ の出力を時間順の表と照合して状態変化を1行ずつ追い、解決しなければ `/hint ch07 練習N` または `/hint ch07 演習N` で段階的なヒントを確認してください。

---

## 8. よくあるエラー

| エラー | 意味 | よくある原因 |
|---|---|---|
| CS0266 | 型を暗黙的に変換できません | `EnemyState s = 2;` や `int n = state;` でキャストを省略している |
| CS0019 | その演算子をこの型の組み合わせには使えません | `state == 1` のように `enum` と `int` を直接比較している |
| CS0117 | 指定したメンバーが存在しません | `EnemyState.Chace` のような綴りミス |
| CS0103 | 指定した名前が見つかりません | `case Idle:` のように型名 `EnemyState.` を省いている |
| CS0163 | `case` の処理が次の `case` へ流れ落ちています | `case` 末尾の `break;` 忘れ（第2章） |
| CS8509（警告） | `switch` 式に未対応メンバーが残っています | `enum` にメンバーを追加した後のパターン足し忘れ（第3節） |
| CS8524（警告） | `switch` 式に未定義整数値を受けるパターンがありません | 定義済みメンバーは書いたが `_ =>` がない（第3節） |
| `SwitchExpressionException`（実行時） | `switch` 式で一致するパターンがありません | CS8509・CS8524 の警告を放置したまま未一致の値が渡された |
| `KeyNotFoundException`（実行時） | `Dictionary` に未登録のキーを読み出しました | 存在確認なしで `counts[state]++` を実行している（第3章） |

コンパイルが通るのに挙動がおかしい場合は、次を疑います。

- 遷移時に経過時間を `0` に戻し忘れ、次の状態が想定より早く終わっている（第4節）
- `switch` 文に新メンバーの `case` を足し忘れている（警告が出ず黙ってスキップされる、第3節）
- 複数の `bool` で状態を持ち、切り替え時に別の `bool` を `false` に戻し忘れている（第4節）
- 独立した `if` を並べたため、1 回の `Tick` や `Update` で状態が 2 回以上切り替わっている
- Unity の Inspector 用 `enum` の途中にメンバーを挿入し、保存済み整数値とずれている（第6節）
- `enum` フィールドを未初期化のままにし、仕様と異なる先頭メンバー（`0`）になっている（第1節）

---

## 9. 確認クイズ

演習がすべて ✅ になったら、実行せずに頭の中で答えを考えてから解答を開いてください。

**Q1.** 次のコードで `distance` が 1 フレーム目に `1`、2 フレーム目に `5`、3 フレーム目に `20` だったとき、各フレーム終了時の `isChasing`・`isAttacking` の値と距離 `20` での画面上の挙動を答えてください。

```csharp
bool isChasing, isAttacking;

void Update()
{
    float distance = /* プレイヤーまでの距離 */;
    if (distance <= 8f)   { isChasing = true; }
    if (distance <= 1.5f) { isAttacking = true; isChasing = false; }
    if (distance > 8f)    { isChasing = false; }
}
```

<details><summary>答え</summary>

| `distance` | `isChasing` | `isAttacking` | 理由 |
|---|---|---|---|
| 1 | `false` | `true` | 1 つ目の `if` で `isChasing = true` の後、2 つ目の `if` で `isAttacking = true`、`isChasing = false` |
| 5 | `true` | `true` | 1 つ目の `if` で `isChasing = true`。`isAttacking` は前フレームの `true` が残る |
| 20 | `false` | `true` | 3 つ目の `if` で `isChasing = false` になるが、`isAttacking` を戻す処理がない |

距離 `5` では追跡と攻撃が両方 `true` になり、距離 `20` でも `isAttacking` が `true` のまま残るため遠くのプレイヤーへ攻撃し続けます。`EnemyState state;` の1フィールドへ置き換えれば解消します（第4節）。
</details>

**Q2.**（Unity）最初 `EnemyState` は `{ Idle, Chase, Attack, Dead }` で、シーンには Inspector で `startState` を `Idle` にした敵A と `Attack` にした敵B があり、別スクリプトに未初期化の `EnemyState state;` があります。先頭へ `Stunned` を挿入して `{ Stunned, Idle, Chase, Attack, Dead }` と変えたとき、ゲーム開始時のそれぞれの値と修正方法を答えてください。

<details><summary>答え</summary>

| 値 | 変更前 | 変更後 | 理由 |
|---|---|---|---|
| 敵A の `startState` | `Idle`（`0`） | `Stunned` | シーンに保存された `0` が `Stunned` に対応するため（第6節） |
| 敵B の `startState` | `Attack`（`2`） | `Chase` | シーンに保存された `2` が `Chase` に対応するため |
| `EnemyState state;` | `Idle` | `Stunned` | 未初期化フィールドの既定値 `0` が `Stunned` になったため（第1節） |

`Stunned` は末尾へ追記するか、全メンバーに整数値を明示して既存番号を固定します。
</details>

**Q3.**（第6章の復習）次のコードの出力を答えてください（`EnemyState` は `Types.cs` の定義）。

```csharp
public class StateEnemy
{
    public EnemyState State { get; protected set; }
    public virtual string Label() { return State.ToString(); }
}
public class Ninja : StateEnemy
{
    public string Label() { return "？？？"; }
}
StateEnemy a = new Ninja();
Ninja b = new Ninja();
Console.WriteLine($"{a.Label()} {b.Label()}");
```

<details><summary>答え</summary>

`Idle ？？？` と表示されます。`State` は未初期化のため既定値 `0` の `Idle` になり（第1節）、`Ninja.Label` に `override` がないため隠ぺい（警告 CS0114）となって変数の型で呼び分けられます（第6章 第3節）。`StateEnemy` 型の `a` では `"Idle"`、`Ninja` 型の `b` では `"？？？"` が返ります。実行時の型で呼び分けるには `public override string Label()` に直します。
</details>

**Q4.** `EnemyState` の末尾に `Stunned` を追加しました。次の (A)〜(C) のうち新しく警告が出るものはどれですか。警告が出ないものは `Stunned` を渡したときどう動きますか。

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
float speed = state switch { EnemyState.Chase => 3.5f, EnemyState.Attack => 0.5f, _ => 0f };
// (C)
string icon = state switch { EnemyState.Idle => "…", EnemyState.Chase => "！", EnemyState.Attack => "⚔", EnemyState.Dead => "×", _ => "?" };
```

<details><summary>答え</summary>

3つとも新しい警告は出ません。(A) は `switch` 文のため警告が出ず `Stunned` では何もしません。(B) と (C) は `_` に一致してそれぞれ `0f`・`"?"` になります。`_ =>` があると新メンバーも吸収されて CS8509 が出ないため、メンバー追加時には関連する `switch` の `_` の結果が適切かを点検する必要があります。
</details>

**Q5.** `Off` 3 秒・`Warning` 1 秒・`On` 2.5 秒の仕様の罠を次のように書いたとき、実際の `On` は何秒続きますか。また、どう修正すべきですか。

```csharp
void Update()
{
    timer += Time.deltaTime;
    switch (state)
    {
        case TrapState.Off:     if (timer >= 3f)   { state = TrapState.Warning; timer = 0f; } break;
        case TrapState.Warning: if (timer >= 1f)   { state = TrapState.On; } break;
        case TrapState.On:      if (timer >= 2.5f) { state = TrapState.Off; timer = 0f; } break;
    }
}
```

<details><summary>答え</summary>

`On` は約 1.5 秒しか続きません。`Warning` → `On` で `timer = 0f;` を書き忘れているため、`On` 開始時点で `timer` が 1 秒のままになり、2.5 - 1 = 1.5 秒で `Off` へ戻ります。`ChangeState(TrapState next)` に `state = next; timer = 0f;` を集約し、全遷移を経由させれば書き忘れを防げます（第4節）。
</details>

---

## まとめ

- `enum`（列挙型）は名前付き整数定数の集合を表す値型で、`EnemyState.Chase` のように型名を付けて参照するため綴りミスをコンパイル時に検出できます
- 内部の整数型（基底型）は既定で `int` であり、番号省略時は先頭から 0・1・2… が割り当てられます。未初期化フィールドは整数値 `0` になるため、初期状態にしたいメンバーを先頭に置くかコンストラクタで明示的に初期化します
- `enum` と `int` の変換には明示キャストが必要で、キャスト時に定義済みメンバーかの検査は行われません。`ToString()` はメンバー名を返し、未定義整数値では数字の文字列を返します
- 処理分岐には `switch` 文、値の選択には `switch` 式を使います。`switch` 式では定義済みメンバー漏れで CS8509、未定義整数値の漏れで CS8524 の警告が出ますが、`switch` 文では警告が出ません
- 同時に1つしか成り立たない排他的な状態は1つの `enum` フィールドで管理し、状態遷移表で仕様を整理して遷移時の共通処理（経過時間リセットなど）を `ChangeState` へ集約します
- Unity の `[SerializeField]` 付き `enum` は Inspector でドロップダウン表示され、シーンや Prefab には基底型の整数値で保存されます。途中にメンバーを挿入すると保存値とずれるため、末尾追記か整数値の明示で固定します

次の第8章では **デリゲート・イベント・ラムダ** を扱います。警備兵が倒れたときにスコア加算・UI 更新・効果音再生を連動させたい場合、`Guard` の `ChangeState` に直接書くと各クラスへ依存して再利用できなくなります。第8章では、`Guard` は「倒れた」と通知を出すだけにとどめ、受け取り側が処理を登録する仕組み（イベント）を学びます。
