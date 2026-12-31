using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Mall.Task.Core
{
    #region 压缩解压类

    /// <summary>
    /// 压缩解压类
    /// </summary>
    public class YaSuoJieYa
    {
        #region 压缩

        /// <summary>
        /// 压缩
        /// </summary> 
        /// <param name="filename"> 压缩后的文件名(包含物理路径)</param>
        /// <param name="directory">待压缩的文件夹(包含物理路径)</param>
        /// <returns>压缩后的目录及文件名称</returns>
        public static string YaSuoFiles(string filename, string directory)
        {
            try
            {
                if (!Directory.Exists(filename))
                {
                    Directory.CreateDirectory(filename);
                }
                string name = DateTime.Now.ToString("yyyyMMddHHmmss") + ".zip";
                filename += name;
                FastZip fz = new FastZip();
                fz.CreateEmptyDirectories = true;
                fz.CreateZip(filename, directory, true, "");
                fz = null;

                return name;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 压缩(压缩后文件名传递什么存储什么)
        /// </summary> 
        /// <param name="filename"> 压缩后的文件名(包含物理路径)</param>
        /// <param name="directory">待压缩的文件夹(包含物理路径)</param>
        /// <returns>压缩后的目录及文件名称</returns>
        public static string OutYaSuoName(string fileUrl, string filename, string directory)
        {
            try
            {
                if (!Directory.Exists(fileUrl))
                {
                    Directory.CreateDirectory(fileUrl);
                }
                filename = filename + ".zip";
                ZipStrings.UseUnicode = true;
                FastZip fz = new FastZip();
              
                fz.CreateEmptyDirectories = true;
                fz.CreateZip(Path.Combine(fileUrl ,filename), directory, true, "");
                fz = null;

                return filename;
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region 解压文件

        /// <summary>
        /// 解压缩
        /// </summary>
        /// <param name="file">待解压文件名(包含物理路径)</param>
        /// <param name="dir"> 解压到哪个目录中(包含物理路径)</param>
        public static bool JieYaFiles(string file, string dir)
        {
            try
            {
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                // 获取应用程序的基目录
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                // 构建文件的完整物理路径
                string fullPath = Path.Combine(baseDirectory, file);
                // 构建解压目标目录的完整物理路径
                string fullDirPath = Path.Combine(baseDirectory, dir);

                if (!Directory.Exists(fullDirPath))
                {
                    Directory.CreateDirectory(fullDirPath);
                }
                ZipInputStream s = new ZipInputStream(System.IO.File.OpenRead(fullPath));
                ZipEntry theEntry;
                while ((theEntry = s.GetNextEntry()) != null)
                {
                    string directoryName = Path.GetDirectoryName(theEntry.Name);
                    string fileName = Path.GetFileName(theEntry.Name);
                    if (directoryName != String.Empty)
                    {
                        Directory.CreateDirectory(dir + directoryName);
                    }
                    if (fileName != String.Empty)
                    {
                        FileStream streamWriter = System.IO.File.Create(dir + theEntry.Name);
                        int size = 2048;
                        byte[] data = new byte[2048];
                        while (true)
                        {
                            size = s.Read(data, 0, data.Length);
                            if (size > 0)
                            {
                                streamWriter.Write(data, 0, size);
                            }
                            else
                            {
                                break;
                            }
                        }
                        streamWriter.Close();
                    }
                }
                s.Close();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion
    }

    #endregion
}
