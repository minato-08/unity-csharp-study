# 第1章 変数・型・計算・メソッドの入口

## この章のゴール

- 変数を作って、値を入れたり書き換えたりできる
- `int` `float` `bool` `string` を使い分けられる
- 「整数の割り算で小数が消える」罠を知っている
- 「入力を受け取って、計算して、結果を返す」メソッドを読めて、中身を書ける

ゲームで言うと、HP・スコア・タイマー・移動量を扱えるようになる章。

---

## 1. プログラムは上から1行ずつ実行される

```csharp
int hp = 100;
hp = hp - 30;
Console.WriteLine(hp);
```

| 行 | 書いてあること | 起きること |
|---|---|---|
| 1 | `int hp = 100;` | `hp` という名前の「整数を入れる箱」を作り、100 を入れる |
| 2 | `hp = hp - 30;` | 右側を先に計算する（今の hp は 100 なので 100 − 30 = 70）。その結果 70 を hp に入れ直す |
| 3 | `Console.WriteLine(hp);` | hp の中身（70）を画面に表示する |

覚えておくこと:

- 1文の終わりには必ず `;`（セミコロン）。忘れるとエラーになる
- `=` は「等しい」ではなく「**右の値を左の箱に入れる**」という命令。だから `hp = hp - 30;` は数学的には変でも、プログラムとしては正しい
- 2行目は「右を計算してから、左に入れる」の順番

---

## 2. 変数と型

**変数** は名前の付いた箱。**型** は箱の形で、何を入れられるかを決める。

| 型 | 入るもの | 例 | ゲームでの使い道 |
|---|---|---|---|
| `int` | 整数 | `100`, `-5`, `0` | HP、スコア、残機、所持金 |
| `float` | 小数 | `3.5f`, `0.1f` | 移動速度、位置、時間、割合 |
| `bool` | `true` か `false` | `true` | 生きているか、地面にいるか、ポーズ中か |
| `string` | 文字列 | `"Minato"` | 名前、メッセージ |

```csharp
int score = 0;
float speed = 5.5f;
bool isGrounded = true;
string playerName = "Minato";
```

1行目を分解すると:

| 部分 | 意味 |
|---|---|
| `int` | 箱の型。「整数用の箱を作る」 |
| `score` | 箱の名前。自分で決める |
| `= 0` | 最初に入れる値（初期値） |
| `;` | 文の終わり |

### float の `f` について

`5.5` とだけ書くと、C# は `double` という別の小数型だと解釈する。`float` の箱に `double` は入れられないのでエラーになる。

```csharp
float speed = 5.5;   // エラー CS0664
float speed = 5.5f;  // OK
```

Unity は基本的に `float` を使う（位置も速度も時間も float）。小数を書くときは **`f` を付ける癖** をつける。

### 型が違うものは入らない

```csharp
int hp = 100;
hp = "たくさん";  // エラー: string を int の箱には入れられない
hp = 3.5f;        // エラー: float を int に入れると小数部分が消えるので、C# は勝手にやってくれない
```

C# は「型にうるさい」言語。面倒に見えるが、間違いを実行前に教えてくれるので、ゲームを動かしてから壊れるより助かる。

### 宣言と代入を分けることもできる

```csharp
int lives;      // 箱だけ作る（宣言）
lives = 3;      // あとで値を入れる（代入）
```

ただし、値を入れる前に使おうとするとエラー（CS0165）になる。

### 名前の付け方

- 変数名はローカル変数なら `camelCase`（最初は小文字、単語の区切りを大文字）: `currentHp`, `moveSpeed`, `isGrounded`
- bool は `is〜` `has〜` `can〜` で始めると読みやすい: `isDead`, `hasKey`, `canJump`
- `a` や `x2` のような意味のない名前は避ける。AI が書いたコードを後で読むときも、名前が読解の一番の手がかりになる

---

## 3. 計算（演算子）

