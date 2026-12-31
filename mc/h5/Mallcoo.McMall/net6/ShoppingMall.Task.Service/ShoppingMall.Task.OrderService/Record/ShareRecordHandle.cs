using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Record
{
    public class ShareRecordHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<ShareRecordHandle> _instance = new Lazy<ShareRecordHandle>(() => new ShareRecordHandle("ShareRecordService"));

        public static ShareRecordHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private ShareRecordHandle(string serverName)
            : base(serverName, 1000 * 30)
        {

        }

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public ShareRecordHandle()
            : base("ShareRecordService", 1000 * 30)
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(30);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("ShareRecordService is execute");
                //ShareRecordService.Job();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("ShareRecordService Error,message：{0}", ex.ToString());
            }
        }
    }
}
