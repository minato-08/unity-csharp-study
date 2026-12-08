// 第7章 練習問題（各解説節の直後に解く短い確認問題）
//
// README の各節を読み終えたら、対応する練習問題の TODO を書き換えてください。
// どれも 1〜2 分で取り組める短い確認問題です。
// 節ごとの採点コマンド:
//   dotnet run -- p1   （第1節）
//   dotnet run -- p2   （第2節）
//   dotnet run -- p3   （第3節）
//   dotnet run -- p4   （第4節）
//   dotnet run -- p5   （第5節）
//   dotnet run -- p    （練習問題すべて）
//
// enum 名・クラス名・メソッド名・プロパティ名・引数・戻り値の型は変えないでください。
// 練習で使う EnemyState・Direction・ItemRarity・DoorState・StatusEffect は Types.cs に定義されています。

using System;

// ===== 練習1（第1節: enum の宣言・比較・整数値・既定値 0） =====

// 練習1-1: クリア評価のメダル種別を表す列挙型です。
// セーブデータと対応づけるため、各メンバーの整数値を次のとおりに設定してください。
//   None = 0, Bronze = 10, Silver = 20, Gold = 30
public enum MedalRank
{
    None = 0,
    Bronze = 0, // TODO: 10 に書き換える
    Silver = 0, // TODO: 20 に書き換える
    Gold = 0,   // TODO: 30 に書き換える
}

// ===== 練習4（第4節）で使う状態 =====
// メンバーは先頭から Ready = 0, Dashing = 1, Cooldown = 2 です。
public enum DashState
{
    Ready,
    Dashing,
    Cooldown,
}

public static class Practice
{
    // 練習1-2: 敵が戦闘中（Chase または Attack）なら true、それ以外なら false を返してください。
    // ヒント: state == EnemyState.Chase || ... のように == と || で比較できます。
    // 例: IsInCombat(EnemyState.Chase) → true    IsInCombat(EnemyState.Attack) → true
    //     IsInCombat(EnemyState.Idle) → false    IsInCombat(EnemyState.Dead) → false
    public static bool IsInCombat(EnemyState state)
    {
        return false; // TODO
    }

    // 練習1-3: 初期値を代入していない DoorState 型フィールドの既定値（整数値 0 に対応するメンバー）は何ですか。
    // Types.cs の DoorState 定義を確認し、正しいメンバーに書き換えてください。
    public const DoorState P1DefaultDoorState = DoorState.Locked; // TODO

    // ===== 練習2（第2節: キャスト・Enum.IsDefined・ToString・大小比較） =====

    // 練習2-1: セーブデータなどから読み込んだ整数値 value を EnemyState へ安全に変換して返します。
    // - value が EnemyState に定義されているメンバーの値なら、(EnemyState)value を返します
    // - 未定義の整数値（-1 や 99 など）なら、安全のため EnemyState.Idle を返します
    // ヒント: if (Enum.IsDefined(typeof(EnemyState), value)) で定義済みか判定できます。
    // 例: ParseEnemyState(2) → EnemyState.Attack    ParseEnemyState(99) → EnemyState.Idle
    public static EnemyState ParseEnemyState(int value)
    {
        return EnemyState.Dead; // TODO
    }

    // 練習2-2: アイテムのレア度 rarity をログ用の文字列にします。
    // - rarity が ItemRarity.Rare 以上なら $"★{rarity}" を返します（例: "★Rare"、"★Epic"）
    // - それ未満ならメンバー名をそのまま返します（例: "Common"）
    // ヒント: ItemRarity 同士は >= で比較できます。ToString() または文字列補間 $"" を使います。
    // 例: FormatRareTag(ItemRarity.Common) → "Common"
    //     FormatRareTag(ItemRarity.Rare) → "★Rare"
    //     FormatRareTag(ItemRarity.Epic) → "★Epic"
    public static string FormatRareTag(ItemRarity rarity)
    {
        return ""; // TODO
    }

    // ===== 練習3（第3節: switch 文と switch 式による enum の分岐） =====