| 演算子 | 意味 | 例 | 結果 |
|---|---|---|---|
| `+` | 足す | `10 + 3` | `13` |
| `-` | 引く | `10 - 3` | `7` |
| `*` | 掛ける | `10 * 3` | `30` |
| `/` | 割る | `10 / 3` | `3`（注意！下で説明） |
| `%` | 割った余り | `10 % 3` | `1` |

### 省略形

ゲームでは「今の値を少し変える」場面がとても多いので、短く書ける。

| 省略形 | 同じ意味 | 使う場面 |
|---|---|---|
| `hp -= 10;` | `hp = hp - 10;` | ダメージ |
| `score += 50;` | `score = score + 50;` | スコア加算 |
| `speed *= 2f;` | `speed = speed * 2f;` | 速度2倍 |
| `combo++;` | `combo = combo + 1;` | コンボ数を1増やす |
| `lives--;` | `lives = lives - 1;` | 残機を1減らす |

### 割り算の罠（重要）

**整数 ÷ 整数 の結果は整数になり、小数部分は切り捨てられる。**

```csharp
int currentHp = 50;
int maxHp = 100;
float ratio = currentHp / maxHp;   // ratio は 0.5 ではなく 0 になる！
```

何が起きているか:

1. 右側の `currentHp / maxHp` が先に計算される
2. 両方 `int` なので、計算も整数で行われる → 50 ÷ 100 = 0.5 → 小数を捨てて **0**
3. その 0 が float の箱に入る → `0f`

HP バーが常に空っぽになるバグの典型的な原因。直すには、計算する前にどちらかを float にする。

```csharp
float ratio = (float)currentHp / maxHp;   // 0.5f
```

`(float)` は **キャスト** と呼ばれ、「この値を float として扱って」という指示。片方が float なら、計算全体が float で行われる。

### `%`（余り）の使い道

- 秒 → 分と秒: `125 / 60` は `2`（分）、`125 % 60` は `5`（秒）
- 偶数判定: `n % 2` が 0 なら偶数
- 繰り返し: `index % 4` は 0,1,2,3,0,1,2,3… と回る（アニメーションのコマ送りなど）

---

## 4. 文字列

### つなげる

```csharp
string name = "Minato";
string message = "ようこそ、" + name + "さん";
```

### 文字列補間（こっちを主に使う）

`$` を先頭に付けると、`{ }` の中に変数や計算を直接書ける。

```csharp
int level = 3;
string tag = $"{name} Lv.{level}";       // "Minato Lv.3"
string info = $"次のレベルまで {100 - 40}"; // "次のレベルまで 60"
```

| 部分 | 意味 |
|---|---|
| `$` | 「この文字列の中の `{ }` は計算して埋め込んで」という印 |
| `"..."` | 文字列 |
| `{name}` | 変数 name の中身がここに入る |

### 書式指定

`{ }` の中で `:` の後に書式を付けられる。

```csharp
int m = 2;
$"{m:00}"      // "02"   … 2桁になるよう0で埋める
float t = 3.14159f;
$"{t:0.0}"     // "3.1"  … 小数1桁
$"{t:F2}"      // "3.14" … 小数2桁
```

タイマー表示（`02:05`）やスコア表示（`000150`）で使う。

---

## 5. 比較と bool

比較の結果は `bool`（`true` / `false`）になる。

| 演算子 | 意味 | 例 | 結果 |
|---|---|---|---|
| `==` | 等しい | `hp == 0` | hp が 0 なら true |
| `!=` | 等しくない | `hp != 0` | |
| `>` `<` | より大きい / 小さい | `hp > 0` | |
| `>=` `<=` | 以上 / 以下 | `gold >= price` | |

```csharp
int hp = 30;
bool isAlive = hp > 0;   // true
```

右側の `hp > 0` が計算されて `true` になり、それが isAlive に入る。`if` を使わなくても bool は作れる。

