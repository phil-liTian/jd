using System;
using System.Linq;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 删除过期导出文件服务
    /// </summary>
    public class DeleteExpFileHandle : Handle
    {
        #region GetInstance

        private static Lazy<DeleteExpFileHandle> _instance = new Lazy<DeleteExpFileHandle>(() => new DeleteExpFileHandle("【删除过期导出文件服务】"));

        public static DeleteExpFileHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 调用时间点
        /// </summary>
        public TimeSpan[] TaskTimes { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="serverName"></param>
        private DeleteExpFileHandle(string serverName)
            : base(serverName)
        {
            string[] strArray = ConfigHelper.TaskTimes.Split(',');
            TaskTimes = strArray.Select(x => TimeSpan.Parse(x)).OrderBy(x => x).ToArray();
        }

        /// <summary>
        /// 获取执行间隔
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            var time = DateTime.Now.TimeOfDay;
            foreach (var dt in TaskTimes)
            {
                if (time < dt)
                {
                    return (dt - time);
                }
            }

            return TimeSpan.FromHours(24) - time + TaskTimes[0];
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessCouponExpiredPush; }

        }

        /// <summary>
        /// 调用方法
        /// </summary>
        public void ProcessCouponExpiredPush()
        {
            //Log4Helper.GetInstance.Info("删除过期导出文件任务开始执行");
            DeleteExpFileService defs = new DeleteExpFileService();
            defs.Start().Wait();
        }
    }
}
