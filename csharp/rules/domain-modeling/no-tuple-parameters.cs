using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SemgrepTests;

public sealed record NamedRange(int Start, int End);

// ruleid: csharp-no-tuple-parameters
public sealed record BadTupleRecord(string Policy, (DateOnly Start, DateOnly End) Dates);

// ruleid: csharp-no-tuple-parameters
public sealed record BadTupleRecordWithBody(string Policy, (int Min, int Max) Bounds)
{
    public int Span => Bounds.Max - Bounds.Min;
}

// ruleid: csharp-no-tuple-parameters
public readonly record struct BadTupleRecordStruct((int X, int Y) Point);

// ruleid: csharp-no-tuple-parameters
public sealed class BadPrimaryCtorClass((string Key, string Value) entry)
{
    public string Key => entry.Key;
}

// ruleid: csharp-no-tuple-parameters
public delegate void BadTupleDelegate((string Host, int Port) endpoint);

// ok: csharp-no-tuple-parameters
public sealed record GoodFlatRecord(string Policy, DateOnly Start, DateOnly End);

// ok: csharp-no-tuple-parameters
public sealed record GoodValueObjectRecord(string Policy, NamedRange Range);

public interface ITupleCases
{
    // ruleid: csharp-no-tuple-parameters
    void BadInterfaceTupleParam((int Start, int End) range);

    // ruleid: csharp-no-tuple-parameters
    void BadInterfaceGenericTupleParam(IEnumerable<(string Key, int Count)> counts);

    // ok: csharp-no-tuple-parameters
    void GoodInterfaceExplicitParams(int start, int end);
}

public abstract class BaseTupleOverride
{
    // ruleid: csharp-no-tuple-parameters
    public abstract void Handle((int A, int B) pair);
}

public sealed class ConcreteTupleOverride : BaseTupleOverride
{
    // ok: csharp-no-tuple-parameters
    public override void Handle((int A, int B) pair)
    {
        _ = pair;
    }
}

public sealed class TupleConstructorCases
{
    private readonly int _sum;

    // ruleid: csharp-no-tuple-parameters
    public TupleConstructorCases((int Left, int Right) pair)
    {
        _sum = pair.Left + pair.Right;
    }

    // ruleid: csharp-no-tuple-parameters
    private TupleConstructorCases(Tuple<int, int> pair) =>
        _sum = pair.Item1 + pair.Item2;

    // ok: csharp-no-tuple-parameters
    public TupleConstructorCases(int left, int right)
    {
        _sum = left + right;
    }
}

public static class TupleMethodCases
{
    // ruleid: csharp-no-tuple-parameters
    public static void BadNamedValueTupleParam(string prefix, (int Start, int End) range)
    {
        _ = prefix;
        _ = range;
    }

    // ruleid: csharp-no-tuple-parameters
    public static void BadUnnamedValueTupleParam((string, int) pair)
    {
        _ = pair;
    }

    // ruleid: csharp-no-tuple-parameters
    public static int BadExpressionBodiedValueTuple(int id, (string Host, int Port) target) =>
        id + target.Port + target.Host.Length;

    // ruleid: csharp-no-tuple-parameters
    public static void BadSystemTupleParam(Tuple<string, int> pair)
    {
        _ = pair;
    }

    // ruleid: csharp-no-tuple-parameters
    public static void BadExplicitValueTupleParam(ValueTuple<string, int> pair)
    {
        _ = pair;
    }

    // ruleid: csharp-no-tuple-parameters
    public static void BadGenericWrappedTupleParam(IReadOnlyList<(string Code, int Qty)> items)
    {
        _ = items;
    }

    // ok: csharp-no-tuple-parameters
    public static void GoodExplicitParams(string prefix, int start, int end)
    {
        _ = prefix;
        _ = start + end;
    }

    // ok: csharp-no-tuple-parameters
    public static void GoodNamedRecordParam(string prefix, NamedRange range)
    {
        _ = prefix;
        _ = range.Start + range.End;
    }

    // ok: csharp-no-tuple-parameters
    public static void GoodFuncParam(Func<int, string> formatter)
    {
        _ = formatter(1);
    }

    // ok: csharp-no-tuple-parameters
    public static (int First, int Second) GoodTupleReturnType(int value)
    {
        var (a, b) = (value, value + 1);
        return (a, b);
    }

    // ok: csharp-no-tuple-parameters
    public static Task<(string Key, string Value)> GoodAsyncTupleReturn(int index) =>
        Task.FromResult(($"k-{index}", $"v-{index}"));
}
