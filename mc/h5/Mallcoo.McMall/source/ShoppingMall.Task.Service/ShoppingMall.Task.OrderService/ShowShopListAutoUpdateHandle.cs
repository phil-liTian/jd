using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class ShowShopListAutoUpdateHandle : DelHandle
    {
        #region GetInstance
        private static Lazy<ShowShopListAutoUpdateHandle> _lazy = new Lazy<ShowShopListAutoUpdateHandle>(() => { return new ShowShopListAutoUpdateHandle("定时更新积分商城商户的商户信息任务"); });
        public static ShowShopListAutoUpdateHandle GetInstance => _lazy.Value;
        #endregion

        private ShowShopListAutoUpdateHandle(string serverName= "定时更新积分商城商户的商户信息任务")
           : base(serverName)
        {
            isFirst = false;
        }

        public ShowShopListAutoUpdateHandle()
         : base("定时更新积分商城商户的商户信息任务")
        {
            isFirst = false;
        }
        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(30*60);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }
        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("ShowShopListAutoUpdateService is execute");
                //ShowShopListAutoUpdateService.GetInstance.AutoUpdate();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo(string.Format("ShowShopListAutoUpdateService Error,message：{0}", ex.ToString()));
            }
        }
    }
}
