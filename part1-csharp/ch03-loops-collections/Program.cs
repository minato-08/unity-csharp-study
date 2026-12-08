// 採点係。演習を解くためにこのファイルを読む必要はない。
// （第4章くらいまで進むと、ここも全部読めるようになる）

using System;
using System.Collections.Generic;

int passed = 0;
int total = 0;

Console.WriteLine("=== 第3章 演習の採点 ===");
Console.WriteLine();

Check("演習1 Sum({ 10, 20, 30 })", Exercises.Sum(new int[] { 10, 20, 30 }), 60);
Check("演習1 Sum({ 7 })", Exercises.Sum(new int[] { 7 }), 7);
Check("演習1 Sum({ 5, -5, 3 })", Exercises.Sum(new int[] { 5, -5, 3 }), 3);
Check("演習1 Sum({ })", Exercises.Sum(new int[] { }), 0);

Check("演習2 CountAlive({ 10, 0, 5, -3 })", Exercises.CountAlive(new int[] { 10, 0, 5, -3 }), 2);
Check("演習2 CountAlive({ 1, 1, 1 })", Exercises.CountAlive(new int[] { 1, 1, 1 }), 3);
Check("演習2 CountAlive({ 0, 0 })", Exercises.CountAlive(new int[] { 0, 0 }), 0);

Check("演習3 MaxDamage({ 12, 45, 7 })", Exercises.MaxDamage(new int[] { 12, 45, 7 }), 45);
Check("演習3 MaxDamage({ 99, 3 })", Exercises.MaxDamage(new int[] { 99, 3 }), 99);
Check("演習3 MaxDamage({ 3, 8, 20 })", Exercises.MaxDamage(new int[] { 3, 8, 20 }), 20);
Check("演習3 MaxDamage({ -5, -2 })", Exercises.MaxDamage(new int[] { -5, -2 }), -2);

string[] bag = { "剣", "盾", "薬", "盾" };
Check("演習4 IndexOf({ 剣, 盾, 薬, 盾 }, \"剣\")", Exercises.IndexOf(bag, "剣"), 0);
Check("演習4 IndexOf({ 剣, 盾, 薬, 盾 }, \"盾\")", Exercises.IndexOf(bag, "盾"), 1);
Check("演習4 IndexOf({ 剣, 盾, 薬, 盾 }, \"薬\")", Exercises.IndexOf(bag, "薬"), 2);
Check("演習4 IndexOf({ 剣, 盾, 薬, 盾 }, \"弓\")", Exercises.IndexOf(bag, "弓"), -1);

int[] party = { 50, 10, 30 };
CheckSeq("演習5 DamageAll({ 50, 10, 30 }, 20)", Exercises.DamageAll(party, 20), new int[] { 30, 0, 10 });
CheckSeq("演習5 元の配列が書き換えられていない", party, new int[] { 50, 10, 30 });
CheckSeq("演習5 DamageAll({ 5 }, 100)", Exercises.DamageAll(new int[] { 5 }, 100), new int[] { 0 });
CheckSeq("演習5 DamageAll({ }, 10)", Exercises.DamageAll(new int[] { }, 10), new int[] { });

CheckSeq("演習6 AliveOnly([30, 0, 15, -5, 8])", Exercises.AliveOnly(new List<int> { 30, 0, 15, -5, 8 }), new List<int> { 30, 15, 8 });
CheckSeq("演習6 AliveOnly([0, 0])", Exercises.AliveOnly(new List<int> { 0, 0 }), new List<int>());
CheckSeq("演習6 AliveOnly([1, 2])", Exercises.AliveOnly(new List<int> { 1, 2 }), new List<int> { 1, 2 });

var prices = new Dictionary<string, int> { { "薬", 50 }, { "剣", 300 } };
Check("演習7 TotalPrice({ 薬, 薬, 剣 })", Exercises.TotalPrice(prices, new string[] { "薬", "薬", "剣" }), 400);
Check("演習7 TotalPrice({ 薬, 謎の石 })", Exercises.TotalPrice(prices, new string[] { "薬", "謎の石" }), 50);
Check("演習7 TotalPrice({ 謎の石 })", Exercises.TotalPrice(prices, new string[] { "謎の石" }), 0);
Check("演習7 TotalPrice({ })", Exercises.TotalPrice(prices, new string[] { }), 0);

Check("演習8 LongestCombo({ T, T, F, T, T, T, F })", Exercises.LongestCombo(new bool[] { true, true, false, true, true, true, false }), 3);
Check("演習8 LongestCombo({ T, T, T, F, T })", Exercises.LongestCombo(new bool[] { true, true, true, false, true }), 3);
Check("演習8 LongestCombo({ F, T, T })", Exercises.LongestCombo(new bool[] { false, true, true }), 2);
Check("演習8 LongestCombo({ F, F })", Exercises.LongestCombo(new bool[] { false, false }), 0);
Check("演習8 LongestCombo({ })", Exercises.LongestCombo(new bool[] { }), 0);

Check("演習9 NearestAlive({ 5, 2, 8 }, { 10, 0, 3 })", Exercises.NearestAlive(new float[] { 5f, 2f, 8f }, new int[] { 10, 0, 3 }), 0);
Check("演習9 NearestAlive({ 5, 2, 8 }, { 10, 4, 3 })", Exercises.NearestAlive(new float[] { 5f, 2f, 8f }, new int[] { 10, 4, 3 }), 1);
Check("演習9 NearestAlive({ 9, 4, 1 }, { 0, 1, 1 })", Exercises.NearestAlive(new float[] { 9f, 4f, 1f }, new int[] { 0, 1, 1 }), 2);
Check("演習9 NearestAlive({ 3, 3 }, { 1, 1 })", Exercises.NearestAlive(new float[] { 3f, 3f }, new int[] { 1, 1 }), 0);
Check("演習9 NearestAlive({ 5 }, { 0 })", Exercises.NearestAlive(new float[] { 5f }, new int[] { 0 }), -1);
Check("演習9 NearestAlive({ }, { })", Exercises.NearestAlive(new float[] { }, new int[] { }), -1);

Console.WriteLine();
Console.WriteLine($"結果: {passed} / {total}");
if (passed == total)
{
    Console.WriteLine("全問正解。README 最後の「確認クイズ」をやったら第4章へ。");
}

void Check<T>(string label, T actual, T expected)
{
    total++;
    bool ok = Equals(actual, expected);
    Print(label, ok, Show(actual), Show(expected));
}

void CheckSeq(string label, IList<int> actual, IList<int> expected)
{
    total++;
    bool ok = actual != null && actual.Count == expected.Count;
    if (ok)
    {
        for (int i = 0; i < expected.Count; i++)
        {
            if (actual[i] != expected[i])
            {
                ok = false;
                break;
            }
        }
    }
    Print(label, ok, ShowSeq(actual), ShowSeq(expected));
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

string ShowSeq(IList<int> values)
{
    if (values == null) return "null";
    return "{ " + string.Join(", ", values) + " }";
}
