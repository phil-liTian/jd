using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.PackUp
{
    public class PickUpOverDueDealWithHandle:DelHandle
    {
        #region GetInstance

        private static Lazy<PickUpOverDueDealWithHandle> _instance = new Lazy<PickUpOverDueDealWithHandle>(() => new PickUpOverDueDealWithHandle("PickUpOverDueDealWithService"));

        public static PickUpOverDueDealWithHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private PickUpOverDueDealWithHandle(string serverName)
            : base(serverName, 1000 * 5)
        {

        }
        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public PickUpOverDueDealWithHandle()
            : base("PickUpOverDueDealWithService", 1000 * 5)
        {

        }
        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(5);
        }
        protected override Action ProcessWorkAction => ProcessJob;
        private void ProcessJob()
        {
            try
            {
                //Stopwatch swatch = Stopwatch.StartNew();
                //swatch.Start();

                //Loger.GetInstance.LogInfo("PickUpOverDueDealWithService is execute");
                //PickUpOverDueDealWithService.GetInstance.Job();
                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【PickUpOverDueDealWithService】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("PickUpOverDueDealWithService Error,message：{0}", ex.ToString());
            }
        }
    }
}
