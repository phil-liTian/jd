using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService
{
    public abstract class Handle
    {
        /// <summary>
        /// 同步线程通知事件
        /// </summary>
        public System.Threading.AutoResetEvent Reset { get; set; }
        /// <summary>
        /// 同步线程通知事件
        /// </summary>
        public System.Threading.AutoResetEvent Reset2 { get; set; }

        /// <summary>
        /// 
        /// </summary>
        protected Thread thread = null;
        protected bool isRun = false;
        protected string serverName;
        protected int intervalMilliseconds;

        private bool isFirst = true;

        protected abstract Action ProcessWorkAction { get; }

        protected abstract Action StopCheckAction { get; }

        public Handle(string serverName, int intervalMilliseconds = 1)
        {
            Reset = new AutoResetEvent(false);
            Reset2 = new AutoResetEvent(false);
            this.serverName = serverName;
            this.intervalMilliseconds = intervalMilliseconds;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMilliseconds(this.intervalMilliseconds);
        }

        /// <summary>
        /// 运行
        /// </summary>
        public virtual void Run()
        {
            if (!isRun)
            {
                isRun = true;

                thread = new Thread(() => ProcessWork());
                thread.IsBackground = true;
                thread.Start();

                Loger.GetInstance.LogInfo(serverName + "服务启动");
            }
        }

        /// <summary>
        /// 停止
        /// </summary>
        public virtual void Stop()
        {
            isRun = false;
            Reset.Set();
            Reset2.WaitOne(5000);
            Loger.GetInstance.LogInfo("开始停止进行中任务");
            if (StopCheckAction != null)
            {
                StopCheckAction();
            }
            else
            {
                Loger.GetInstance.LogInfo("代码没有实现停止服务检查接口");
            }
        }

        /// <summary>
        /// 处理
        /// </summary>
        public void ProcessWork()
        {
            Reset2.Reset();
            while (isRun)
            {
                try
                {
                    if (!isFirst)
                    {
                        ProcessWorkAction();
                    }

                    if (isRun)
                    {
                        Reset.WaitOne(GetIntervalMilliseconds());
                    }
                }
                catch (Exception ex)
                {
                    Loger.GetInstance.LogInfo("错误了" + Newtonsoft.Json.JsonConvert.SerializeObject(ex));
                    Reset.WaitOne(GetIntervalMilliseconds());
                }

                isFirst = false;
            }



            Loger.GetInstance.LogInfo(serverName + "任务分发停止");
            Reset2.Set();
        }
    }

}
