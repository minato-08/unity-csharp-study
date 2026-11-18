// 採点係。演習を解くためにこのファイルを読む必要はない。
// （第4章くらいまで進むと、ここも全部読めるようになる）

using System;

int passed = 0;
int total = 0;

Console.WriteLine("=== 第1章 演習の採点 ===");
Console.WriteLine();

Check("演習1 AddScore(100, 50)", Exercises.AddScore(100, 50), 150);
Check("演習1 AddScore(0, 0)", Exercises.AddScore(0, 0), 0);

Check("演習2 CalcDamage(30, 12)", Exercises.CalcDamage(30, 12), 18);
Check("演習2 CalcDamage(10, 10)", Exercises.CalcDamage(10, 10), 0);

Check("演習3 TakeDamage(100, 30)", Exercises.TakeDamage(100, 30), 70);
Check("演習3 TakeDamage(5, 5)", Exercises.TakeDamage(5, 5), 0);

CheckFloat("演習4 HpRatio(50, 100)", Exercises.HpRatio(50, 100), 0.5f);
CheckFloat("演習4 HpRatio(1, 3)", Exercises.HpRatio(1, 3), 1f / 3f);
CheckFloat("演習4 HpRatio(100, 100)", Exercises.HpRatio(100, 100), 1f);

Check("演習5 Minutes(125)", Exercises.Minutes(125), 2);
Check("演習5 Minutes(59)", Exercises.Minutes(59), 0);
Check("演習5 Seconds(125)", Exercises.Seconds(125), 5);
Check("演習5 Seconds(60)", Exercises.Seconds(60), 0);

Check("演習6 TimerText(125)", Exercises.TimerText(125), "02:05");
Check("演習6 TimerText(5)", Exercises.TimerText(5), "00:05");
Check("演習6 TimerText(600)", Exercises.TimerText(600), "10:00");

Check("演習7 NameTag(\"Minato\", 3)", Exercises.NameTag("Minato", 3), "Minato Lv.3");
Check("演習7 NameTag(\"Slime\", 12)", Exercises.NameTag("Slime", 12), "Slime Lv.12");

Check("演習8 IsAlive(10)", Exercises.IsAlive(10), true);
Check("演習8 IsAlive(0)", Exercises.IsAlive(0), false);
Check("演習8 IsAlive(-5)", Exercises.IsAlive(-5), false);

CheckFloat("演習9 MoveX(0, 5, 0.5)", Exercises.MoveX(0f, 5f, 0.5f), 2.5f);
CheckFloat("演習9 MoveX(10, -2, 0.25)", Exercises.MoveX(10f, -2f, 0.25f), 9.5f);

Console.WriteLine();
Console.WriteLine($"結果: {passed} / {total}");
if (passed == total)
{
    Console.WriteLine("全問正解。README 最後の「確認クイズ」をやったら第2章へ。");
}

void Check<T>(string label, T actual, T expected)
{
    total++;
    bool ok = Equals(actual, expected);
    Print(label, ok, Show(actual), Show(expected));
}

void CheckFloat(string label, float actual, float expected)
{
    total++;
    bool ok = Math.Abs(actual - expected) < 0.0001f;
    Print(label, ok, actual.ToString(), expected.ToString());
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
