# 第3章 繰り返しとコレクション（for / foreach / 配列 / List / Dictionary）

## 目次

- [この章のゴール](#この章のゴール)
- [0. C との違い](#0-c-との違い)
- [1. 配列](#1-配列)
- [2. for 文による繰り返し](#2-for-文による繰り返し)
  - [終了条件の境界（`<` と `<=` の違い）](#終了条件の境界-と--の違い)
  - [末尾から先頭への反復](#末尾から先頭への反復)
- [3. foreach 文による反復](#3-foreach-文による反復)
  - [for と foreach の使い分け](#for-と-foreach-の使い分け)
- [4. while / break / continue](#4-while--break--continue)
- [5. ループの基本パターン](#5-ループの基本パターン)
  - [合計と計数](#合計と計数)
  - [最大値を探す](#最大値を探す)
  - [条件に合う要素の位置を探す](#条件に合う要素の位置を探す)
- [6. 配列を作って返す](#6-配列を作って返す)
  - [配列の代入と引数渡しの挙動](#配列の代入と引数渡しの挙動)
- [7. List（要素数を変えられるコレクション）](#7-list要素数を変えられるコレクション)
  - [List の主な操作](#list-の主な操作)
  - [配列と List の使い分け](#配列と-list-の使い分け)
- [8. Dictionary（キーと値の対応表）](#8-dictionaryキーと値の対応表)
  - [未登録キーの扱いと TryGetValue](#未登録キーの扱いと-trygetvalue)
- [9. ループ中の List からの要素削除](#9-ループ中の-list-からの要素削除)
  - [失敗する2つの書き方](#失敗する2つの書き方)
  - [安全に削除する2つの方法](#安全に削除する2つの方法)
- [10. Unity ではこう見える（先取り）](#10-unity-ではこう見える先取り)
- [11. 総合演習](#11-総合演習)
  - [演習8 の LongestCombo の状態変化](#演習8-の-longestcombo-の状態変化)
  - [演習9 の NearestAlive の探索手順](#演習9-の-nearestalive-の探索手順)
- [12. よくあるエラー](#12-よくあるエラー)
- [13. 確認クイズ](#13-確認クイズ)
- [まとめ](#まとめ)

## この章のゴール

フィールド上の全敵の更新、最も近い敵の探索、価格表からの計算といった「複数のデータをまとめて扱う処理」を書くため、次の5点を目指します。

- 配列を生成し、要素の読み書きと長さの取得ができる
- `for` 文と `foreach` 文を使い分け、複数の要素に対する反復処理を読み書きできる
- 合計、計数、最大値の探索、条件に合う要素の位置の探索という4つの基本パターンを実装できる
- 要素数が変化するデータを `List<T>` で、キーと値の対応を `Dictionary<TKey, TValue>` で扱える
- ループの中で `List<T>` から要素を削除するときに起きる問題と、その回避方法を説明できる

---

## 0. C との違い

`for`、`while`、`break`、`continue` の構文と実行順序は C と同じです。一方で、配列の実行時の仕組みと、`foreach`・`List<T>`・`Dictionary<TKey, TValue>` が標準で備わっている点が C とは異なります。

| 比べる点 | C | C# |
|---|---|---|
| 配列の長さ | 別変数で管理するか `sizeof` で計算 | 配列自身が保持し、`scores.Length` で取得 |
| 範囲外アクセス（長さ5で `a[10]` など） | 止まらず配列外メモリを読み書き（未定義動作） | 実行時に境界検査し、`IndexOutOfRangeException` で停止 |
| 確保直後の値 | `malloc` の領域は不定値 | 型ごとの**既定値**で初期化（`int` は `0`、`bool` は `false`、参照型は `null`） |
| `=` による配列の代入 | 不可 | 可能。要素はコピーされず同じ配列を指す（第5章で詳述） |
| 全要素の走査 | `for` で添字を回す | `for` に加え `foreach` を使える |
| 可変長の配列 | `realloc` で手動管理 | `List<T>` が内部の配列を自動拡張 |
| キーと値の対応表 | ハッシュ表などを自作 | `Dictionary<TKey, TValue>` が標準で利用可 |

C の配列は連続メモリと先頭アドレスの組み合わせにすぎず実行時に長さを検査しませんが、C# の配列はアクセスごとに範囲を検査して例外で止めるため、配列外メモリを気づかずに破壊する事故が起きません。

---

## 1. 配列

**配列**は、同じ型の要素を固定長で連続して保持するデータ構造です。生成時に決めた要素数は後から変更できません。

```csharp
int[] hps = new int[3];                 // 長さ 3 の配列（全要素が既定値 0）
int[] init = { 100, 80, 50 };           // 配列初期化子（変数宣言時は型名を省略可）
int[] init2 = new int[] { 100, 80, 50 };// メソッド引数や再代入時は new int[] が必要
string[] items = { "剣", "盾", "薬" };
```

C の `int hps[3]` と異なり、`[]` は変数名ではなく型名の後ろ（`int[]`）に付けます。長さ `0` の `new int[0]`（`new int[] { }`）も有効な空配列になります。`{ 100, 80, 50 }` のように `new int[]` を省略できるのは左辺に型が明示されている変数宣言時に限られ、メソッド引数（`TotalDamage(new int[] { 12, 8, 25 })`）や再代入では型を確定させるため `new int[]` を付けます。

```csharp
int[] hps = { 100, 80, 50 };
int first = hps[0];                 // 100（インデックスは C と同じく 0 始まり）
hps[2] = 0;                         // 2番目を 0 に書き換える → { 100, 80, 0 }
int count = hps.Length;             // 3（要素数）
int last = hps[hps.Length - 1];     // 0（末尾の要素）
```

長さ `3` の配列で有効なインデックスは `0`、`1`、`2` のみです。`hps[3]` や `hps[-1]`、空配列（`Length == 0`）への `arr[0]` は実行時に `IndexOutOfRangeException` で停止します。

> **練習（第1節）**: `Practice.cs` の練習1（配列の宣言・読み書き・`Length`）を解き、`dotnet run -- p1` で確認してください。

---

## 2. for 文による繰り返し

`for` 文は、初期化・継続条件・更新の3つを1か所にまとめて記述する反復構文です（書き方と実行順序は C と同じです）。

```csharp
int[] hps = { 100, 80, 50 };
for (int i = 0; i < hps.Length; i++)
{
    Console.WriteLine($"{i}番目の敵: HP {hps[i]}");
}
```

開始前に `int i = 0` を1回実行し、各周の前に `i < hps.Length` を判定して本体を実行、終了後に `i++` を実行します。長さ `3` の配列では `i` が `0`・`1`・`2` の3周で本体が動き、`i` が `3` になった時点で `3 < 3` が `false` となり終了します。

### 終了条件の境界（`<` と `<=` の違い）

```csharp
for (int i = 0; i <= hps.Length; i++)   // i が 3 のときも本体を実行してしまう
```

継続条件に `<=` を書くと、`i` が `3` の時点でも `3 <= 3` が `true` となり、存在しない `hps[3]` へアクセスして `IndexOutOfRangeException` が発生します。先頭から全要素を走査する継続条件は **`i < 配列.Length`** と書きます。

### 末尾から先頭への反復

後ろから先頭へ走査するときは、末尾の `Length - 1` から始めて `i >= 0` の間 `i--` で減らします。

```csharp
for (int i = hps.Length - 1; i >= 0; i--)
{
    Console.WriteLine(hps[i]);   // 50, 80, 100 の順に出力
}
```

空配列（`Length == 0`）では `i` の初期値が `-1` となり、最初の判定 `-1 >= 0` が `false` になるため本体は1回も実行されません。この逆順の反復は第9節の `List` 削除で使います。

> **練習（第2節）**: `Practice.cs` の練習2（`for` 文 — 順方向・逆順）を解き、`dotnet run -- p2` で確認してください。

---

## 3. foreach 文による反復

`foreach` 文は、配列やコレクションの全要素を先頭から1つずつ取り出して処理する反復構文です。インデックスや終了条件を書かずに済むため境界ミスが起きません。

```csharp
int[] hps = { 100, 80, 50 };
foreach (int hp in hps)
{
    Console.WriteLine(hp);   // 100, 80, 50 の順に出力
}
```

`int hp` が要素を受け取る**反復変数**（iteration variable）、`in hps` が取り出し元です。C# の仕様上、反復変数は読み取り専用であり、本体内で `hp = 0;` のように代入するとコンパイルエラー（CS1656）になります。さらに `int` のような値型の配列では `hp` に要素のコピーが入るため、仮に代入できても元の配列は変わりません。要素自体を書き換える場合は、`for` 文で `hps[i] = 0;` とインデックス経由で代入します。

### for と foreach の使い分け

| やりたいこと | 使う構文 |
|---|---|
| 全要素を先頭から順に読むだけ（合計、表示、計数など） | `foreach` |
| 配列や `List` の要素そのものを書き換える | `for`（`hps[i] = ...;`） |
| インデックスを使う、または2つの配列を同じ番号で読む | `for` |
| 逆順・途中から・1つおきに回す | `for` |

> **練習（第3節）**: `Practice.cs` の練習3（`foreach` 文）を解き、`dotnet run -- p3` で確認してください。

---

## 4. while / break / continue

`while` 文は条件式が `true` である間ずっと本体を繰り返します。反復回数が事前に決まっていない処理に使い、最初から条件が `false` なら本体は1回も実行されません。

```csharp
int hp = 100;
int turn = 0;
while (hp > 0)
{
    hp -= 30;
    turn++;
}
// 終了後: hp は -20、turn は 4
```

条件が `true` のまま変化しないと無限ループになります。Unity ではスクリプトがエディタと同じメインスレッドで動くため、無限ループが起きるとエディタ全体が応答を停止します。継続条件が確実に `false` へ到達するかを確認してください。

ループの途中制御には C と同じ `break` と `continue` を使います。

| キーワード | 動作 |
|---|---|
| `break;` | 最も内側のループを直ちに終了し、ループの次の文へ進む |
| `continue;` | 現在の周の残りを飛ばして次の周へ進む（`for` 文では `i++` を実行してから条件判定へ移る） |

```csharp
foreach (int hp in hps)
{
    if (hp <= 0)
    {
        continue;   // 倒れている敵は表示を飛ばして次へ
    }
    Console.WriteLine($"生きている敵: HP {hp}");
}
```

> **練習（第4節）**: `Practice.cs` の練習4（`while` / `break` / `continue`）を解き、`dotnet run -- p4` で確認してください。

---

## 5. ループの基本パターン

配列やコレクションを扱う処理の多くは、次の4パターンの組み合わせで構成されます。いずれも、**途中の結果を保持する変数をループの前に宣言する**点が共通します。

### 合計と計数

```csharp
// 合計を求める
int total = 0;
foreach (int s in scores)
{
    total += s;
}

// 条件に合う要素を数える
int count = 0;
foreach (string item in items)
{
    if (item == "薬")
    {
        count++;
    }
}
```

`int total = 0;` や `int count = 0;` をループの中に書くと、1周ごとに新しい変数が `0` で作り直され前の周の結果が引き継がれません。必ずループの外側で初期化します。

### 最大値を探す

```csharp
int best = scores[0];
foreach (int s in scores)
{
    if (s > best)
    {
        best = s;
    }
}
```

`best` の初期値を `0` にすると、すべて負の数の配列（`{ -5, -2 }`）でどの要素も `0` を超えず、配列に含まれない `0` が残ってしまいます。先頭要素 `scores[0]` で初期化すれば値の範囲によらず配列内で比較できます。ただし `scores[0]` を読めるのは要素が1つ以上ある場合に限るため、空配列が渡されうるメソッドではループ前に `scores.Length == 0` を判定します。

### 条件に合う要素の位置を探す

```csharp
for (int i = 0; i < items.Length; i++)
{
    if (items[i] == "盾")
    {
        return i;   // 最初に見つかった時点でメソッドを終了
    }
}
return -1;          // 全要素で見つからなかった場合だけ実行
```

何番目の要素かを返すため `for` を使い、一致した瞬間に `return i;` で抜けることで、重複があっても先頭に最も近いインデックスを返します。未発見の戻り値 `-1` は有効なインデックス（`0` 以上）と重ならないため広く定着した慣習です。

> **練習（第5節）**: `Practice.cs` の練習5（ループの基本パターン）を解き、`dotnet run -- p5` で確認してください。

---

## 6. 配列を作って返す

メソッド内で新しい配列を生成し、戻り値として返すこともできます（練習6・総合演習4で使用）。

```csharp
public static int[] Doubled(int[] values)
{
    int[] result = new int[values.Length];   // 引数と同じ長さの新しい配列を確保
    for (int i = 0; i < values.Length; i++)
    {
        result[i] = values[i] * 2;
    }
    return result;
}
```

### 配列の代入と引数渡しの挙動

配列を別の変数へ代入したときの動作は、`int` のような数値の代入とは異なります。

```csharp
int[] a = { 1, 2, 3 };
int[] b = a;
b[0] = 99;
Console.WriteLine(a[0]);   // 99
```

`int[] b = a;` では要素がコピーされず、`a` と `b` は**メモリ上の同じ1つの配列**を指します（C の `int *b = a;` に対応）。メソッドの引数へ配列を渡した場合も同じ仕組みで、コピーされるのはメモリ上の位置を示す値（第5章で**参照**と呼びます）だけであり、メソッド内で `values[0]` を書き換えると元の配列も書き換わります。練習6や総合演習4で「新しい配列を作って返す」と指定しているのは、呼び出し元の配列を破壊しないためです（値型と参照型の詳細は第5章）。

> **練習（第6節）**: `Practice.cs` の練習6（配列を作って返す）を解き、`dotnet run -- p6` で確認してください。

---

## 7. List（要素数を変えられるコレクション）

`List<T>` は `System.Collections.Generic` 名前空間に定義された可変長コレクションです。内部の配列が容量不足になるとより大きな配列を自動で確保してコピーするため、敵の増減やインベントリのように要素数が実行時に変わるデータに向きます。

```csharp
using System.Collections.Generic;   // List と Dictionary を使うために先頭へ書く

List<int> hps = new List<int>();    // 空の List を生成（末尾の () が必要）
hps.Add(100);
hps.Add(80);
hps.Add(50);                        // [100, 80, 50]
List<string> bag = new List<string> { "剣", "盾" };   // コレクション初期化子
```

`< >` に任意の要素型を指定でき（`List<string>`、`List<float>` など）、この指定を**型引数**、型を引数のように扱う仕組みを**ジェネリクス**と呼びます。

### List の主な操作

| 書き方 | 意味 | `[100, 80, 50]` に対する結果 |
|---|---|---|
| `hps.Count` | 現在の要素数（配列の `Length` に相当） | `3` |
| `hps[1]` / `hps[1] = 70;` | `1` 番目の要素を読む／書き換える | `80` / `[100, 70, 50]` |
| `hps.Add(30);` | 末尾に要素を追加 | `[100, 80, 50, 30]` |
| `hps.RemoveAt(0);` | `0` 番目の要素を削除し後ろを前へ詰める | `[80, 50]` |
| `hps.Remove(80);` | 最初の `80` を削除し成否を `bool` で返す | `[100, 50]` |
| `hps.Contains(50)` | `50` が含まれるかを `bool` で返す | `true` |
| `hps.Clear();` | 全要素を削除して要素数 `0` にする | `[]` |

配列の `Length` と `List<T>` の `Count` を取り違えるとコンパイルエラー（CS1061）になり、`List<T>` の範囲外アクセスでは `ArgumentOutOfRangeException` が送出されます。反復は配列と同じく `foreach (int hp in hps)` や `for (int i = 0; i < hps.Count; i++)` で書けます。

### 配列と List の使い分け

| データの性質 | 適した型 |
|---|---|
| 要素数が固定（出現地点、曜日、装備スロットなど） | 配列（Unity の Inspector 設定でも多用） |
| 実行中に要素数が増減（現在いる敵、インベントリ、飛んでいる弾など） | `List<T>` |

> **練習（第7節）**: `Practice.cs` の練習7（`List<T>` の基本操作）を解き、`dotnet run -- p7` で確認してください。

---

## 8. Dictionary（キーと値の対応表）

`Dictionary<TKey, TValue>` は、一意なキーと値の組を保持するハッシュ表ベースのコレクション型です。`"薬"` のような任意のキーで値を取り出せるため、「商品名 → 値段」「アイテム名 → 個数」の表現に適します。

```csharp
Dictionary<string, int> prices = new Dictionary<string, int>();
prices["薬"] = 50;      // 未登録キーなら新規登録、登録済みなら上書き
prices["剣"] = 300;
int p = prices["剣"];   // 300

// コレクション初期化子と var（右辺からコンパイル時に型を決定する型推論）
var stock = new Dictionary<string, int>
{
    { "薬", 3 },
    { "盾", 1 },
};
```

`var` は実行時に型が変わる仕組みではなく、コンパイル時点で `Dictionary<string, int>` 型に確定します。型名が長いときの重複を避ける目的で使います。

全要素を走査するときも `foreach (var pair in prices)` を使い、`pair.Key` と `pair.Value` で取り出します（正式型名は `KeyValuePair<string, int>`）。なお、**取り出す順序は仕様として保証されていない**（削除と再追加で登録順からずれます）ため、順序を保つデータには `List<T>` を使います。

### 未登録キーの扱いと TryGetValue

未登録キーを `prices["弓"]` のように `[ ]` で読むと実行時に `KeyNotFoundException` で停止するため、存在しない可能性があるキーは事前に確認します。

```csharp
// 方法1: ContainsKey で確認してから読む（同じキーを2回検索）
if (prices.ContainsKey("弓"))
{
    int p = prices["弓"];
}

// 方法2: TryGetValue で存在確認と取得を1回の検索で行う（標準的）
if (prices.TryGetValue("弓", out int price))
{
    Console.WriteLine(price);
}
```

`TryGetValue` はキーがあれば `out` 引数 `price` に値を代入して `true` を返し、未登録なら既定値（`int` は `0`）を代入して `false` を返します。検索が1回で済むため実務の C# や Unity では方法2が標準です。`out` は C のポインタ渡し（`scanf("%d", &x)` や `bool try_get(const char *k, int *out)`）に対応し、C# ではメソッド終了前の代入をコンパイラが強制します。

> **練習（第8節）**: `Practice.cs` の練習8（`Dictionary<TKey, TValue>` と `TryGetValue`）を解き、`dotnet run -- p8` で確認してください。

---

## 9. ループ中の List からの要素削除

「HP が `0` 以下の敵を `List` から除く」処理はゲームで頻出しますが、反復中に同じ `List` から削除すると例外や見落としが起きます。

### 失敗する2つの書き方

```csharp
// 失敗1: foreach 中の削除 → 実行時に InvalidOperationException
foreach (int hp in hps)
{
    if (hp <= 0)
    {
        hps.Remove(hp);
    }
}

// 失敗2: 先頭からの for 削除（hps = [0, 0, 50] → [0, 50] と 0 が残る）
for (int i = 0; i < hps.Count; i++)
{
    if (hps[i] <= 0)
    {
        hps.RemoveAt(i);
    }
}
```

失敗1は、`List<T>` が `Add`・`Remove`・`RemoveAt`・`Clear` のたびに内部バージョン番号を更新し、`foreach` の次の反復で不一致を検出して停止するためです。失敗2は例外こそ出ませんが、次のように要素を見落とします。

| `i` | その時点の `hps` | 起きること |
|---|---|---|
| `0` | `[0, 0, 50]` | `hps[0]` を削除。後ろが前へ詰まり、2つ目の `0` が `0` 番目へ移動（`[0, 50]`） |
| `1` | `[0, 50]` | `i++` で `1` へ進み `hps[1]`（`50`）だけ確認。**`0` 番目へ移った2つ目の `0` が飛ばされる** |
| `2` | `[0, 50]` | `2 < 2` が `false` で終了 |

### 安全に削除する2つの方法

**方法1（末尾からの `for` ループ）**: 同じ `List` から直接削除したいときは、末尾から先頭へ逆順に回します。`RemoveAt(i)` で前へ詰まるのは検査済みの `i` より後ろだけであり、未検査の `0`〜`i - 1` の位置は動かないため漏れなく検査できます。

```csharp
for (int i = hps.Count - 1; i >= 0; i--)
{
    if (hps[i] <= 0)
    {
        hps.RemoveAt(i);
    }
}
```

**方法2（新しい `List` への抽出）**: 元の `List` を直接書き換えずに済むなら、残したい要素だけを新しい `List` へ `Add` します（総合演習5がこの方針）。反復元の `List` を変更しないため例外もずれも起きず、元のデータも保てます。

> **練習（第9節）**: `Practice.cs` の練習9（ループ中の `List` からの安全な削除）を解き、`dotnet run -- p9` で確認してください。

---

## 10. Unity ではこう見える（先取り）

```csharp
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] GameObject enemyPrefab;
    List<GameObject> enemies = new List<GameObject>();

    void Start()
    {
        foreach (Transform point in spawnPoints)
        {
            GameObject enemy = Instantiate(enemyPrefab, point.position, Quaternion.identity);
            enemies.Add(enemy);
        }
    }

    void Update()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (enemies[i] == null)
            {
                enemies.RemoveAt(i);
            }
        }
        if (enemies.Count == 0)
        {
            Debug.Log("ステージクリア");
        }
    }
}
```

| 行 | この章の知識で読むと |
|---|---|
| `[SerializeField] Transform[] spawnPoints;` | ステージ固定の出現地点を保持する配列（Inspector 設定は第9章） |
| `List<GameObject> enemies = new List<GameObject>();` | 出現・撃破で増減する敵を管理する `List` |
| `foreach (Transform point in spawnPoints)` | 出現地点を先頭から順に取り出す |
| `Instantiate(...)` / `enemies.Add(enemy);` | プレハブから敵を生成し（第13章）、`List` 末尾へ追加 |
| `for (int i = enemies.Count - 1; i >= 0; i--)` | ループ内で削除するため末尾から逆順に走査 |
| `if (enemies[i] == null)` / `RemoveAt(i)` | `Destroy` 済みの敵（Unity では `== null` が `true`。`null` は第5章）を除去 |
| `if (enemies.Count == 0)` | 残りの敵が0体になったか判定 |

---

## 11. 総合演習

各節の練習問題（`Practice.cs`）を終えたら、`Exercises.cs` の総合演習に取り組みます。この章では `Math.Max`・`Math.Min` や LINQ（`Sum`・`Max` など）を使わず、ループで実装してください。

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
| 1 | ★☆☆ | 生き残っている敵の数（`CountAlive`） | `foreach` と `if`、計数パターン |
| 2 | ★☆☆ | 最大ダメージ（`MaxDamage`） | 最大値パターン（負の値を含む初期値） |
| 3 | ★☆☆ | アイテムを探す（`IndexOf`） | `for` と位置探索（早期 `return` と `-1`） |
| 4 | ★★☆ | 全体攻撃（`DamageAll`） | 新しい配列を返す、ガード条件と下限 `0`（第2章） |
| 5 | ★★☆ | 倒した敵を取り除く（`AliveOnly`） | 元を変えず新しい `List` へ `Add` |
| 6 | ★★☆ | 敵一覧のステータス表示（`FormatEnemyStatus`） | 2配列の同時走査、文字列補間（第1章）、`else if`（第2章） |
| 7 | ★★☆ | お会計（`TotalPrice`） | `Dictionary` と `TryGetValue` |
| 8 | ★★★ | 最大コンボ数（`LongestCombo`） | 状態変数2つを使う反復 |
| 9 | ★★★ | 一番近い敵を狙う（`NearestAlive`） | 2配列の同時走査、条件付き最小値探索、`-1` |

### 演習8 の LongestCombo の状態変化

`hits = { true, true, false, true, true, true, false }` に対して、現在のコンボ数 `current` と最大コンボ数 `best` がどう推移するかを示します。

| 攻撃回 | `hit` | 起きること | `current` | `best` |
|---|---|---|---|---|
| 開始前 | — | ループ前に両変数を `0` で初期化 | `0` | `0` |
| 1回目 | `true` | `current` を増やし `best` を更新 | `1` | `1` |
| 2回目 | `true` | `current` を増やし `best` を更新 | `2` | `2` |
| 3回目 | `false` | `current` を `0` へ戻す（`best` は保持） | `0` | `2` |
| 4回目 | `true` | 数え直し（`1 <= best` なので `best` は据え置き） | `1` | `2` |
| 5回目 | `true` | `current` が `2`（`best` は据え置き） | `2` | `2` |
| 6回目 | `true` | `current` が `3`、`best` を超えたため更新 | `3` | `3` |
| 7回目 | `false` | `current` を `0` へ戻す。終了時に `best`（`3`）を返す | `0` | `3` |

### 演習9 の NearestAlive の探索手順

`distances = { 5f, 2f, 8f }`、`hps = { 10, 0, 3 }` に対して、最短の敵インデックス `bestIndex`（初期値 `-1`）と最短距離 `bestDistance`（初期値 `float.PositiveInfinity`）がどう推移するかを示します。

| `i` | `hps[i]` | `distances[i]` | 判定と更新 | `bestIndex` | `bestDistance` |
|---|---|---|---|---|---|
| 開始前 | — | — | 候補なしの状態で初期化 | `-1` | `Infinity` |
| `0` | `10` | `5f` | 生存かつ `5f < Infinity` のため更新 | `0` | `5f` |
| `1` | `0` | `2f` | HP が `0` で対象外（距離を見ない） | `0` | `5f` |
| `2` | `3` | `8f` | 生存だが `8f < 5f` が `false` のため更新しない | `0` | `5f` |

演習8・9では、着手前に「①ループ前に用意する変数、②1周ごとの条件と更新、③終了時の戻り値」を日本語で整理してください。詰まったときは ❌ 行の差（空配列や全要素負数などの境界入力）を確認し、第5節や `Practice.cs` を見直します。それでも解決しない場合は `/hint ch03 練習○` または `/hint ch03 演習○` を利用してください。

---

## 12. よくあるエラー

| エラー | 意味 | よくある原因 |
|---|---|---|
| `IndexOutOfRangeException`（実行時） | 配列の範囲外へアクセス | `i <= arr.Length` の境界ミス、空配列への `arr[0]` |
| `ArgumentOutOfRangeException`（実行時） | `List` の範囲外へアクセス | 配列と同じ原因（`List<T>` ではこの例外名） |
| `KeyNotFoundException`（実行時） | 未登録キーを `[ ]` で読んだ | `ContainsKey` や `TryGetValue` を通さず参照 |
| `InvalidOperationException`（実行時） | `foreach` 中にコレクションを変更 | `foreach` 内で `Add` や `Remove` を呼んでいる |
| `CS1656` | `foreach` の反復変数へ代入 | `hp = 0;` を書いている（書き換えは `for` で `hps[i] = 0;`） |
| `CS1061` | 指定メンバーが型に存在しない | 配列に `.Count`、`List` に `.Length` と取り違え |
| `CS0246` | 指定した型が見つからない | `using System.Collections.Generic;` の書き忘れ |
| `CS0165` | 未代入のローカル変数を使用 | `int total;` の `= 0` を書き忘れ |

エラーが出ずに結果が合わない場合は、①合計・計数用の変数をループ内で宣言していないか、②最大値の初期値を `0` にして負数配列で更新されなくなっていないか、③位置探索の `return -1;` をループ内（`else` 節など）に書いていないかの3点を確認してください。

---

## 13. 確認クイズ

練習問題と総合演習がすべて ✅ になったら、実行せずに頭の中で結果を追ってから答えを開いてください。

**Q1.** 最後の `total` の値はいくつでしょうか。

```csharp
int[] values = { 3, 5, 7 };
int total = 0;
for (int i = 0; i < values.Length; i++)
{
    if (i == 1)
    {
        continue;
    }
    total += values[i];
}
```

<details><summary>答え</summary>

`10` です。`i == 1` は要素の値ではなくインデックスの比較であり、`i` が `1`（要素 `5`）の周だけ `continue` で加算を飛ばして `i++` へ進みます。加算されるのは `3` と `7` のみです。
</details>

**Q2.** 次のコードでは、どこで何が起きますか。

```csharp
int[] hps = new int[3];
for (int i = 1; i <= 3; i++)
{
    hps[i] = 100;
}
```

<details><summary>答え</summary>

`i` が `3` の周の `hps[3] = 100;` で `IndexOutOfRangeException` が送出されて停止します。長さ `3` の有効なインデックスは `0`〜`2` のみで、`i = 1` 開始のため `hps[0]` も `0` のまま残ります（C なら配列外メモリを破壊します）。正しくは `for (int i = 0; i < hps.Length; i++)` です。
</details>

**Q3.** 最後に何が表示されますか。

```csharp
List<int> list = new List<int> { 10, 20, 30 };
list.RemoveAt(0);
list.Add(40);
Console.WriteLine($"{list[0]} {list.Count}");
```

<details><summary>答え</summary>

`20 3` です。`RemoveAt(0)` で `10` が消えて `[20, 30]` に詰まり、`Add(40)` で `[20, 30, 40]` となるため、`list[0]` は `20`、`list.Count` は `3` です。
</details>

**Q4.**（第2章の復習）最後の `sum` の値はいくつでしょうか。

```csharp
int sum = 0;
for (int i = 0; i < 4; i++)
{
    sum += i % 3 switch
    {
        0 => 10,
        _ => 1,
    };
}
```

<details><summary>答え</summary>

`0` です。`switch` 式は `%` より優先順位が高いため `i % (3 switch { ... })` と解釈され、`3 switch { 0 => 10, _ => 1 }` は常に `1` となります。毎周 `i % 1`（常に `0`）が足されるため `sum` は `0` のままです。余りで分岐するなら `(i % 3) switch { ... }` と括弧を付けます（その場合は `10 + 1 + 1 + 10 = 22`）。
</details>

**Q5.** 次のコードにはどのような問題がありますか。また、どのように直せばよいでしょうか。

```csharp
// enemies は敵の HP の List
for (int i = 0; i < enemies.Count; i++)
{
    if (enemies[i] <= 0)
    {
        enemies.RemoveAt(i);
    }
}
```

<details><summary>答え</summary>

先頭から回しながら `RemoveAt` を呼ぶと、後ろの要素が前へ詰まった直後に `i++` が進むため、削除直後の要素を飛ばしてしまいます。HP が `0` 以下の敵が連続していると1体が残ります。末尾から逆順に回す（`for (int i = enemies.Count - 1; i >= 0; i--)`）か、残す要素だけを新しい `List` へ集めて直します。
</details>

**Q6.** 次の1〜3のデータには、配列・`List`・`Dictionary` のどれを使うのが適していますか。

1. プレイヤーが持っているアイテムと、それぞれの個数（「薬が3個」など）
2. 画面上を飛んでいる弾（撃つたびに増え、何かに当たると消える）
3. 1週間の曜日ごとのログインボーナス（7日分で固定）

<details><summary>答え</summary>

1. `Dictionary`（アイテム名から個数を引く `Dictionary<string, int>`）
2. `List`（実行中に弾の個数が増減するため）
3. 配列（要素数が `7` で固定のため `int[] bonus = new int[7];`）
</details>

---

## まとめ

- 配列は `new int[3]` や `{ 1, 2, 3 }` で生成し、`Length` で長さを得ます。有効なインデックスは `0`〜`Length - 1` で、範囲外アクセスは実行時例外で停止します。代入や引数渡しでは要素がコピーされず同じ配列を参照します（第5章で詳述）
- 全要素の先頭からの走査は `i < a.Length` の `for` か、読むだけなら `foreach` を使います（`foreach` の反復変数への代入は不可）。合計・計数・最大値探索・位置探索では、途中結果を保持する変数をループ前に宣言します
- 可変長データには `List<T>`、キーと値の対応には `Dictionary<TKey, TValue>` を使い、未登録キーは `TryGetValue` や `ContainsKey` で確認します
- ループ中に `List` から削除するときは、末尾からの逆順 `for` か新しい `List` への抽出を使います

次の第4章では**クラス**を扱います。この章の演習9では敵の HP（`int[] hps`）と距離（`float[] distances`）を別配列に分けて同じインデックスで対応させていましたが、片方だけ並べ替えたり削除したりすると対応がずれてしまいます。1体の敵が HP・距離・名前をまとめて保持できるようにする仕組みがクラスであり、生成したオブジェクトは `List<Enemy>` として扱います。
