using System.IO;

namespace Mc.Incentive.Business
{
    /// <summary>
    /// 文件及文件夹操作帮助类
    /// </summary>
    public class FileUtil
    {
        /// <summary>
        /// 创建一个文件夹
        /// </summary>
        /// <param name="path"></param>
        public static void CreateDirectory(string path)
        {
            if (Directory.Exists(path)) { return; }

            Directory.CreateDirectory(path);
        }

        /// <summary>
        /// 删除一个指定的文件夹
        /// </summary>
        /// <param name="path"></param>
        /// <param name="recursive"></param>
        public static void DeleteDirectory(string path, bool recursive)
        {
            if (!Directory.Exists(path)) { return; }

            Directory.Delete(path, recursive);
        }

        /// <summary>
        /// 删除一个指定的文件
        /// </summary>
        /// <param name="path"></param>
        public static void DeleteFile(string path)
        {
            if (!File.Exists(path)) { return; }

            File.Delete(path);
        }
    }
}
