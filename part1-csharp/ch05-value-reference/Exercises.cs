// 第5章 章末の総合演習
//
// 基礎（★☆☆: 演習1〜3）・標準（★★☆: 演習4〜7）・応用・設計（★★★: 演習8〜9）の3段階で構成されています。
// 書き終えたら、このフォルダで次のように実行して採点します。
//   dotnet run -- ex1   （演習1だけを採点）
//   dotnet run -- ex    （総合演習すべてを採点）
//   dotnet run          （練習問題＋総合演習のすべてを採点）
//
// Types.cs の Enemy・Vec2・Transform2D は書き換えずに使ってください。
// 「return 0; // TODO」のような行は、ビルドを通すための仮の実装です。消して書き直してください。
// LINQ や Math.Min などの未習のメソッドは使わず、if とループで書いてください。

using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

public static class Exercises
{
    // ===== 演習1（★☆☆）: 配列の独立したコピーを作る =====
    // source と同じ要素を持つ、新しい int[] を作って返します。
    // 返した配列の要素を書き換えても、source の要素が変わらないようにします。
    // source が null のときは、長さ 0 の新しい配列（new int[0]）を返します。
    // 例: CopyArray({ 10, 20, 30 }) → { 10, 20, 30 }（別配列）    CopyArray(null) → { }
    public static int[] CopyArray(int[] source)
    {
        return null; // TODO
    }

    // ===== 演習2（★☆☆）: null が混ざった List で生きている敵を数える =====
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

    // ===== 演習3（★☆☆）: Transform2D の位置を (dx, dy) だけ移動させる =====
    // t の位置（t.Position）の X に dx を、Y に dy をそれぞれ足します。
    // t が null のときは何もしません。
    // 注意: t.Position.X += dx; はコンパイルエラー CS1612 になります（README 第4節）。
    //       ローカル変数に取り出して X・Y を更新し、t.Position へ代入し直してください。
    // 例: t.Position が (1, 2) のとき MoveBy(t, 3f, -1f) → t.Position は (4, 1)
    public static void MoveBy(Transform2D t, float dx, float dy)
    {
        // TODO
    }

    // ===== 演習4（★★☆）: 名前で敵を探す =====
    // enemies の中で、Name が name と等しい最初の敵の参照を返します。見つからなければ null を返します。
    // enemies が null または name が null のときは null を返します。要素の null は飛ばします。
    // 返すのは List に入っている敵そのもの（同じオブジェクトへの参照）です。new で新しく作ってはいけません。
    // 例: [スライム, null, ゴブリン1, ゴブリン2] で "ゴブリン" → ゴブリン1 の参照    "ボス" → null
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

    // ===== 演習5（★★☆）: ロックオン中の敵に当たったときだけダメージを与える =====
    // 攻撃が当たった敵（hit）が、狙っている敵（target）と同一のオブジェクト（参照等価）であり、
    // かつ生きているときにだけ target.TakeDamage(damage) を実行して true を返します。
    // 次のいずれかに当てはまる場合はダメージを与えず false を返します。
    // - target または hit が null
    // - target と hit が別オブジェクト（名前や HP が同じでも別個体なら対象外）
    // - target がすでに倒れている（IsDead が true）
    // - damage が 0 以下
    // 例: target と hit が同じスライム（Hp 30）で damage 10 → スライムの Hp が 20 になり true
    //     名前が同じ別のスライムを渡した場合 → ダメージを与えずに false
    public static bool DamageIfSame(Enemy target, Enemy hit, int damage)
    {
        return false; // TODO
    }

    // ===== 演習6（★★☆）: 生きている味方・敵全員を回復する =====
    // enemies の中で、倒れていない（IsDead が false の）敵すべての Hp を amount だけ回復し、
    // 回復処理を行った敵の人数を返します。
    // - enemies が null、または amount が 0 以下のときは何もしないで 0 を返します
    // - 要素が null のとき、またはすでに倒れている（IsDead が true の）敵は回復せず人数にも数えません
    // - 回復後の Hp が MaxHp を超えるときは MaxHp に収めます（すでに満タンの生きている敵も人数に数えて構いません）
    // 例: [スライム Hp 10/30, null, ゴブリン Hp 0/50, コウモリ Hp 10/12] に amount 5
    //     → スライムは 15、コウモリは 12 になり、戻り値は 2
    public static int HealAllAlive(List<Enemy> enemies, int amount)
    {
        return 0; // TODO
    }