    // 練習3-1: 敵の状態 state に応じた移動速度を返します（switch 式で書いてください）。
    //   Idle → 0f    Chase → 3.5f    Attack → 0.5f    Dead や未定義値 → 0f
    // ヒント: 末尾に _ => 0f を置くと、Dead と未定義値をまとめて扱えて警告も出ません。
    // 例: MoveSpeed(EnemyState.Chase) → 3.5f    MoveSpeed(EnemyState.Attack) → 0.5f    MoveSpeed((EnemyState)99) → 0f
    public static float MoveSpeed(EnemyState state)
    {
        return -1f; // TODO
    }

    // 練習3-2: 向き dir が横方向（Right または Left）なら true、それ以外なら false を返します。
    // ヒント: switch 式の or パターン（Direction.Right or Direction.Left => true）または switch 文で書けます。
    // 例: IsHorizontal(Direction.Right) → true    IsHorizontal(Direction.Left) → true
    //     IsHorizontal(Direction.Up) → false      IsHorizontal(Direction.Down) → false
    public static bool IsHorizontal(Direction dir)
    {
        return false; // TODO
    }

    // ===== 練習5（第5節: [Flags] 属性のビットフラグを軽く使ってみる） =====
    // Unity の RigidbodyConstraints2D など、[Flags] が付いた API を読み書きするための基本確認です。

    // 練習5-1: 状態異常 current に毒（StatusEffect.Poison）を追加した値を返します。
    // ヒント: ビット OR（|）を使って 1 行で書けます。
    // 例: AddPoison(StatusEffect.Burn) → StatusEffect.Burn | StatusEffect.Poison
    public static StatusEffect AddPoison(StatusEffect current)
    {
        return StatusEffect.None; // TODO
    }

    // 練習5-2: 状態異常 current に毒（StatusEffect.Poison）が含まれていれば true、そうでなければ false を返します。
    // ヒント: current.HasFlag(StatusEffect.Poison) または (current & StatusEffect.Poison) != 0 で判定できます。
    // 例: HasPoison(StatusEffect.Poison | StatusEffect.Slow) → true    HasPoison(StatusEffect.Burn) → false
    public static bool HasPoison(StatusEffect current)
    {
        return false; // TODO
    }

    // 練習5-3: 状態異常 current から毒（StatusEffect.Poison）だけを解除した値を返します。
    // ヒント: ビット AND と反転（current & ~StatusEffect.Poison）で 1 行で書けます。
    // 例: CurePoison(StatusEffect.Poison | StatusEffect.Burn) → StatusEffect.Burn
    public static StatusEffect CurePoison(StatusEffect current)
    {
        return current; // TODO
    }
}

// ===== 練習4（第4節: 状態遷移処理の一元化 ChangeState と経過時間管理） =====
// アクションゲームのダッシュ行動を管理するクラスです。
// - 生成直後の State は DashState.Ready です（先頭メンバーなので既定値で Ready になります）
// - StartDash(): State が Ready のときだけ Dashing へ切り替え、経過時間を 0 にして true を返します。
//   Ready 以外の状態では何も変えず false を返します
// - Tick(deltaTime): 現在の状態に応じて経過時間を進め、次の規則で切り替えます
//   （1回の Tick で切り替わるのは多くても1回、端数は持ち越しません）
//     Ready:    何もしません
//     Dashing:  経過時間が 0.5 秒以上になったら Cooldown へ切り替え、経過時間を 0 に戻します
//     Cooldown: 経過時間が 2.0 秒以上になったら Ready へ切り替え、経過時間を 0 に戻します
//
// 書き方のガイド:
//   1. 今の状態に入ってからの経過時間を保持する private float timeInState; フィールドを足します
//   2. 状態変更と経過時間リセットをまとめた private void ChangeState(DashState next) を作ります
//      （State = next; と timeInState = 0f; の2行をここにまとめます）
//   3. StartDash() と Tick(deltaTime) で状態を変えるときは、必ず ChangeState(...) を呼びます
public class DashController
{
    public DashState State { get; private set; }

    public bool StartDash()
    {
        return false; // TODO
    }

    public void Tick(float deltaTime)
    {
        // TODO
    }
}
