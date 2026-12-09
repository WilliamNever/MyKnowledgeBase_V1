using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Net6Test.Models;

namespace Net6Test.TestGroups
{
    public class CollectionListTest
    {
        public static void DictionaryTest()
        {
            var dic = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            dic.Add("AA", "aa");
            //dic.Add("Aa", "aa");
            var aVle = dic["aa"];
        }
        public static async Task ArrayList_Test()
        {
            var lst = new List<BaseStringIndex> {
                new BaseStringIndex { PV = 1 } ,
                new BaseStringIndex { PV = 2 } ,
                new BaseStringIndex { PV = 3 } ,
                new BaseStringIndex { PV = 4 } ,
                new BaseStringIndex { PV = 5 } ,
            };
            var nlst = lst;//.ToList();//.Where(x => x.PV < 3)
            lst.RemoveAll(x => x.PV < 3);
            var n1lst = nlst.ToList();
        }
        public async static Task DictionaryExtensionsModel_Test()
        {
            var dcEx = new DictionaryExtensionsModel();
            dcEx.AddKeyValue("ss", "aa");
            var deVle = dcEx["Ss"];

            DictionaryInsightEx dcIEx = new DictionaryInsightEx();
            dcIEx.AddOrUpdate("ss", "aa");
            var deVle1 = dcIEx["Ss"];
            dcIEx["xM"] = "xmVle";
            var deVle2 = dcIEx["Ss1"];
        }

        public async static Task NestListToExtraList_Test(IServiceProvider provider)
        {
            var oriList = new BSList
            {
                Name = "Base",
                Descriptions = new List<string> { "d1", "d2", "d3" }
            };
            var imap = provider.GetService<IMapper>();
            var list = oriList.Descriptions.Select(x => { var mp = new BSList { Name = oriList.Name, Description = x }; return mp; });
        }

        public class BSList : BSBase
        {
            public List<string> Descriptions { get; set; }
        }
        public class BSBase
        {
            public string Name { get; set; }
            public string Description { get; set; }

            public override int GetHashCode()
            {
                return Name.GetHashCode();
            }
            public override bool Equals(object? obj)
            {
                return GetHashCode() == obj?.GetHashCode();
            }
        }

        /// <summary>
        /// To remove the duplicate elemants automatically
        /// Must to override GetHashCode() and Equals()‌ methods for custome data type, as BSBase showed.
        /// </summary>
        /// <returns></returns>
        public static async Task HashSet_Test()
        {
            var list = new List<int>();
            for (int i = 0; i < 10; i++)
            {
                list.Add(i);
                list.Add(i);
            }
            var rsl = list.ToHashSet();

            var lst1 = new List<BSBase>();
            for (int i = 0; i < 10; i++)
            {
                lst1.Add(new BSBase { Name = $"{i}" });
                lst1.Add(new BSBase { Name = $"{i}" });
            }
            lst1[5].Name = $"XXX";
            var rsl1 = lst1.ToHashSet();
            lst1[4].Name = $"XXX";
            var rsl1_1 = rsl1.ToHashSet();
            var rsl1_2 = lst1.ToHashSet();
            //lst1[4].Name = $"XXX1";
            //lst1[5].Name = $"XXX2";
            rsl1.ElementAt(0).Name = $"XXX";
            rsl1.Add(new BSBase { Name = $"XXX1" });
            rsl1.Add(new BSBase { Name = $"XXX" });
            var bRsl1 = rsl1.Contains(new BSBase { Name = $"XXX" });
        }
    }
}
