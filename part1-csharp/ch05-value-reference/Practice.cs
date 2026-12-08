// 第5章 節ごとの練習問題
//
// README の各解説節を読み終えたら、その場で対応する練習問題を解いてください。
// 1〜2 分で「仕組みが分かった」と実感できるよう、短く素直な問題にしています。
// 特定の節だけを採点するには、このフォルダで次のように実行します。
//   dotnet run -- p1    （第1節の練習問題だけを採点）
//   dotnet run -- p     （第5章の練習問題をすべて採点）
//
// Types.cs に定義されている Enemy・Vec2・Transform2D は書き換えずに使ってください。
// 「return 0; // TODO」のような行は、ビルドを通すための仮の実装です。消して書き直してください。
// LINQ や Math.Min などの未習のメソッドは使わず、if とループで書いてください。

using System;
using System.Collections.Generic;

public static class Practice
{
    // ===== 練習1（第1節: 値型と参照型の区別） =====
    // 次の (a)〜(e) の型が値型と参照型のどちらかを考え、"値型" または "参照型" を入れてください。
    // Types.cs にある Enemy は class、Vec2 は struct です。
    // （Unity の Vector2 / Vector3 は struct なので値型、GameObject やスクリプトの class は参照型です）

    // (a) int
    public const string P1a = ""; // TODO

    // (b) Enemy（class）
    public const string P1b = ""; // TODO

    // (c) Vec2（struct）
    public const string P1c = ""; // TODO

    // (d) int[]（配列）
    public const string P1d = ""; // TODO

    // (e) string
    public const string P1e = ""; // TODO

    // ===== 練習2（第2節: 代入とコピー） =====
    // 次の (a)〜(d) のコードを実行したときの値を予想して、定数を書き換えてください。

    // (a) 値型（int）の代入
    //   int a = 10;
    //   int b = a;
    //   b = 25;
    //   → a はいくつになりますか
    public const int P2a = 0; // TODO

    // (b) 参照型（class）の代入
    //   Enemy x = new Enemy("スライム", 30);
    //   Enemy y = x;
    //   y.TakeDamage(10);
    //   → x.Hp はいくつになりますか
    public const int P2b = 0; // TODO

    // (c) 値型（struct）の代入
    //   Vec2 p = new Vec2(3f, 4f);
    //   Vec2 q = p;
    //   q.X = 9f;
    //   → p.X はいくつになりますか
    public const float P2c = 0f; // TODO

    // (d) 参照型（配列）の代入
    //   int[] arr = { 1, 2, 3 };
    //   int[] other = arr;
    //   other[0] = 99;
    //   → arr[0] はいくつになりますか
    public const int P2d = 0; // TODO

    // (e) source と同じ要素を持つ新しい int[] を作って返します。
    // 返した配列の要素を書き換えても、source の要素が変わらないようにします。
    // 手順: new int[source.Length] で新しい配列を作り、for 文で 1 要素ずつコピーします。
    // 例: { 10, 20, 30 } → { 10, 20, 30 }（別配列）    { } → { }
    public static int[] CopyInts(int[] source)
    {
        return null; // TODO
    }

    // ===== 練習3（第3節: メソッドの引数渡し） =====
    // 次の (a)〜(c) の実行結果を予想してください。

    // (a) 参照型の引数を通してオブジェクトを変更する
    //   static void Hit(Enemy e) { e.TakeDamage(8); }
    //
    //   Enemy s = new Enemy("スライム", 30);
    //   Hit(s);
    //   → s.Hp はいくつになりますか
    public const int P3a = 0; // TODO

    // (b) 参照型の仮引数そのものに別のオブジェクトを代入する
    //   static void Replace(Enemy e) { e = new Enemy("ボス", 500); }
    //
    //   Enemy s = new Enemy("スライム", 30);
    //   Replace(s);
    //   → s.MaxHp はいくつになりますか
    public const int P3b = 0; // TODO

    // (c) ref が付いた引数の読み取り確認
    //   static void AddScore(ref int score, int points) { score += points; }
    //
    //   int total = 50;
    //   AddScore(ref total, 100);
    //   → total はいくつになりますか
    public const int P3c = 0; // TODO

    // (d) 引数で受け取った敵の Hp を amount だけ回復します（呼び出し元の敵オブジェクトがそのまま回復します）。
    // - target が null、または amount が 0 以下のときは何もしません
    // - Hp が MaxHp を超えるときは MaxHp に収めます
    // 例: Hp 10 / MaxHp 30 のスライムに HealEnemy(slime, 15) → Hp は 25
    //     Hp 25 / MaxHp 30 のスライムに HealEnemy(slime, 20) → Hp は 30
    public static void HealEnemy(Enemy target, int amount)
    {
        // TODO
    }

