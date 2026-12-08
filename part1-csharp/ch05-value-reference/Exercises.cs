// 第5章 演習
//
// この章で書き換えるのは、このファイルだけです。Types.cs には演習で使う Enemy・Vec2・Transform2D が書いてあります。
// Types.cs は書き換えずに、中身を読んで使ってください。
// 各メソッドの「TODO」と書かれた部分を消して、正しい処理を書いてください。
// 書き終えたら、このフォルダで `dotnet run` を実行すると採点されます。
//
// 「return 0; // TODO」のような行は、ビルドを通すために置いてある仮の答えです。消して書き直して構いません。
// 演習では、README に出てこない便利なメソッド（Math.Min、LINQ の Where や Count など）は使わず、if とループで書いてください。
// 1つでもコンパイルエラーがあると、全部の演習が採点されません。エラーが出たら、まずエラーの行番号を見て直してください。

using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

public static class Exercises
{
    // ===== 演習1: 実行結果を予想する =====
    // 次の (a)〜(f) のコードを実行したとき、最後に聞いている値がいくつになるかを予想して、
    // 定数の 0 を書き換えてください。コードを実際に実行せず、README の第2節・第3節を見ながら考えてください。

    // (a)
    //   int a = 10;
    //   int b = a;
    //   b = 20;
    //   → a はいくつですか
    public const int Ex1a = 10; // TODO

    // (b)
    //   Enemy x = new Enemy("スライム", 30);
    //   Enemy y = x;
    //   y.TakeDamage(10);
    //   → x.Hp はいくつですか
    public const int Ex1b = 20; // TODO

    // (c) Vec2 は struct です（Types.cs）
    //   Vec2 p = new Vec2(1f, 2f);
    //   Vec2 q = p;
    //   q.X = 5f;
    //   → p.X はいくつですか
    public const float Ex1c = 1f; // TODO

    // (d)
    //   int[] arr = { 1, 2, 3 };
    //   int[] other = arr;
    //   other[0] = 99;
    //   → arr[0] はいくつですか
    public const int Ex1d = 99; // TODO

    // (e)
    //   static void Hit(Enemy e) { e.TakeDamage(5); }
    //
    //   Enemy s = new Enemy("スライム", 30);
    //   Hit(s);
    //   → s.Hp はいくつですか
    public const int Ex1e = 25; // TODO

    // (f)
    //   static void Replace(Enemy e) { e = new Enemy("ボス", 500); }
    //
    //   Enemy s = new Enemy("スライム", 30);
    //   Replace(s);
    //   → s.MaxHp はいくつですか
    public const int Ex1f = 30; // TODO

    // ===== 演習2: 配列のコピーを作る =====
    // source と同じ要素を持つ、新しい配列を作って返します。
    // 返した配列の要素を書き換えても、source の要素は変わらないようにします。
    // 例: source が { 10, 20, 30 } → { 10, 20, 30 } を返す。返した配列の [0] を 99 にしても、source[0] は 10 のまま
    public static int[] CopyArray(int[] source)
    {
        int len = source.Length;
        int[] dest = new int[len];
        for (int i = 0; i < len; i++)
        {
            dest[i] = source[i];
        }
        return dest;
    }

    // ===== 演習3: null かもしれない敵の名前 =====
    // enemy が null なら "なし" を、null でなければ enemy.Name を返します。
    // 例: new Enemy("スライム", 30) → "スライム"    null → "なし"
    public static string NameOrNone(Enemy enemy)
    {
        return enemy != null ? enemy.Name : "なし";
    }

    // ===== 演習4: null が混ざった List の中で、生きている敵を数える =====
    // enemies の中で、倒れていない（IsDead が false の）敵の数を返します。
    // enemies の要素には null が入っていることがあります。null の要素は数えません。
    // enemies そのものが null のときは 0 を返します。
    // 例: [スライム Hp 30, null, ゴブリン Hp 0, コウモリ Hp 12] → 2
    //     null → 0
    public static int CountAlive(List<Enemy> enemies)
    {
        if (enemies == null)
        {
            return 0;
        }

        int cnt = 0;
        foreach (Enemy e in enemies)
        {
            if (e != null && !e.IsDead)
            {
                cnt++;
            }
        }
        return cnt;
    }

    // ===== 演習5: 名前で敵を探す =====
    // enemies の中で、Name が name と同じ最初の敵を返します。見つからなければ null を返します。
    // enemies の要素には null が入っていることがあります。null の要素は飛ばします。
    // 返すのは、List に入っている敵そのもの（同じオブジェクトへの参照）です。new で新しく作ってはいけません。
    // 例: [スライム, null, ゴブリン] で "ゴブリン" → 2番目のゴブリンのオブジェクト    "ボス" → null
    public static Enemy FindByName(List<Enemy> enemies, string name)
    {
        if (enemies == null)
        {
            return null;
        }

        foreach (Enemy e in enemies)
        {
            if (e == null)
            {
                continue;
            }
            if (e.Name == name)
            {
                return e;
            }
        }
        return null;
    }

