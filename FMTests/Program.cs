using System;
using System.Linq;
using System.Reflection;

namespace FMTests
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            // Simple self-hosted test harness that discovers [TestClass] and [TestMethod]
            // in this assembly and executes them, reporting failures to the console.
            var asm = Assembly.GetExecutingAssembly();
            var testClassAttr = typeof(Microsoft.VisualStudio.TestTools.UnitTesting.TestClassAttribute);
            var testMethodAttr = typeof(Microsoft.VisualStudio.TestTools.UnitTesting.TestMethodAttribute);
            var assertType = typeof(Microsoft.VisualStudio.TestTools.UnitTesting.Assert);

            int total = 0;
            int passed = 0;
            int failed = 0;

            foreach (var type in asm.GetTypes().Where(t => t.IsClass && t.GetCustomAttributes(testClassAttr, inherit: true).Any()))
            {
                object instance = null;
                try { instance = Activator.CreateInstance(type); } catch { }
                foreach (var method in type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                                           .Where(m => m.GetCustomAttributes(testMethodAttr, inherit: true).Any()))
                {
                    total++;
                    try
                    {
                        method.Invoke(instance, null);
                        passed++;
                        Console.WriteLine($"[PASS] {type.FullName}.{method.Name}");
                    }
                    catch (TargetInvocationException tie)
                    {
                        failed++;
                        Console.WriteLine($"[FAIL] {type.FullName}.{method.Name}: {tie.InnerException?.Message ?? tie.Message}");
                    }
                    catch (Exception ex)
                    {
                        failed++;
                        Console.WriteLine($"[FAIL] {type.FullName}.{method.Name}: {ex.Message}");
                    }
                }
            }

            Console.WriteLine($"[RESULT] Total: {total}, Passed: {passed}, Failed: {failed}");
            return failed == 0 ? 0 : 1;
        }
    }
}
