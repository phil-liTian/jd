using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Util
{
    public static class FileUtil
    {
        public static void SetCreateFile(string path, string filename, string content, bool append = true)
        {
            try
            {
                string mypath = MapPath(path);
                CreateDirectory(mypath);
                StreamWriter sr = new System.IO.StreamWriter(mypath + "\\" + filename, append, System.Text.Encoding.UTF8);
                sr.Write(content);
                sr.Close();
            }
            catch { }
        }

        #region 获取指定目录中的文件列表
        /// <summary>
        /// 获取指定目录中所有文件列表
        /// </summary>
        /// <param name="directoryPath">指定目录的绝对路径</param>        
        public static string[] GetFileNames(string directoryPath)
        {
            //如果目录不存在，则抛出异常
            if (!IsExistDirectory(directoryPath))
            {
                throw new FileNotFoundException();
            }

            //获取文件列表
            return Directory.GetFiles(directoryPath);
        }
        #endregion

        #region 获取文件路径

        /// <summary>
        /// 获取文件路径
        /// </summary>
        /// <param name="strPath"></param>
        /// <returns></returns>
        public static string MapPath(string strPath = "")
        {
            if (string.IsNullOrEmpty(strPath))
            {
                return System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory);
            }

            strPath = strPath.Replace("/", "\\");
            if (strPath.StartsWith("\\"))
            {
                strPath = strPath.TrimStart('\\');
            }

            return System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, strPath);
        }
        #endregion

        #region 检测指定目录是否存在
        /// <summary>
        /// 检测指定目录是否存在
        /// </summary>
        /// <param name="directoryPath">目录的绝对路径</param>
        /// <returns></returns>
        public static bool IsExistDirectory(string directoryPath)
        {
            return Directory.Exists(directoryPath);
        }
        #endregion

        #region 检测指定文件是否存在,如果存在返回true
        /// <summary>
        /// 检测指定文件是否存在,如果存在则返回true。
        /// </summary>
        /// <param name="filePath">文件的绝对路径</param>        
        public static bool IsExistFile(string filePath)
        {
            return File.Exists(filePath);
        }
        #endregion

        #region 创建目录
        /// <summary>
        /// 创建目录
        /// </summary>
        /// <param name="dir">要创建的目录路径包括目录名</param>
        public static void CreateDir(string dir)
        {
            if (dir.Length == 0) return;
            if (!Directory.Exists(MapPath(dir) + "\\" + dir))
                Directory.CreateDirectory(MapPath(dir) + "\\" + dir);
        }
        #endregion

        #region 创建一个目录
        /// <summary>
        /// 创建一个目录
        /// </summary>
        /// <param name="directoryPath">目录的绝对路径</param>
        public static void CreateDirectory(string directoryPath)
        {
            //如果目录不存在则创建该目录
            if (!IsExistDirectory(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
        }
        #endregion

        #region 创建文件
        /// <summary>
        /// 创建文件
        /// </summary>
        /// <param name="dir">带后缀的文件名</param>
        /// <param name="pagestr">文件内容</param>
        public static void CreateFile(string dir, string pagestr)
        {
            dir = dir.Replace("/", "\\");
            if (dir.IndexOf("\\") > -1)
                CreateDir(dir.Substring(0, dir.LastIndexOf("\\")));
            System.IO.StreamWriter sw = new System.IO.StreamWriter(MapPath() + "\\" + dir, false, System.Text.Encoding.GetEncoding("GB2312"));
            sw.Write(pagestr);
            sw.Close();
        }
        #endregion

        #region 检查文件,如果文件不存在则创建
        /// <summary>
        /// 检查文件,如果文件不存在则创建  
        /// </summary>
        /// <param name="FilePath">路径,包括文件名</param>
        public static void ExistsFile(string FilePath)
        {
            //if(!File.Exists(FilePath))    
            //File.Create(FilePath);    
            //以上写法会报错,详细解释请看下文.........   
            if (!File.Exists(FilePath))
            {
                FileStream fs = File.Create(FilePath);
                fs.Close();
            }
        }
        #endregion

        #region 向文本文件写入内容

        /// <summary>
        /// 向文本文件中写入内容
        /// </summary>
        /// <param name="filePath">文件的绝对路径</param>
        /// <param name="text">写入的内容</param>
        /// <param name="encoding">编码</param>
        public static void WriteText(string filePath, string text, Encoding encoding)
        {
            //向文件写入内容
            File.WriteAllText(filePath, text, encoding);
        }
        #endregion

        #region 向文本文件的尾部追加内容
        /// <summary>
        /// 向文本文件的尾部追加内容
        /// </summary>
        /// <param name="filePath">文件的绝对路径</param>
        /// <param name="content">写入的内容</param>
        public static void AppendText(string filePath, string content)
        {
            File.AppendAllText(filePath, content);
        }
        #endregion

        #region 获取文件内容

        /// <summary>
        /// 获取文件内容
        /// </summary>
        /// <param name="strPath">The string path.</param>
        /// <returns>System.String.</returns>
        public static StringBuilder GetFile(string strPath)
        {
            //StringBuilder sb = new StringBuilder();
            ////按行读取为字符串数组
            //string[] lines = System.IO.File.ReadAllLines(strPath);
            //foreach (string line in lines)
            //{
            //    sb.Append(line);
            //}
            //return sb.ToString();

            //从头到尾以流的方式读出文本文件
            //该方法会一行一行读出文本

            StringBuilder sb = new StringBuilder();
            try
            {
                //strPath = FileHelper.MapPath(strPath);

                //string text = System.IO.File.ReadAllText(strPath);
                //return text;

                //using (StreamReader sr = new StreamReader(strPath))
                //{
                //    StringBuilder sb = new StringBuilder();
                //    string str;
                //    while ((str = sr.ReadLine()) != null)
                //    {
                //        sb.Append(str);
                //    }
                //    sr.Close();
                //    sr.Dispose();
                //    return sb.ToString();
                //}

                using (StreamReader sr = new StreamReader(strPath))
                {

                    string str = sr.ReadLine();
                    while (!string.IsNullOrEmpty(str))
                    {
                        sb.Append(str);
                        str = sr.ReadLine();
                    }
                    sr.Close();
                    sr.Dispose();
                    return sb;
                }

            }
            catch (Exception ex)
            {
                // ignored
            }
            return sb;
        }

        #endregion

        #region 获取文件内容

        /// <summary>
        /// 获取文件内容
        /// </summary>
        /// <param name="strPath">The string path.</param>
        /// <returns>System.String.</returns>
        public static Dictionary<long, string> GetFileToDictionary(string strPath)
        {
            Dictionary<long, string> d = new Dictionary<long, string>();
            try
            {
                using (StreamReader sr = new StreamReader(strPath))
                {
                    long i = 1;
                    string str = sr.ReadLine();
                    while (!string.IsNullOrEmpty(str))
                    {
                        d.Add(i, str);
                        i++;
                        str = sr.ReadLine();
                    }
                    sr.Close();
                    sr.Dispose();
                }
            }
            catch (Exception ex)
            {
                // ignored
            }
            return d;
        }

        #endregion
    }
}