    // ===== 演習6: 位置の X だけを変える =====
    // t の位置（t.Position）の X を x に変えます。Y は変えません。
    // 例: t.Position が (1, 2) のとき SetX(t, 5f) → t.Position は (5, 2)
    // 注意: t.Position.X = x; と書くとコンパイルエラー CS1612 になります。理由と書き方は README 第4節にあります
    public static void SetX(Transform2D t, float x)
    {
        Vec2 pos = t.Position;
        pos.X = x;
        t.Position = pos;
    }

    // ===== 演習7: 名前ごとに敵の数を数える（第3章・第4章の復習） =====
    // 「敵の名前 → その名前の敵の数」の Dictionary を新しく作って返します。null の要素は数えません。
    // 例: [スライム, スライム, null, ゴブリン] → { "スライム": 2, "ゴブリン": 1 }
    //     [] → 空の Dictionary（null ではなく、要素が 0 個の Dictionary）
    // 第4章の演習7で、登録されていないキーに += してエラーになった点に注意してください。
    public static Dictionary<string, int> CountByName(List<Enemy> enemies)
    {
        Dictionary<string, int> dict = new();

        foreach(Enemy e in enemies)
        {
            if (e == null)
            {
                continue;
            }
            dict.TryGetValue(e.Name, out int n);
            dict[e.Name] = n + 1;
        }

        return dict;
    }
}

// ===== 演習8: タレット（狙っている敵への参照を持つクラス） =====
// 自動で敵を撃つ砲台です。どの敵を狙っているかを、Enemy への参照 Target として覚えておきます。
// ゲームの中でどう動くべきかは、README の「演習8 で作るものが、ゲームの中でどう動くか」に表があります。先に読んでください。
public class Turret
{
    // 今狙っている敵です。狙っている敵がいないときは null です。
    // このクラスにはコンストラクタがないので、new Turret() で作った直後の Target は null です。
    public Enemy Target { get; private set; }

    private static bool CanAim(Enemy e) => e != null && !e.IsDead;

    // 狙う敵として enemy を設定します。
    // enemy が null のとき、または enemy が倒れている（IsDead が true の）ときは、Target を null にします。
    public void SetTarget(Enemy enemy)
    {
        Target = CanAim(enemy) ? enemy : null;
    }

    // 狙っている敵がいて、その敵が倒れていなければ true を返します。
    // Target が null のとき、または Target が倒れているときは false を返します。
    public bool HasTarget => CanAim(Target);

    // 狙っている敵に damage のダメージを与えます。
    // - damage が 0 以下なら、撃たずに false を返します。Target は変えません
    // - 撃てる敵がいない（HasTarget が false）なら、撃たずに Target を null にして false を返します
    // - 撃てたら Target.TakeDamage(damage) を呼び、true を返します。
    //   その攻撃で敵が倒れたら、次に備えて Target を null にします
    public bool Fire(int damage)
    {
        if (damage <= 0)
        {
            return false;
        }
        if (!HasTarget)
        {
            Target = null;
            return false;
        }
        
        Target.TakeDamage(damage);

        if (Target.IsDead)
        {
            Target = null;
        }

        return true;
    }
}

// ===== 演習9: 中間地点のセーブ（自分で設計する練習） =====
// プレイヤーの状態を表すクラスです。中間地点に触れたときに状態を保存し、倒れたらその状態に戻すために使います。
// ゲームの中でどう動くべきかは、README の「演習9 で作るものが、ゲームの中でどう動くか」に表があります。先に読んでください。
public class PlayerState
{
    public int Hp;
    public Vec2 Position;
    public List<string> Items = new List<string>();

    // このオブジェクトと同じ内容を持つ、新しい PlayerState を作って返します。
    // 返したオブジェクトと元のオブジェクトは、どちらかの Hp・Position・Items を変えても、もう一方に影響しないようにします。
    // 書き始める前に、Hp・Position・Items のそれぞれが値型か参照型かを確かめ、
    // 「代入するだけでよいもの」と「新しく作り直す必要があるもの」に分けてください。
    public PlayerState Clone()
    {
        PlayerState clone = new();
        clone.Hp = Hp;
        clone.Position = Position;

        foreach (string item in Items)
        {
            clone.Items.Add(item);
        }

        return clone;
    }
}
