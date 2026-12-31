using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository.Log
{
    public class TestLog : Mallcoo.BzLog.Interfaces.ILogger
    {
        /// <summary>
        /// bzlog 接入返回日志
        /// </summary>
        /// <param name="errorMessage"></param>
        /// <param name="ex"></param>
        /// <param name="dataObj"></param>
        public void LogError(string errorMessage, Exception ex, object dataObj)
        {
            //writeInLog(errorMessage+ "-ex-" + ex+ "-dataObj-"+ dataObj);
        }
        /// <summary>
        /// 写本地日志
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="IsAutoDelete"></param>
        private void writeInLog(string msg, bool IsAutoDelete =false)
        {
            try
            {
                FileInfo fileinfo = new FileInfo(@"d:\log\logfile.txt");
                if (IsAutoDelete)
                {
                    if (fileinfo.Exists)
                    {
                        fileinfo.Delete();
                    }
                }
                using (FileStream fs = fileinfo.OpenWrite())
                {
                    StreamWriter sw = new StreamWriter(fs);
                    sw.BaseStream.Seek(0, SeekOrigin.End);
                    sw.WriteLine("=====================================");
                    sw.Write("添加日期为:" + DateTime.Now.ToString() + "\r\n");
                    sw.Write("日志内容为:" + msg + "\r\n");
                    sw.WriteLine("=====================================");
                    sw.Flush();
                    sw.Close();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

    }




}
