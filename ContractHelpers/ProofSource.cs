namespace CSharpV.Contracts;

/// <summary>
/// Provides the source of the class <c>Proof</c>, which declares the helpers for the conditions of contracts.
/// </summary>
/// <remarks>
/// A tool that binds conditions parses <see cref="Text"/> with C# 14, in a compilation of its own with the references of the project, and references this
/// compilation directly, without emitting it. The project keeps its version of C#, and can target any framework: this compilation has errors if the framework has
/// no spans, or doesn't support the <c>allows ref struct</c> constraint, but the conditions are bound all the same.
/// </remarks>
public static class ProofSource
{
    /// <summary>
    /// The namespace of the class.
    /// </summary>
    public const string NamespaceName = "CSharpV.Contracts";

    /// <summary>
    /// The name of the class.
    /// </summary>
    public const string ClassName = "Proof";

    /// <summary>
    /// Gets the source of the class.
    /// </summary>
    public static string Text
        => """
        #nullable enable

        namespace CSharpV.Contracts;

        using System;
        using System.Collections.Generic;

        /// <summary>
        /// Provides helpers for the conditions of contracts. They have a meaning only for the C#V contract verification, and never run.
        /// </summary>
        public static class Proof
        {
            private const string Message = "The helpers of the Proof class can be used only in the conditions of contracts.";

            extension<T>(ReadOnlySpan<T> span)
            {
                /// <summary>
                /// Gets the elements of this span, as a sequence.
                /// </summary>
                public IReadOnlyList<T> Content => throw new InvalidOperationException(Message);
            }

            extension<T>(Span<T> span)
            {
                /// <summary>
                /// Gets the elements of this span, as a sequence.
                /// </summary>
                public IReadOnlyList<T> Content => throw new InvalidOperationException(Message);
            }

            extension<T>(IEnumerable<T> items)
            {
                /// <summary>
                /// Gets the elements of this array or collection, as a sequence.
                /// </summary>
                public IReadOnlyList<T> Content => throw new InvalidOperationException(Message);
            }

            /// <summary>
            /// Gets the parts of a text between separators, as <c>text.Split(separator)</c> returns them.
            /// </summary>
            /// <param name="text">The text.</param>
            /// <param name="separator">The separator.</param>
            public static IReadOnlyList<string> Split(string text, char separator)
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that a condition is true for every two elements, the first one being before the second.
            /// </summary>
            /// <typeparam name="T">The type of the elements.</typeparam>
            /// <param name="items">The elements.</param>
            /// <param name="condition">The condition on two elements.</param>
            public static bool ForAllPairs<T>(IEnumerable<T> items, Func<T, T, bool> condition)
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// Names the result that an ordinary method returns for its arguments.
            /// </summary>
            /// <param name="result">The call of the method.</param>
            public static bool Succeeds(bool result)
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that a value, and everything that can be reached from it, is the same as on entry. Only in postconditions.
            /// </summary>
            /// <typeparam name="T">The type of the value.</typeparam>
            /// <param name="value">The value.</param>
            public static bool IsUnmodified<T>(T value)
                where T : allows ref struct
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that two collections have the same elements, each one the same number of times, in any order.
            /// </summary>
            /// <typeparam name="T">The type of the elements.</typeparam>
            /// <param name="items">The first collection.</param>
            /// <param name="other">The second collection.</param>
            public static bool HasSameElements<T>(IEnumerable<T> items, IEnumerable<T> other)
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that an object was created during the call. Only in postconditions.
            /// </summary>
            /// <typeparam name="T">The type of the object.</typeparam>
            /// <param name="value">The object.</param>
            public static bool IsNew<T>(T value)
                where T : class
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that a call, with its arguments, returns without throwing an exception.
            /// </summary>
            /// <typeparam name="T">The type of the value that the call returns.</typeparam>
            /// <param name="call">The call.</param>
            public static bool IsSafeCall<T>(T call)
                where T : allows ref struct
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that the exact result of a calculation is in the range of its type.
            /// </summary>
            /// <typeparam name="T">The type of the calculation.</typeparam>
            /// <param name="calculation">The calculation.</param>
            public static bool Fits<T>(T calculation)
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that no object that existed on entry has changed. Only in postconditions.
            /// </summary>
            public static bool ModifiesOnly()
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that no object that existed on entry has changed, except the arguments. Only in postconditions.
            /// </summary>
            /// <typeparam name="T1">The type of <paramref name="value1"/>.</typeparam>
            /// <param name="value1">An object that can change, or a tuple of objects that can change.</param>
            public static bool ModifiesOnly<T1>(T1 value1)
                where T1 : allows ref struct
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that no object that existed on entry has changed, except the arguments. Only in postconditions.
            /// </summary>
            /// <typeparam name="T1">The type of <paramref name="value1"/>.</typeparam>
            /// <typeparam name="T2">The type of <paramref name="value2"/>.</typeparam>
            /// <param name="value1">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value2">An object that can change, or a tuple of objects that can change.</param>
            public static bool ModifiesOnly<T1, T2>(T1 value1, T2 value2)
                where T1 : allows ref struct
                where T2 : allows ref struct
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that no object that existed on entry has changed, except the arguments. Only in postconditions.
            /// </summary>
            /// <typeparam name="T1">The type of <paramref name="value1"/>.</typeparam>
            /// <typeparam name="T2">The type of <paramref name="value2"/>.</typeparam>
            /// <typeparam name="T3">The type of <paramref name="value3"/>.</typeparam>
            /// <param name="value1">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value2">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value3">An object that can change, or a tuple of objects that can change.</param>
            public static bool ModifiesOnly<T1, T2, T3>(T1 value1, T2 value2, T3 value3)
                where T1 : allows ref struct
                where T2 : allows ref struct
                where T3 : allows ref struct
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that no object that existed on entry has changed, except the arguments. Only in postconditions.
            /// </summary>
            /// <typeparam name="T1">The type of <paramref name="value1"/>.</typeparam>
            /// <typeparam name="T2">The type of <paramref name="value2"/>.</typeparam>
            /// <typeparam name="T3">The type of <paramref name="value3"/>.</typeparam>
            /// <typeparam name="T4">The type of <paramref name="value4"/>.</typeparam>
            /// <param name="value1">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value2">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value3">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value4">An object that can change, or a tuple of objects that can change.</param>
            public static bool ModifiesOnly<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4)
                where T1 : allows ref struct
                where T2 : allows ref struct
                where T3 : allows ref struct
                where T4 : allows ref struct
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that no object that existed on entry has changed, except the arguments. Only in postconditions.
            /// </summary>
            /// <typeparam name="T1">The type of <paramref name="value1"/>.</typeparam>
            /// <typeparam name="T2">The type of <paramref name="value2"/>.</typeparam>
            /// <typeparam name="T3">The type of <paramref name="value3"/>.</typeparam>
            /// <typeparam name="T4">The type of <paramref name="value4"/>.</typeparam>
            /// <typeparam name="T5">The type of <paramref name="value5"/>.</typeparam>
            /// <param name="value1">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value2">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value3">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value4">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value5">An object that can change, or a tuple of objects that can change.</param>
            public static bool ModifiesOnly<T1, T2, T3, T4, T5>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5)
                where T1 : allows ref struct
                where T2 : allows ref struct
                where T3 : allows ref struct
                where T4 : allows ref struct
                where T5 : allows ref struct
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that no object that existed on entry has changed, except the arguments. Only in postconditions.
            /// </summary>
            /// <typeparam name="T1">The type of <paramref name="value1"/>.</typeparam>
            /// <typeparam name="T2">The type of <paramref name="value2"/>.</typeparam>
            /// <typeparam name="T3">The type of <paramref name="value3"/>.</typeparam>
            /// <typeparam name="T4">The type of <paramref name="value4"/>.</typeparam>
            /// <typeparam name="T5">The type of <paramref name="value5"/>.</typeparam>
            /// <typeparam name="T6">The type of <paramref name="value6"/>.</typeparam>
            /// <param name="value1">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value2">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value3">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value4">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value5">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value6">An object that can change, or a tuple of objects that can change.</param>
            public static bool ModifiesOnly<T1, T2, T3, T4, T5, T6>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6)
                where T1 : allows ref struct
                where T2 : allows ref struct
                where T3 : allows ref struct
                where T4 : allows ref struct
                where T5 : allows ref struct
                where T6 : allows ref struct
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that no object that existed on entry has changed, except the arguments. Only in postconditions.
            /// </summary>
            /// <typeparam name="T1">The type of <paramref name="value1"/>.</typeparam>
            /// <typeparam name="T2">The type of <paramref name="value2"/>.</typeparam>
            /// <typeparam name="T3">The type of <paramref name="value3"/>.</typeparam>
            /// <typeparam name="T4">The type of <paramref name="value4"/>.</typeparam>
            /// <typeparam name="T5">The type of <paramref name="value5"/>.</typeparam>
            /// <typeparam name="T6">The type of <paramref name="value6"/>.</typeparam>
            /// <typeparam name="T7">The type of <paramref name="value7"/>.</typeparam>
            /// <param name="value1">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value2">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value3">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value4">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value5">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value6">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value7">An object that can change, or a tuple of objects that can change.</param>
            public static bool ModifiesOnly<T1, T2, T3, T4, T5, T6, T7>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6, T7 value7)
                where T1 : allows ref struct
                where T2 : allows ref struct
                where T3 : allows ref struct
                where T4 : allows ref struct
                where T5 : allows ref struct
                where T6 : allows ref struct
                where T7 : allows ref struct
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that no object that existed on entry has changed, except the arguments. Only in postconditions.
            /// </summary>
            /// <typeparam name="T1">The type of <paramref name="value1"/>.</typeparam>
            /// <typeparam name="T2">The type of <paramref name="value2"/>.</typeparam>
            /// <typeparam name="T3">The type of <paramref name="value3"/>.</typeparam>
            /// <typeparam name="T4">The type of <paramref name="value4"/>.</typeparam>
            /// <typeparam name="T5">The type of <paramref name="value5"/>.</typeparam>
            /// <typeparam name="T6">The type of <paramref name="value6"/>.</typeparam>
            /// <typeparam name="T7">The type of <paramref name="value7"/>.</typeparam>
            /// <typeparam name="TRest">The type of <paramref name="rest"/>.</typeparam>
            /// <param name="value1">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value2">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value3">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value4">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value5">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value6">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="value7">An object that can change, or a tuple of objects that can change.</param>
            /// <param name="rest">An object that can change, or a tuple of objects that can change.</param>
            public static bool ModifiesOnly<T1, T2, T3, T4, T5, T6, T7, TRest>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6, T7 value7, TRest rest)
                where T1 : allows ref struct
                where T2 : allows ref struct
                where T3 : allows ref struct
                where T4 : allows ref struct
                where T5 : allows ref struct
                where T6 : allows ref struct
                where T7 : allows ref struct
                where TRest : allows ref struct
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that a condition is true for every position of a range.
            /// </summary>
            /// <param name="start">The first position.</param>
            /// <param name="end">The position after the last one.</param>
            /// <param name="condition">The condition on a position.</param>
            public static bool ForAll(int start, int end, Func<int, bool> condition)
                => throw new InvalidOperationException(Message);

            /// <summary>
            /// States that a condition is true for at least one position of a range.
            /// </summary>
            /// <param name="start">The first position.</param>
            /// <param name="end">The position after the last one.</param>
            /// <param name="condition">The condition on a position.</param>
            public static bool Exists(int start, int end, Func<int, bool> condition)
                => throw new InvalidOperationException(Message);
        }

        """;
}