`=`（代入）と `==`（比較）は別物。混ぜるとエラーかバグになる。

`if` での使い方は第2章で。

---

## 6. メソッドの入口

**メソッド** は「入力を受け取って、処理をして、結果を返す」ひとまとまりの命令。数学の関数 f(x) に近い。

演習で書くのはこの形。

```csharp
public static int AddScore(int currentScore, int points)
{
    return currentScore + points;
}
```

| 部分 | 意味 |
|---|---|
| `public static` | 今はお決まりの書き出しと思っておく（第4章で説明） |
| `int`（1つ目） | **戻り値の型**。このメソッドは最後に int を返す |
| `AddScore` | メソッドの名前。メソッド名は `PascalCase`（先頭も大文字） |
| `(int currentScore, int points)` | **引数**（ひきすう）。呼び出す側から受け取る値。型と名前のペアをカンマで並べる |
| `{ ... }` | メソッドの中身 |
| `return currentScore + points;` | 計算して、その結果を呼び出し元に返す。`return` に来た時点でメソッドは終わる |

呼び出す側はこう書く。

```csharp
int newScore = AddScore(100, 50);   // newScore は 150
```

1. `AddScore` に 100 と 50 を渡す
2. メソッドの中で `currentScore` が 100、`points` が 50 になる
3. `return 100 + 50;` で 150 が返る
4. 返ってきた 150 が `newScore` に入る

### 引数は「コピー」で届く

```csharp
public static int TakeDamage(int hp, int damage)
{
    hp -= damage;
    return hp;
}
```

この中で `hp` を書き換えても、呼び出した側の変数は変わらない（値がコピーされて渡されるから）。だから結果を `return` で返して、呼び出し側で受け取る必要がある。この「コピーで届く／届かない」の話は第5章（値型と参照型）で詳しくやる。Unity でつまずく大きなポイントの一つ。

### 戻り値がないメソッド

何も返さないメソッドは、戻り値の型に `void` と書く。

```csharp
void Update()
{
    // 毎フレーム呼ばれる。何も返さない
}
```

Unity の `Start()` や `Update()` は全部 `void` のメソッド。

---

## 7. Unity ではこう見える（先取り）

今の段階で読めるところだけ読んでみる。読めない部分は今は飛ばしてOK。

```csharp
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    int hp = 100;
    bool isAlive = true;

    void Update()
    {
        float x = transform.position.x;
        x = x + moveSpeed * Time.deltaTime;
        // （本当はこの x を位置に戻す処理が要る。第11章でやる）
    }

    public void TakeDamage(int damage)
    {
        hp -= damage;
        isAlive = hp > 0;
    }
}
```

| 行 | この章の知識で読むと |
|---|---|
| `[SerializeField] float moveSpeed = 5f;` | float の変数 moveSpeed を作り、5 を入れる。`[SerializeField]` は「Unity の Inspector に表示して、エディタから数値を変えられるようにする」印（第9章） |
| `int hp = 100;` | 整数の変数 hp に 100 |
| `bool isAlive = true;` | bool の変数 |
| `void Update()` | 何も返さないメソッド。Unity が毎フレーム自動で呼ぶ（第10章） |
| `x = x + moveSpeed * Time.deltaTime;` | 演習9 と同じ計算。`Time.deltaTime` は「前のフレームから何秒たったか」 |
| `public void TakeDamage(int damage)` | 引数 damage を受け取り、何も返さないメソッド |
| `hp -= damage;` | 演習3 と同じ |
| `isAlive = hp > 0;` | 演習8 と同じ |

`public class Player : MonoBehaviour` や `transform.position` は第4章・第9章以降で読めるようになる。

---

## 8. 演習

```bash
dotnet run
```

最初はほとんど ❌ になる（`AddScore(0, 0)` のように、仮の `return 0;` でもたまたま正解になる問題は ✅ になる）。`Exercises.cs` の `TODO` の行を書き換えて、もう一度 `dotnet run`。全部 ✅ になれば完了。