    // ===== 演習7（★★☆）: 名前ごとに生きている敵の数を数える（第3章・第4章の復習） =====
    // 「敵の名前 → その名前で生きている敵の数」の Dictionary を新しく作って返します。
    // enemies が null のときは空の Dictionary を返します。
    // null の要素と、倒れている（IsDead が true の）敵は数えません。
    // 例: [スライム Hp 30, スライム Hp 10, スライム Hp 0, null, ゴブリン Hp 50] → { "スライム": 2, "ゴブリン": 1 }
    //     [] → 空の Dictionary（null ではなく要素数 0）
    // 登録されていないキーに対して += を行うと KeyNotFoundException になる点に注意してください。
    public static Dictionary<string, int> CountAliveByName(List<Enemy> enemies)
    {
        return null; // TODO
    }
}

// ===== 演習8（★★★）: タレット（狙っている敵への参照を持つクラス） =====
// 自動で敵を撃つ砲台です。Unity のタワーディフェンスで「狙っている敵への参照」をフィールドに持つ設計そのものです。
// ゲーム内での動作仕様は README の「演習8の動作仕様」に表があります。先に読んでください。
public class Turret
{
    // 今狙っている敵です。狙っている敵がいないときは null です。
    // コンストラクタがないため、new Turret() で作った直後の Target は null です。
    public Enemy Target { get; private set; }

    private static bool CanAim(Enemy e) => e != null && !e.IsDead;

    // 狙う敵として enemy を設定します。
    // enemy が null のとき、または enemy が倒れている（IsDead が true の）ときは、Target を null にします。
    // 生きている敵であれば Target = enemy; で参照を保持します。
    public void SetTarget(Enemy enemy)
    {
        Target = CanAim(enemy) ? enemy : null;
    }

    // 狙っている敵がいて、その敵が倒れていなければ true を返します。
    // Target が null のとき、または Target が倒れているときは false を返します。
    // ヒント: && の短絡評価を使うと、Target != null を先に確認してから !Target.IsDead を評価できます。
    public bool HasTarget => false; // TODO

    // 狙っている敵に damage のダメージを与えます。
    // 次の手順で判定すると整理しやすくなります。
    // 1. damage が 0 以下なら、撃たずに false を返します（Target は変えません）
    // 2. HasTarget が false なら、Target を null にして false を返します
    // 3. Target.TakeDamage(damage) を呼び、もし Target.IsDead になったら Target を null にします
    // 4. 攻撃できたので true を返します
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

// ===== 演習9（★★★）: 中間地点のセーブと復元（ディープコピーの設計） =====
// プレイヤーの状態を表すクラスです。中間地点で状態を保存し、倒れたときに復元する用途を想定しています。
// ゲーム内での動作仕様は README の「演習9の動作仕様」に表があります。先に読んでください。
public class PlayerState
{
    public int Hp;
    public Vec2 Position;
    public List<string> Items = new List<string>();

    // このオブジェクトと同じ内容を持つ、新しい PlayerState を作って返します。
    // 返したオブジェクトと元のオブジェクトは、どちらかの Hp・Position・Items を変えても、もう一方に影響しないようにします。
    // 手順:
    // 1. new PlayerState() で新しいオブジェクトを作ります
    // 2. 値型フィールド（Hp と Position）はそのまま代入します
    // 3. 参照型フィールド（Items）は新しい List<string> を作り、元の Items が null でなければ要素を1つずつ Add します
    public PlayerState Clone()
    {
        return null; // TODO
    }

    // saved の内容をこのオブジェクトへ復元します。
    // - saved が null のときは何もしません
    // - 復元後に this の Hp・Position・Items を変更しても、saved 側に影響しないようにします
    //   （Clone と同じく、Items は新しい List<string> を作って saved.Items の要素をコピーします）
    // - saved.Items が null の場合は、this.Items を空の新しい List<string> にします
    public void RestoreFrom(PlayerState saved)
    {
        // TODO
    }
}
