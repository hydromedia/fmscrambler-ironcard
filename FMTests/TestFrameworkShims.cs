using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class TestClassAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class TestMethodAttribute : Attribute { }

    public static class Assert
    {
        public static void AreEqual<T>(T expected, T actual, string message = null)
        {
            if (!object.Equals(expected, actual))
                throw new Exception($"Assert.AreEqual failed. Expected: {expected}, Actual: {actual}. {message}");
        }

        public static void AreNotEqual<T>(T notExpected, T actual, string message = null)
        {
            if (object.Equals(notExpected, actual))
                throw new Exception($"Assert.AreNotEqual failed. NotExpected: {notExpected}, Actual: {actual}. {message}");
        }

        public static void IsTrue(bool condition, string message = null)
        {
            if (!condition) throw new Exception($"Assert.IsTrue failed. {message}");
        }

        public static void IsFalse(bool condition, string message = null)
        {
            if (condition) throw new Exception($"Assert.IsFalse failed. {message}");
        }

        public static void IsNotNull(object obj, string message = null)
        {
            if (obj == null) throw new Exception($"Assert.IsNotNull failed. {message}");
        }

        public static void IsNull(object obj, string message = null)
        {
            if (obj != null) throw new Exception($"Assert.IsNull failed. {message}");
        }

        public static void Fail(string message = null)
        {
            throw new Exception(message ?? "Assert.Fail called.");
        }
    }

    public static class CollectionAssert
    {
        public static void AllItemsAreNotNull(System.Collections.IEnumerable collection, string message = null)
        {
            foreach (var item in collection)
            {
                if (item == null) throw new Exception($"CollectionAssert.AllItemsAreNotNull failed. {message}");
            }
        }

        public static void AreEqual(System.Collections.ICollection expected, System.Collections.ICollection actual, string message = null)
        {
            if (expected.Count != actual.Count)
                throw new Exception($"CollectionAssert.AreEqual failed (count mismatch). {message}");
        }
    }
}