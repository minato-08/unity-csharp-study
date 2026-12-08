// 第7章 総合演習
//
// この章の総合演習は、このファイルに実装します。
// Types.cs には、演習で使う enum（EnemyState・Direction・ItemRarity・DoorState・TrapState）と、
// Item・GameRules・IDamageable・ITickable が書いてあります。Types.cs は書き換えずに中身を読んで使ってください。
// 各メソッドの「TODO」と書かれた部分を消して、正しい処理を書いてください。
// 採点コマンド:
//   dotnet run -- ex     （総合演習すべて）
//   dotnet run -- ex1    （指定した演習のみ: ex1〜ex8）
//   dotnet run           （練習問題と総合演習のすべて）
//
// 演習1〜5 は下の Exercises クラスの中にあり、演習6〜8 は Exercises クラスの下に演習ごとのクラスとして並んでいます。
// クラスの宣言行（「public class Door」など）と、メソッドやプロパティの名前・引数・戻り値の型は変えないでください。
// クラスにフィールドやメソッドを自分で足すのは構いません。
//
// 「return false; // TODO」や「=> false; // TODO」のような行は、ビルドを通すために置いてある仮の答えです。消して書き直して構いません。
// 演習では、README に出てこない便利なメソッド（Math.Max、Math.Min、LINQ の Where や Count など）は使わず、if・switch・ループで書いてください。
// 距離の 1.5 や 8 のような数値は、直接書かずに Types.cs の GameRules.AttackRange や GameRules.ChaseRange を使ってください。

using System.Collections.Generic;

public static class Exercises
{
    // ===== 演習1 [★☆☆ 基礎]: 実行結果を予想する =====
    // 次の (a)〜(f) のコードを実行したとき、最後に聞いている値を予想して、定数を書き換えてください。
    // Direction・ItemRarity・Item の中身は Types.cs にあります。コードを実際に実行せず、README の第1節・第2節を見ながら考えてください。
    // 文字列の答えは、"" の中に、返される文字列をそのまま書いてください。

    // (a)
    //   Direction d = Direction.Down;
    //   int n = (int)d;
    //   → n はいくつですか
    public const int Ex1a = 0; // TODO

    // (b)
    //   Direction d = (Direction)3;
    //   → d.ToString() は何を返しますか
    public const string Ex1b = ""; // TODO

    // (c)
    //   Direction d = (Direction)7;
    //   → d.ToString() は何を返しますか
    public const string Ex1c = ""; // TODO

    // (d)
    //   Item item = new Item();
    //   → item.Rarity.ToString() は何を返しますか
    public const string Ex1d = ""; // TODO

    // (e)
    //   int n = (int)ItemRarity.Epic;
    //   → n はいくつですか
    public const int Ex1e = 0; // TODO

    // (f)
    //   bool b = ItemRarity.Common < ItemRarity.Epic;
    //   → b は true と false のどちらですか
    public const bool Ex1f = false; // TODO

    // ===== 演習2 [★☆☆ 基礎]: 状態を画面に出す文字列にする（switch） =====
    // 敵の頭の上に、今の状態を日本語で表示します。state に対応する文字列を返してください。
    //   Idle → "待機中"    Chase → "追跡中"    Attack → "攻撃中"    Dead → "撃破"
    // EnemyState のどのメンバーにも当たらない値（(EnemyState)99 など）が渡されたときは "不明" を返します。
    // 例: StateLabel(EnemyState.Chase) → "追跡中"    StateLabel((EnemyState)99) → "不明"
    public static string StateLabel(EnemyState state)
    {
        return ""; // TODO
    }

