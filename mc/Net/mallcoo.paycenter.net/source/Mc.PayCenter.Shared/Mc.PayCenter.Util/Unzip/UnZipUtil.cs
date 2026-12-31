using ICSharpCode.SharpZipLib.Zip;

namespace Mc.PayCenter.Util
{
    public class UnZipUtil
    {

        public static bool CreateUnZipFile(string dirPath, string zipFilePath, string unZipType, out string err, string fileName = "")
        {
            err = "";
            if (dirPath == string.Empty)
            {
                err = "要压缩的文件夹不能为空！";
                return false;
            }

            if (!Directory.Exists(dirPath))
            {
                err = "要压缩的文件夹不存在！";
                return false;
            }

            if (zipFilePath == string.Empty)
            {
                if (dirPath.EndsWith("//"))
                {
                    dirPath = dirPath.Substring(0, dirPath.Length - 1);
                }

                zipFilePath = dirPath + unZipType;
            }
            else
            {
                zipFilePath += unZipType;
            }

            try
            {
                List<string> list = Directory.GetFiles(dirPath).ToList();
                if (!string.IsNullOrEmpty(fileName))
                {
                    list = list.FindAll((string c) => c.Contains(fileName));
                }

                using ZipOutputStream zipOutputStream = new ZipOutputStream(File.Create(zipFilePath));
                zipOutputStream.SetLevel(9);
                byte[] array = new byte[4096];
                foreach (string item in list)
                {
                    ZipEntry zipEntry = new ZipEntry(Path.GetFileName(item));
                    zipEntry.DateTime = DateTime.Now;
                    zipOutputStream.PutNextEntry(zipEntry);
                    using FileStream fileStream = File.OpenRead(item);
                    int num;
                    do
                    {
                        num = fileStream.Read(array, 0, array.Length);
                        zipOutputStream.Write(array, 0, num);
                    }
                    while (num > 0);
                }

                zipOutputStream.Finish();
                zipOutputStream.Close();
            }
            catch (Exception ex)
            {
                err = ex.Message;
                return false;
            }

            return true;
        }


    }
}