    // ===== 練習4（第4節: struct 型プロパティの書き換えと CS1612） =====
    // Unity の transform.position.x = 5f; がエラーになるのとまったく同じ仕組みの練習です。

    // (a) Transform2D の Position プロパティの X だけを x に書き換えます（Y は変えません）。
    // t が null のときは何もしません。
    // 手順: Vec2 pos = t.Position; で取り出し、pos.X = x; で書き換え、t.Position = pos; で戻します。
    // 例: t.Position が (1, 2) のとき SetPositionX(t, 5f) → (5, 2)
    public static void SetPositionX(Transform2D t, float x)
    {
        // TODO
    }

    // (b) Transform2D の Position プロパティの X に distance を足して右へ動かします（Y は変えません）。
    // t が null のときは何もしません。
    // 例: t.Position が (1, 2) のとき MoveRight(t, 3f) → (4, 2)
    public static void MoveRight(Transform2D t, float distance)
    {
        // TODO
    }

    // ===== 練習5（第5節: foreach の反復変数と参照型・値型） =====

    // (a) enemies に含まれるすべての敵に damage のダメージを与えます。
    // enemies が null のときは何もしません。要素に null が含まれる場合は飛ばします。
    // 参照型の List なので、foreach の反復変数を通してオブジェクトのメソッドを呼べます。
    // 例: [スライム Hp 30, null, ゴブリン Hp 50] に damage 10 → それぞれの Hp は 20, 40
    public static void DamageAll(List<Enemy> enemies, int damage)
    {
        // TODO
    }

    // (b) 値型配列 values のすべての要素を 0 に書き換えます。
    // values が null のときは何もしません。
    // foreach では値型の要素を書き換えられないため、for ループとインデックスを使ってください。
    // 例: { 10, 20, 30 } → { 0, 0, 0 }
    public static void ResetAllToZero(int[] values)
    {
        // TODO
    }

    // ===== 練習6（第6節: == 演算子による比較） =====
    // 次の (a)〜(c) の比較結果を予想し、"True" または "False" を入れてください。

    // (a) 別々に new した 2 つの Enemy オブジェクトの ==
    //   Enemy x = new Enemy("スライム", 30);
    //   Enemy y = new Enemy("スライム", 30);
    //   → x == y は True と False のどちらですか
    public const string P6a = ""; // TODO

    // (b) 同じ Enemy オブジェクトを指す 2 つの変数の ==
    //   Enemy x = new Enemy("スライム", 30);
    //   Enemy z = x;
    //   → x == z は True と False のどちらですか
    public const string P6b = ""; // TODO

    // (c) string どうしの ==（値の等価性）
    //   string s1 = "スライム";
    //   string s2 = "スラ" + "イム";
    //   → s1 == s2 は True と False のどちらですか
    public const string P6c = ""; // TODO

    // (d) 狙っている敵（target）と、攻撃が当たった敵（hit）が同一のオブジェクトなら true を返します。
    // どちらかが null のとき、または別オブジェクトのときは false を返します。
    public static bool IsTargetHit(Enemy target, Enemy hit)
    {
        return false; // TODO
    }

    // ===== 練習7（第7節: null チェックと ?. / ??） =====

    // (a) enemy が null なら "なし" を、null でなければ enemy.Name を返します。
    // if 文でも、?. と ?? の組み合わせでも構いません。
    // 例: new Enemy("スライム", 30) → "スライム"    null → "なし"
    public static string GetNameOrDefault(Enemy enemy)
    {
        return ""; // TODO
    }

    // (b) enemy が null でなければ enemy.TakeDamage(damage) を呼びます。
    // enemy が null のときは例外を出さずに何もしません。
    public static void SafeTakeDamage(Enemy enemy, int damage)
    {
        // TODO
    }

    // ===== 練習8（第8節: null を返す検索メソッド） =====

    // (a) enemies の中で、倒れている（IsDead が true の）最初の敵の参照を返します。
    // 見つからなければ null を返します。enemies が null のときも null を返し、要素の null は飛ばします。
    // 返すのは List 内の敵オブジェクトそのもの（同じ参照）です。
    public static Enemy FindFirstDead(List<Enemy> enemies)
    {
        return null; // TODO
    }

    // (b) FindFirstDead を使って最初の倒れた敵を探し、見つかればその敵の Name を返します。
    // 見つからなければ（戻り値が null なら）"なし" を返します。
    // Unity で GetComponent の戻り値を null チェックしてから使うのと同じ形です。
    // 例: [スライム Hp 30, ゴブリン Hp 0] → "ゴブリン"    [スライム Hp 30] → "なし"
    public static string GetFirstDeadName(List<Enemy> enemies)
    {
        return ""; // TODO
    }
}