    // ===== 演習3 [★☆☆ 基礎]: 向きを90度回す（enum と整数の変換） =====
    // Direction は、Up・Right・Down・Left の順に、時計回りに並んでいます（Types.cs）。
    // TurnRight は、d から右（時計回り）に90度回った向きを返します。TurnLeft は、左（反時計回り）に90度回った向きを返します。
    // 4つの向きを if や switch で1つずつ書き分けずに、enum と int の変換と、% を使って書いてください。
    // ヒント: TurnLeft で Up(0) から 1 を引くと -1 になります。負にならないように 3 を足してから % 4 を取るとうまくいきます。
    // 例: TurnRight(Up) → Right    TurnRight(Left) → Up
    //     TurnLeft(Right) → Up    TurnLeft(Up) → Left
    public static Direction TurnRight(Direction d)
    {
        return d; // TODO
    }

    public static Direction TurnLeft(Direction d)
    {
        return d; // TODO
    }

    // ===== 演習4 [★★☆ 標準]: 距離と HP から状態を決める（境界の値） =====
    // 敵の HP と、プレイヤーまでの距離から、敵がとるべき状態を返します。上から順に調べ、最初に当てはまったものを返します。
    // - hp が 0 以下なら Dead（距離に関係なく）
    // - distance が GameRules.AttackRange（1.5）以下なら Attack
    // - distance が GameRules.ChaseRange（8）以下なら Chase
    // - それ以外は Idle
    // ヒント: 優先度の高い Dead → Attack → Chase → Idle の順に if で調べると条件が重なりません。
    // 例: (30, 1.5) → Attack    (30, 1.6) → Chase    (30, 8) → Chase    (30, 8.5) → Idle
    //     (0, 1) → Dead    (-5, 100) → Dead    (1, 100) → Idle
    public static EnemyState DecideState(int hp, float distance)
    {
        return EnemyState.Idle; // TODO
    }

    // ===== 演習5 [★★☆ 標準]: 状態ごとの敵の数を数える（Dictionary） =====
    // states には、ステージにいる敵の状態が1体ぶんずつ入っています。状態ごとに、その状態の敵が何体いるかを数えて返します。
    // - 1体もいない状態は、キーに含めません
    // - states そのものが null なら、空の Dictionary（キーが1つもない Dictionary）を返します。null は返しません
    // ヒント: counts.ContainsKey(state) でキーの有無を確認し、初回は counts[state] = 1、2体目以降は counts[state]++ とします。
    // 例: [Idle, Chase, Idle, Dead] → { Idle: 2, Chase: 1, Dead: 1 }（Attack のキーはありません）
    //     [] → { }    null → { }
    public static Dictionary<EnemyState, int> CountByState(List<EnemyState> states)
    {
        return null; // TODO
    }
}

// ===== 演習6 [★★☆ 標準]: 鍵のかかるドア（状態遷移と、失敗したときの状態） =====
// ゲームの中でどう動くべきかは、README の「演習6 で作るものが、ゲームの中でどう動くか」に表があります。先に読んでください。
// - 作った直後は、鍵がかかっています（State が DoorState.Locked）
// - Unlock(): 鍵がかかっていれば鍵を開けて Closed にし、true を返します
// - Open(): 閉まっていて鍵がかかっていなければ（Closed なら）開けて Open にし、true を返します
// - Close(): 開いていれば閉めて Closed にし、true を返します
// - Lock(): 閉まっていて鍵がかかっていなければ（Closed なら）鍵をかけて Locked にし、true を返します
// - 上のどれにも当てはまらない操作は失敗です。State は変えずに、false を返します
// ヒント: DoorState の先頭（0）は Closed です。コンストラクタで明示的に Locked を代入してください。
public class Door
{
    public DoorState State { get; private set; }

    public Door()
    {
        // TODO
    }

    public bool Unlock()
    {
        return false; // TODO
    }

    public bool Open()
    {
        return false; // TODO
    }

    public bool Close()
    {
        return false; // TODO
    }

    public bool Lock()
    {
        return false; // TODO
    }
}

