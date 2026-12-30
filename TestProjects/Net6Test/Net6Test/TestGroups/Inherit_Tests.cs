
using Net6Test.Models;

namespace Net6Test.TestGroups
{
    public class Inherit_Tests
    {
        public static async Task TemplateInherit_V1()
        {
            var smp = new SmpModel() { Attemp = 100, Id = 1, Key = "XXX" };
            var smd = new SimpleModel() { Description = "des", Id = 2, Name = "NName", Type = "tttpe" };

            WriteObj(smp);
            WriteObj(smd);
            WriteObj(1);
            WriteObj("xxvv");
        }
        private static void WriteObj<T>(T obj)
        {
            Console.WriteLine(obj?.ToString());
        }
    }
}
