using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using System.Text;

namespace Net6Test.TestGroups
{
    public class FileStream_Test
    {
        public static async Task FileWrite_Test()
        {
            var dirtry = @"D:\DLUPLTestFolders\CNOFeed\DDIItemConfiguratorService\Backup";
            var flst = Directory.GetFiles(dirtry,".xml");

            var sourcePath = @"D:\Temp\DDIItemConfigurationService\ACTB1.xml";
            var sourcePath1 = @"D:\Temp\DDIItemConfigurationService";
            var exists = File.Exists(sourcePath1);
            var txt = File.ReadAllText(sourcePath);
            var destinationPath = "D:\\Temp\\DDIItemConfigurationService\\aa.txt";
            await File.WriteAllTextAsync(destinationPath, null);
            //using var streamWriter = new FileStream(destinationPath, FileMode.Create,
            //    FileAccess.Write,
            //    FileShare.None, 81920, useAsync: false
            //);
            //await streamWriter.WriteAsync(Encoding.UTF8.GetBytes(txt));
            //throw new Exception();
        }
    }
}
