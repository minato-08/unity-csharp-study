// 第7章の練習問題・演習で使う型です。このファイルは書き換えません。
// 問題を解くときに、ここに書いてある enum・クラス・インターフェースの中身を読んで使ってください。

using System;

// 敵の状態です（練習1・2・3、演習1・2・4・5・8 で使います）。
// メンバーに番号を書いていないので、上から順に Idle = 0、Chase = 1、Attack = 2、Dead = 3 になります（README 第1節）。
public enum EnemyState
{
    Idle,     // 待機中: その場で立っています
    Chase,    // 追跡中: プレイヤーを追いかけています
    Attack,   // 攻撃中: プレイヤーのすぐ近くで攻撃しています
    Dead,     // 倒れています
}

// 上下左右の向きです（練習3、演習1・3 で使います）。
// 上から時計回りに並べてあるので、Up = 0、Right = 1、Down = 2、Left = 3 です。
public enum Direction
{
    Up,
    Right,
    Down,
    Left,
}

// アイテムのレア度です（練習2、演習1 で使います）。
// セーブデータにこの番号で保存する想定なので、番号を明示しています。番号は 1 から始まっていて、0 のメンバーはありません。
public enum ItemRarity
{
    Common = 1,
    Rare = 2,
    Epic = 3,
}

// アイテムです（演習1 で使います）。コンストラクタでは何も代入していません。
public class Item
{
    public string Name { get; set; }
    public ItemRarity Rarity { get; set; }
}

// ドアの状態です（練習1、演習6 で使います）。
// 並び順に注意してください。いちばん上（番号 0）は Closed です。
public enum DoorState
{
    Closed,   // 閉まっていて、鍵はかかっていません
    Open,     // 開いています
    Locked,   // 閉まっていて、鍵がかかっています
}

// 罠の状態です（演習7 で使います）。
public enum TrapState
{
    Off,      // 止まっています。触れても安全です
    Warning,  // もうすぐ作動します。床が赤く光っている、などの予告をする時間です
    On,       // 作動しています。触れるとダメージを受けます
}

// キャラクターに同時に複数付けられる状態異常です（練習5 で使います）。
// [Flags] が付いており、各メンバーに 2 の累乗を割り当てています（README 第5節）。
[Flags]
public enum StatusEffect
{
    None = 0,
    Poison = 1,   // 毒
    Burn = 2,     // 火傷
    Slow = 4,     // 鈍足
}

// 演習で共通に使う数値です。GameRules.AttackRange のように、クラス名を付けて使います。
// 同じ数値を演習ごとに書くと、あとで変えるときに直し漏れが起きるので、ここにまとめています。
public static class GameRules
{
    // プレイヤーとの距離がこの値以下なら、攻撃できる距離です
    public const float AttackRange = 1.5f;

    // プレイヤーとの距離がこの値以下なら、プレイヤーに気づく距離です
    public const float ChaseRange = 8f;

    // 攻撃中の敵が、1回攻撃するまでにかかる時間（秒）です（演習8）
    public const float AttackPrepTime = 1f;
}

// ダメージを受けられるものが必ず持つメンバーを決めたインターフェースです（第6章と同じです。演習8 で使います）。
public interface IDamageable
{
    void TakeDamage(int damage);
    bool IsDead { get; }
}

// 経過時間ごとに更新されるものが持つインターフェースです（第6章と同じです。演習7 で使います）。
public interface ITickable
{
    void Tick(float deltaTime);
}
