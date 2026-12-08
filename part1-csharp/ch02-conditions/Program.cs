// 採点係。演習を解くためにこのファイルを読む必要はない。
// （第4章くらいまで進むと、ここも全部読めるようになる）

using System;

int passed = 0;
int total = 0;

Console.WriteLine("=== 第2章 演習の採点 ===");
Console.WriteLine();

Check("演習1 CalcDamage(30, 12)", Exercises.CalcDamage(30, 12), 18);
Check("演習1 CalcDamage(10, 50)", Exercises.CalcDamage(10, 50), 1);
Check("演習1 CalcDamage(10, 10)", Exercises.CalcDamage(10, 10), 1);
Check("演習1 CalcDamage(10, 9)", Exercises.CalcDamage(10, 9), 1);

Check("演習2 ClampHp(-20, 100)", Exercises.ClampHp(-20, 100), 0);
Check("演習2 ClampHp(130, 100)", Exercises.ClampHp(130, 100), 100);
Check("演習2 ClampHp(70, 100)", Exercises.ClampHp(70, 100), 70);
Check("演習2 ClampHp(100, 100)", Exercises.ClampHp(100, 100), 100);

Check("演習3 CanBuy(500, 300, false)", Exercises.CanBuy(500, 300, false), true);
Check("演習3 CanBuy(300, 300, false)", Exercises.CanBuy(300, 300, false), true);
Check("演習3 CanBuy(500, 300, true)", Exercises.CanBuy(500, 300, true), false);
Check("演習3 CanBuy(100, 300, false)", Exercises.CanBuy(100, 300, false), false);

Check("演習4 Rank(1200)", Exercises.Rank(1200), "S");
Check("演習4 Rank(1000)", Exercises.Rank(1000), "S");
Check("演習4 Rank(500)", Exercises.Rank(500), "A");
Check("演習4 Rank(499)", Exercises.Rank(499), "B");
Check("演習4 Rank(100)", Exercises.Rank(100), "B");
Check("演習4 Rank(99)", Exercises.Rank(99), "C");

Check("演習5 FinalDamage(15, true)", Exercises.FinalDamage(15, true), 30);
Check("演習5 FinalDamage(15, false)", Exercises.FinalDamage(15, false), 15);

Check("演習6 ItemName(1)", Exercises.ItemName(1), "ポーション");
Check("演習6 ItemName(2)", Exercises.ItemName(2), "エーテル");
Check("演習6 ItemName(3)", Exercises.ItemName(3), "エリクサー");
Check("演習6 ItemName(9)", Exercises.ItemName(9), "？？？");
Check("演習6 ItemName(0)", Exercises.ItemName(0), "？？？");

Check("演習7 HpBarColor(80, 100)", Exercises.HpBarColor(80, 100), "green");
Check("演習7 HpBarColor(51, 100)", Exercises.HpBarColor(51, 100), "green");
Check("演習7 HpBarColor(50, 100)", Exercises.HpBarColor(50, 100), "yellow");
Check("演習7 HpBarColor(30, 100)", Exercises.HpBarColor(30, 100), "yellow");
Check("演習7 HpBarColor(1, 3)", Exercises.HpBarColor(1, 3), "yellow");
Check("演習7 HpBarColor(20, 100)", Exercises.HpBarColor(20, 100), "red");
Check("演習7 HpBarColor(0, 100)", Exercises.HpBarColor(0, 100), "red");

Check("演習8 CanJump(true, 0, 1)", Exercises.CanJump(true, 0, 1), true);
Check("演習8 CanJump(true, 5, 1)", Exercises.CanJump(true, 5, 1), true);
Check("演習8 CanJump(false, 0, 1)", Exercises.CanJump(false, 0, 1), true);
Check("演習8 CanJump(false, 1, 1)", Exercises.CanJump(false, 1, 1), false);
Check("演習8 CanJump(false, 1, 2)", Exercises.CanJump(false, 1, 2), true);
Check("演習8 CanJump(false, 0, 0)", Exercises.CanJump(false, 0, 0), false);

Check("演習9 ReceiveDamage(50, 20, false)", Exercises.ReceiveDamage(50, 20, false), 30);
Check("演習9 ReceiveDamage(50, 20, true)", Exercises.ReceiveDamage(50, 20, true), 50);
Check("演習9 ReceiveDamage(10, 30, false)", Exercises.ReceiveDamage(10, 30, false), 0);
Check("演習9 ReceiveDamage(10, 30, true)", Exercises.ReceiveDamage(10, 30, true), 10);
Check("演習9 ReceiveDamage(30, 30, false)", Exercises.ReceiveDamage(30, 30, false), 0);

Console.WriteLine();
Console.WriteLine($"結果: {passed} / {total}");
if (passed == total)
{
    Console.WriteLine("全問正解。README 最後の「確認クイズ」をやったら第3章へ。");
}

void Check<T>(string label, T actual, T expected)
{
    total++;
    bool ok = Equals(actual, expected);
    Print(label, ok, Show(actual), Show(expected));
}

void Print(string label, bool ok, string actual, string expected)
{
    if (ok)
    {
        passed++;
        Console.WriteLine($"✅ {label}");
    }
    else
    {
        Console.WriteLine($"❌ {label}  → あなたの答え: {actual} / 正解: {expected}");
    }
}

string Show<T>(T value)
{
    if (value is string s) return $"\"{s}\"";
    return value?.ToString() ?? "null";
}
