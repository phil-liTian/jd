using System.IO;

namespace Mc.MPUserIdentity.Helper
{
    public static class FileUtil
    {
        /// <summary>
        /// 不允许在文件名种使用的非法字符
        /// </summary>
        private static char[] illegalChars = Path.GetInvalidFileNameChars();

        /// <summary>
        /// 创建空文件夹（如有重名将会删除旧文件夹）
        /// </summary>
        /// <param name="directory"></param>
        public static void CreateDirectory(string directory)
        {
            if (Directory.Exists(directory))
            {
                foreach (var item in Directory.GetFileSystemEntries(directory))
                {
                    System.IO.File.Delete(item);
                }
            }
            else
            {
                Directory.CreateDirectory(directory);
            }
        }

        /// <summary>
        /// 写入报错记录
        /// </summary>
        /// <param name="directory"></param>
        public static void WriteErrorLog(string directory, string fileName, string errorLog)
        {
            var fullPath = directory + "\\" + fileName;
            if (!System.IO.File.Exists(fullPath))
            {

                FileStream fs1 = new FileStream(fullPath, FileMode.Create, FileAccess.Write);//创建写入文件
                StreamWriter sw = new StreamWriter(fs1);
                sw.WriteLine(errorLog);//开始写入值
                sw.Close();
                fs1.Close();

            }
            else
            {
                FileStream fs = new FileStream(fullPath, FileMode.Append, FileAccess.Write);
                StreamWriter sr = new StreamWriter(fs);
                sr.WriteLine(errorLog);//开始写入值
                sr.Close();
                fs.Close();
            }
        }
        /// <summary>
        /// 替换非法字符
        /// </summary>
        /// <param name="fileName"></param>
        public static string ReplaceIllegalChars(this string fileName)
        {
            foreach (var c in illegalChars)
            {
                fileName = fileName.Replace(c.ToString(), string.Empty);
            }
            return fileName;
        }
    }
}