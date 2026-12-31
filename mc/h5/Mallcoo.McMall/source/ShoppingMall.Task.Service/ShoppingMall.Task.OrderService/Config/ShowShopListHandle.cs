using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Config
{
    /// <summary>
    /// 定时将新的积分商城商户刷新到商户展示配置表中任务
    /// </summary>
    public class ShowShopListHandle : DelHandle
    {
        #region GetInstance
        private static Lazy<ShowShopListHandle> _lazy = new Lazy<ShowShopListHandle>(() => { return new ShowShopListHandle("定时将新的积分商城商户刷新到商户展示配置表中任务"); });
        public static ShowShopListHandle GetInstance => _lazy.Value;
        #endregion

        /// <summary>
        /// 每十分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private ShowShopListHandle(string serverName= "定时将新的积分商城商户刷新到商户展示配置表中任务")
            : base(serverName)
        {
            isFirst = false;
        }
        
        /// <summary>
        /// 重载
        /// </summary>
        public ShowShopListHandle()
           : base("定时将新的积分商城商户刷新到商户展示配置表中任务")
        {
            isFirst = false;
        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(60*60);
            //return TimeSpan.FromSeconds(WebConfig.ShowShopListTaskTime);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("ShowShopListService is execute");
                //ShowShopListService.GetInstance.ShowShopFlush();
            }
            catch (Exception ex)
            {
                //Loger.GetInstance.LogInfo(string.Format("ShowShopListService Error,message：{0}", ex.ToString()));
            }
        }
    }
}