詰まったら:

1. ❌ の行に出る「あなたの答え」と「正解」を見比べる
2. この README の該当する節を読み直す
3. それでもダメなら Claude Code で `/hint ch01 演習○`

---

## 9. よくあるエラー

`dotnet run` で赤い文字が出たときは、`error CSxxxx` の番号とメッセージを見る。`Exercises.cs(25,9)` のような表示は「25行目の9文字目」。

| エラー | 意味 | よくある原因 |
|---|---|---|
| CS1002 | `;` がない | 行末のセミコロン忘れ |
| CS0029 | 型を変換できない | `int` の箱に `string` を入れようとした |
| CS0266 | 暗黙に変換できない | `int` の箱に `float` を入れようとした。キャストが要る |
| CS0664 | double を float にできない | 小数に `f` を付け忘れた |
| CS0165 | 未代入の変数を使った | 宣言だけして値を入れる前に使った |
| CS0103 | その名前は存在しない | 変数名のタイプミス、大文字小文字の違い（`hp` と `Hp` は別物） |
| CS0161 | すべての経路で値を返していない | `return` を消してしまった |

---

## 10. 確認クイズ

演習が全部 ✅ になったら、実行せずに頭の中で答えを出してから開く。

**Q1.** 最後の `a` の値は？

```csharp
int a = 10;
a += 5;
a = a * 2;
a--;
```

<details><summary>答え</summary>

29。10 → 15 → 30 → 29。

</details>

**Q2.** `result` の値は？

```csharp
int kills = 7;
int deaths = 2;
float result = kills / deaths;
```

<details><summary>答え</summary>

3（`3f`）。int ÷ int なので 3.5 の小数が切り捨てられる。正しく 3.5 を得るには `(float)kills / deaths`。

</details>

**Q3.** 画面に何が表示される？

```csharp
int coins = 3;
Console.WriteLine($"コイン: {coins * 100:0000}");
```

<details><summary>答え</summary>

`コイン: 0300`。`{ }` の中で計算されて 300、書式 `0000` で4桁に0埋め。

</details>

**Q4.** 次のコードの問題は？

```csharp
public static void Heal(int hp, int amount)
{
    hp += amount;
}

int playerHp = 50;
Heal(playerHp, 30);
// playerHp は 80 になってほしい
```

<details><summary>答え</summary>

playerHp は 50 のまま。引数はコピーで届くので、メソッドの中で hp を増やしても playerHp は変わらない。`int` を返すようにして `playerHp = Heal(playerHp, 30);` と受け取る必要がある。

</details>

**Q5.** 敵が 1 秒で 3 マス進むようにしたい。60fps のゲームで、1フレームあたり何マス進めればいい？ また、なぜ Unity では `speed * Time.deltaTime` と書くのか？

<details><summary>答え</summary>

3 ÷ 60 = 0.05 マス。ただし実際のゲームはフレームレートが一定とは限らない（重い場面で30fpsに落ちるなど）。毎フレーム「速さ × 前のフレームからの経過秒数」だけ進めれば、フレームレートが変わっても1秒あたりの移動量は同じになる。それが `Time.deltaTime` を掛ける理由。

</details>

---

## まとめ

- 変数 = 名前付きの箱。型 = 箱の形。`int` `float` `bool` `string`
- `=` は代入。右を計算してから左に入れる
- 小数には `f`。int ÷ int は切り捨て、必要なら `(float)` でキャスト
- `$"..."` で文字列に値を埋め込む
- 比較の結果は bool
- メソッドは「引数を受け取り、`return` で返す」。引数はコピーで届く

次の第2章では `if` と `switch` を使って、「HP が 0 以下なら死亡」「防御が攻撃より高いならダメージは 1」のような **ルール** を書く。
