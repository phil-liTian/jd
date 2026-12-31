using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Threading;
using System.Diagnostics;
using Newtonsoft.Json;
using System.Text;
using System.Threading.Tasks;

namespace OuterApi.Util
{
    /// <summary>
    /// 日志
    /// </summary>
    public static class Log
    {
        /// <summary>
        /// locker锁
        /// </summary>
        private static object actionLocker;
        /// <summary>
        /// 日志文件锁
        /// </summary>
        private static Dictionary<string, object> locker;
        /// <summary>
        /// 日志内容队列 key:logID,value:日志内容List
        /// </summary>
        private static Dictionary<string, List<string>> logQueue;

        /// <summary>
        /// 日志
        /// 记录当前实例的Json字符串，并加上标题
        /// </summary>
        /// <param name="logData">日志内容</param>
        /// <param name="logID">日志ID</param>
        /// <param name="title">日志标题</param>
        public static void WriteLog(string logData, string logID, string title)
        {
            WriteLog(logData, logID, title, false);
        }
        /// <summary>
        /// 日志
        /// 记录当前实例的Json字符串，并加上标题
        /// </summary>
        /// <param name="o">待记录实例</param>
        /// <param name="logID">日志ID</param>
        /// <param name="logAppend">追加日志内容</param>
        /// <param name="titleAppend">追加标题</param>
        /// <param name="isQueueEnd">是否结束当前logID的日志队列</param>
        public static void WriteLog(Models.ILogModel o, string logID, string logAppend, string titleAppend, bool isQueueEnd = false)
        {
            WriteLog(JsonConvert.SerializeObject(o) + logAppend, logID, o.GetLogTitle() + titleAppend, isQueueEnd);
        }
        /// <summary>
        /// 日志
        /// 记录当前实例的Json字符串，并加上标题
        /// </summary>
        /// <param name="o">待记录实例</param>
        /// <param name="logID">日志ID</param>
        /// <param name="logAppend">追加日志内容</param>
        /// <param name="titleAppend">追加标题</param>
        /// <param name="isQueueEnd">是否结束当前logID的日志队列</param>
        public static async Task WriteLogAsync(Models.ILogModel o, string logID, string logAppend, string titleAppend, bool isQueueEnd = false)
        {
            await WriteLogAsync(JsonConvert.SerializeObject(o) + logAppend, logID, o.GetLogTitle() + titleAppend, isQueueEnd);
        }
        /// <summary>
        /// 日志
        /// </summary>
        /// <param name="data">日志数据</param>
        /// <param name="logID">日志ID</param>
        /// <param name="title">日志标题</param>
        /// <param name="isQueueEnd">是否结束当前logID的日志队列</param>
        public static void WriteLog(string data, string logID, string title = "----------", bool isQueueEnd = false)
        {
            if (!logQueue.ContainsKey(logID))
            {
                logQueue.Add(logID, new List<string>());
            }
            var now = DateTime.Now;
            data = $"{now.ToString("yyyy-MM-dd HH:mm:ss.fff")}-----{title}---------------------------------------{Environment.NewLine}{data}{Environment.NewLine}";
            logQueue[logID].Add(data);
            if (!isQueueEnd)
            {
                return;
            }
            //写入日志
            WriteLogCore(logID);
        }

        /// <summary>
        /// 日志
        /// </summary>
        /// <param name="data">日志数据</param>
        /// <param name="logID">日志ID</param>
        /// <param name="title">日志标题</param>
        /// <param name="isQueueEnd">是否结束当前logID的日志队列</param>
        public static async Task WriteLogAsync(string data, string logID, string title = "----------", bool isQueueEnd = false)
        {
            if (!logQueue.ContainsKey(logID))
            {
                logQueue.Add(logID, new List<string>());
            }
            var now = DateTime.Now;
            data = $"{now.ToString("yyyy-MM-dd HH:mm:ss.fff")}-----{title}---------------------------------------{Environment.NewLine}{data}{Environment.NewLine}";
            logQueue[logID].Add(data);
            if (!isQueueEnd)
            {
                return;
            }
            //写入日志
            await WriteLogCoreAsync(logID);
        }

        private static void WriteLogCore(string logID)
        {
            var now = DateTime.Now;
            string filePath = Config.LogPath;
            if (string.IsNullOrEmpty(filePath))
            {
                filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Log\\");
            }
            filePath = Path.Combine(filePath, $"{now.Year}-{now.Month}\\{now.Day}\\{now.Hour}.txt");
            lock (actionLocker)
            {
                if (!locker.ContainsKey(filePath))
                {
                    locker.Add(filePath, new object());
                    //清理过时日志文件锁
                    if (locker.Count > 2)
                    {
                        locker.Remove(locker.Keys.OrderBy(o => o).First());
                    }
                }
            }
            if (!ThreadPool.QueueUserWorkItem(new WaitCallback(Write), new string[] { filePath, logID }))
            {
                Write(new string[] { filePath, logID });
            }
        }
        private static async Task WriteLogCoreAsync(string logID)
        {
            var now = DateTime.Now;
            string filePath = Config.LogPath;
            if (string.IsNullOrEmpty(filePath))
            {
                filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Log\\");
            }
            filePath = Path.Combine(filePath, $"{now.Year}-{now.Month}\\{now.Day}\\{now.Hour}.txt");
            lock (actionLocker)
            {
                if (!locker.ContainsKey(filePath))
                {
                    locker.Add(filePath, new object());
                    //清理过时日志文件锁
                    if (locker.Count > 2)
                    {
                        locker.Remove(locker.Keys.OrderBy(o => o).First());
                    }
                }
            }
            if (!ThreadPool.QueueUserWorkItem(new WaitCallback(Write), new string[] { filePath, logID }))
            {
                Write(new string[] { filePath, logID });
            }
        }

        private static void Write(object o)
        {
            var data = (string[])o;
            lock (locker[data[0]])
            {
                string path = Path.GetDirectoryName(data[0]);
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                try
                {
                    if (logQueue.ContainsKey(data[1]))
                    {
                        File.AppendAllText(data[0], string.Join("", logQueue[data[1]]));
                        logQueue.Remove(data[1]);
                    }
                    throw new Exception("测试异常");
                }
                catch (Exception ex)
                {
                    //日志写入异常，暂不处理
                }
            }
        }
        static Log()
        {
            actionLocker = new object();
            locker = new Dictionary<string, object>();
            logQueue = new Dictionary<string, List<string>>();
        }
    }
}