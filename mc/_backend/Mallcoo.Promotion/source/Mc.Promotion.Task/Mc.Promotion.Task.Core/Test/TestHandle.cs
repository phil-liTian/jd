using Mc.Log;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Core.Test
{
    public class TestHandle : Handle
    {
        #region GetInstance

        private static Lazy<TestHandle> _instance = new Lazy<TestHandle>(() => new TestHandle("【测试定时任务】"));

        public static TestHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        #region 初始化

        private static TestService testService = new TestService();

        #endregion

        /// <summary>
        /// 调用时间点
        /// </summary>
        public TimeSpan[] TaskTimes { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="serverName"></param>
        private TestHandle(string serverName)
            : base(serverName)
        {
            base.isFirst = false;
        }

        /// <summary>
        /// 获取执行间隔
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMilliseconds(60000);

        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }

        }

        /// <summary>
        /// 调用方法
        /// </summary>
        public void ProcessJob()
        {
            try
            {
                Log4Helper.GetInstance.Info("TestService is Start");
                testService.Start().Wait();
                Log4Helper.GetInstance.Info("TestService is Stop");
            }
            catch (Exception ex)
            {
                Log4Helper.GetInstance.Info("TestService is Exception，Info：{0}", ex.ToString());
            }
        }
    }
}