// ===== 演習7 [★★★ 応用・設計]: 一定の間隔で作動する罠（時間で切り替わる状態・ITickable） =====
// ゲームの中でどう動くべきかは、README の「演習7 で作るものが、ゲームの中でどう動くか」に表があります。先に読んでください。
// - 作った直後は Off です
// - 状態は Off → Warning → On → Off → … の順に、この順番だけで切り替わります
// - それぞれの状態にとどまる時間は、Off が 2 秒、Warning が 1 秒、On が 1.5 秒です
// - Tick(deltaTime): 今の状態に入ってからの時間に deltaTime を足します。足した結果が、今の状態にとどまる時間以上になったら、
//   次の状態に切り替え、状態に入ってからの時間を 0 に戻します（端数は持ち越しません）
//   1回の Tick で切り替わるのは、多くても1回です。deltaTime には 0 より大きい値が渡されるものとします
// - IsDangerous: On のときだけ true を返します
//
// 書き方のガイド:
//   - 経過時間用のフィールド（private float timeInState;）を足します
//   - 状態を切り替えるときは ChangeState(TrapState next) にまとめ、State の更新と timeInState = 0f をセットにします
//   - 今の状態の待ち時間や次の状態は switch 式または switch 文で求められます
public class Trap : ITickable
{
    public TrapState State { get; private set; }

    public void Tick(float deltaTime)
    {
        // TODO
    }

    public bool IsDangerous => false; // TODO
}

// ===== 演習8 [★★★ 応用・設計]: 警備兵の行動制御（敵 AI・IDamageable） =====
// プレイヤーに近づかれると追いかけてきて、すぐ近くまで来たら攻撃する敵です。
// ゲームの中でどう動くべきかは、README の「演習8 で作るものが、ゲームの中でどう動くか」に表があります。先に読んでください。
// - new Guard() で、Hp 30、State が Idle の状態で作られます（コンストラクタは書いてあります）
// - Tick(deltaTime, distance): distance はプレイヤーまでの距離です。今の State によって、次のように動きます。
//   1回の Tick で切り替わる状態は、多くても1回です
//     Idle:   distance が GameRules.ChaseRange 以下なら Chase にします
//     Chase:  distance が GameRules.AttackRange 以下なら Attack にします（攻撃の準備時間は 0 から数え始めます）。
//             そうでなく、distance が GameRules.ChaseRange より大きければ Idle にします
//     Attack: distance が GameRules.AttackRange より大きければ Chase にし、攻撃の準備時間を 0 に戻します。
//             そうでなければ、攻撃の準備時間に deltaTime を足し、GameRules.AttackPrepTime（1 秒）以上になったら、
//             AttackCount を 1 増やして、攻撃の準備時間を 0 に戻します（State は Attack のままです）
//     Dead:   何もしません
// - TakeDamage(damage): damage が 0 以下か、すでに倒れているなら、何もしません。
//   それ以外は Hp を damage だけ減らします。Hp は 0 より下にしません。Hp が 0 になったら State を Dead にします。
//   倒れずに残ったとき、State が Idle だったら Chase にします（待機中に攻撃されると、プレイヤーに気づいて追いかけ始めます）
// - IsDead: State が Dead なら true を返します
//
// 書き方のガイド:
//   - 攻撃の準備時間用のフィールド（private float attackPrepTimer;）を足します
//   - ChangeState(EnemyState next) を作り、State の変更と一緒に attackPrepTimer = 0f を行うとリセット漏れを防げます
//   - Tick の中では switch (State) を使うと、1回の Tick で複数回遷移するミスを防げます
public class Guard : IDamageable
{
    public EnemyState State { get; private set; }
    public int Hp { get; private set; }

    // これまでに攻撃した回数です
    public int AttackCount { get; private set; }

    public Guard()
    {
        Hp = 30;
    }

    public void Tick(float deltaTime, float distance)
    {
        // TODO
    }

    public void TakeDamage(int damage)
    {
        // TODO
    }

    public bool IsDead => false; // TODO
}
