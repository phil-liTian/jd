using Mallcoo.Extensions;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class Loger
    {
        private static Dictionary<string, object> _obj = new Dictionary<string, object>();
        private Logger _logger = NLogFactory.Instance;
        private Loger()
        {
            //var date = DateTime.Now.Date.AddDays(-7);
            //string path = ConfigHelper.ProjectPath + "Log/";

            //DeleteOldLog(path, date, 1);
        }

        /// <summary>
        /// 清除旧日志
        /// </summary>
        /// <param name="path"></param>
        /// <param name="folder"></param>
        [Obsolete("废弃")]
        private void DeleteOldLog(string path, DateTime date, int folderIndex)
        {
            int folder;
            switch (folderIndex)
            {
                case 1:
                    folder = date.Year;
                    break;
                case 2:
                    folder = date.Month;
                    break;
                case 3:
                    folder = date.Day;
                    break;
                default:
                    return;
            }

            var dire = new DirectoryInfo(path);
            if (dire == null || !dire.Exists)
            {
                return;
            }

            foreach (var d in dire.GetDirectories())
            {
                int temp;
                if (int.TryParse(d.Name, out temp))
                {
                    if (temp < folder)
                    {
                        Directory.Delete(d.FullName, true);
                    }
                    else if (temp == folder)
                    {
                        DeleteOldLog(d.FullName, date, folderIndex + 1);
                    }
                }
            }
        }

        private readonly static Loger _instance = new Loger();
        /// <summary>
        /// 获取实例
        /// </summary>
        public static Loger GetInstance
        {
            get
            {
                return _instance;
            }
        }

        public string GetTraceId() {
            try
            {
                return Raven.Rpc.Tracing.Helpers.TracingHelper.TraceId;
            }
            catch (Exception)
            {

                return Guid.NewGuid().ToString("n");
            }
            
        }

        public string TraceId()
        {
            string traceId = "";
            try
            {
                traceId = Raven.Rpc.Tracing.Helpers.TracingHelper.TraceId;
            }
            catch (Exception ex)
            {

            }

            if (string.IsNullOrEmpty(traceId))
            {
                traceId = Guid.NewGuid().ToString("n");
            }
            return traceId;
        }

        public void LogDebug(string message, string traceId = "")
        {
#if DEBUG
            Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "-----------------------------------");
            Console.WriteLine(message);
#endif
            _logger.AddTraceID(traceId).Debug(message);
        }

        public void LogInfo(string message, string traceId = "")
        {
#if DEBUG
            Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "-----------------------------------");
            Console.WriteLine(message);
#endif
            _logger.AddTraceID(traceId).Info(message);
        }

        public void LogError(string message, Exception ex)
        {
#if DEBUG
            Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "-----------------------------------");
            Console.WriteLine(message);
            if (ex != null)
            {
                Console.WriteLine(ex.StackTrace);
            }
#endif
            if (ex != null)
            {
                message += "\r\n" + ex.StackTrace;
                if (ex.InnerException != null)
                {
                    message += "\r\n内部错误：" + ex.InnerException.Message + "\r\n" + ex.InnerException.StackTrace;
                }
            }
            _logger.Error(message);
        }

        public void LogError(string message, Exception ex,string traceId)
        {
#if DEBUG
            Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "-----------------------------------");
            Console.WriteLine(message);
            if (ex != null)
            {
                Console.WriteLine(ex.StackTrace);
            }
#endif
            if (ex != null)
            {
                message += "\r\n" + ex.StackTrace;
                if (ex.InnerException != null)
                {
                    message += "\r\n内部错误：" + ex.InnerException.Message + "\r\n" + ex.InnerException.StackTrace;
                }
            }
            _logger.AddTraceID(traceId).Error(message);
        }
        public void LogError(string message, string traceId = "")
        {
#if DEBUG
            Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "-----------------------------------");
            Console.WriteLine(message);

#endif
            _logger.AddTraceID(traceId).Error(message);
        }

        [Obsolete("废弃")]
        private void SaveLog(string fileName, string message)
        {
            DateTime nowTime = DateTime.Now;
            message = "\r\n" + nowTime.ToString("yyyy-MM-dd HH:mm:ss") + "-----------------------------------\r\n" + message;

            string path = ConfigHelper.ProjectPath + "Log\\" + string.Format("{0}\\{1}\\{2}\\", nowTime.Year, nowTime.Month, nowTime.Day);// + DateTime.Now.ToString("yyyy/MM/dd/");

            path = System.IO.Path.GetFullPath(path);

            Action<object> act = (o) =>
            {
                if (!_obj.ContainsKey(fileName))
                {
                    _obj.Add(fileName, new object());
                }

                lock (_obj[fileName])
                {
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    path = path + fileName;
                    try
                    {
                        File.AppendAllText(path, message);
                    }
                    catch { }
                }
            };

            if (!System.Threading.ThreadPool.QueueUserWorkItem(new System.Threading.WaitCallback(act)))
            {
                act(null);
            }
        }
    }
}
