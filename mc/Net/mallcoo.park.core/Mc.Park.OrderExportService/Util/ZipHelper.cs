using ICSharpCode.SharpZipLib.GZip;
using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.OrderExportService.Util
{
    public class ZipHelper
    {
        //
        // 摘要:
        //     功能：压缩文件（暂时只压缩文件夹下一级目录中的文件，文件夹及其子级被忽略）
        //
        // 参数:
        //   dirPath:
        //     被压缩的文件夹路径
        //
        //   zipFilePath:
        //     生成压缩文件的路径，为空则默认与被压缩文件夹同一级目录，名称为：文件夹名+.zip
        //
        //   err:
        //     出错信息
        //
        // 返回结果:
        //     是否压缩成功
        public static bool ZipFile(string dirPath, string zipFilePath, out string err)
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

                zipFilePath = dirPath + ".zip";
            }

            try
            {
                string[] files = Directory.GetFiles(dirPath);
                using ZipOutputStream zipOutputStream = new ZipOutputStream(File.Create(zipFilePath));
                zipOutputStream.SetLevel(9);
                byte[] array = new byte[4096];
                string[] array2 = files;
                foreach (string path in array2)
                {
                    ZipEntry zipEntry = new ZipEntry(Path.GetFileName(path));
                    zipEntry.DateTime = DateTime.Now;
                    zipOutputStream.PutNextEntry(zipEntry);
                    using FileStream fileStream = File.OpenRead(path);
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

        //
        // 摘要:
        //     功能：压缩文件（暂时只压缩文件夹下一级目录中的文件，文件夹及其子级被忽略）
        //
        // 参数:
        //   dirPath:
        //     被压缩的文件夹路径
        //
        //   zipFilePath:
        //     生成压缩文件的路径，为空则默认与被压缩文件夹同一级目录，名称为：文件夹名+.zip
        //
        //   err:
        //     出错信息
        //
        //   fileName:
        //     压缩文件名
        //
        // 返回结果:
        //     是否压缩成功
        public static bool ZipFile(string dirPath, string zipFilePath, out string err, string fileName = "")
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

                zipFilePath = dirPath + ".zip";
            }
            else
            {
                zipFilePath += ".zip";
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
                    zipEntry.IsUnicodeText = true;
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

        //
        // 摘要:
        //     功能：解压zip格式的文件。
        //
        // 参数:
        //   zipFilePath:
        //     压缩文件路径
        //
        //   unZipDir:
        //     解压文件存放路径,为空时默认与压缩文件同一级目录下，跟压缩文件同名的文件夹
        //
        //   err:
        //     出错信息
        //
        // 返回结果:
        //     解压是否成功
        public static bool UnZipFile(string zipFilePath, string unZipDir, out string err)
        {
            err = "";
            if (zipFilePath == string.Empty)
            {
                err = "压缩文件不能为空！";
                return false;
            }

            if (!File.Exists(zipFilePath))
            {
                err = "压缩文件不存在！";
                return false;
            }

            if (unZipDir == string.Empty)
            {
                unZipDir = zipFilePath.Replace(Path.GetFileName(zipFilePath), Path.GetFileNameWithoutExtension(zipFilePath));
            }

            if (!unZipDir.EndsWith("//"))
            {
                unZipDir += "//";
            }

            if (!Directory.Exists(unZipDir))
            {
                Directory.CreateDirectory(unZipDir);
            }

            try
            {
                using ZipInputStream zipInputStream = new ZipInputStream(File.OpenRead(zipFilePath));
                ZipEntry nextEntry;
                while ((nextEntry = zipInputStream.GetNextEntry()) != null)
                {
                    string directoryName = Path.GetDirectoryName(nextEntry.Name);
                    string fileName = Path.GetFileName(nextEntry.Name);
                    if (directoryName.Length > 0)
                    {
                        Directory.CreateDirectory(unZipDir + directoryName);
                    }

                    if (!directoryName.EndsWith("//"))
                    {
                        directoryName += "//";
                    }

                    if (!(fileName != string.Empty))
                    {
                        continue;
                    }

                    using FileStream fileStream = File.Create(unZipDir + nextEntry.Name);
                    int num = 2048;
                    byte[] array = new byte[2048];
                    while (true)
                    {
                        num = zipInputStream.Read(array, 0, array.Length);
                        if (num > 0)
                        {
                            fileStream.Write(array, 0, num);
                            continue;
                        }

                        break;
                    }
                }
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
