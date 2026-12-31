using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Config
{
    public class MallHidePCLProductHandle : DelHandle
    {
        #region GetInstance
        private static Lazy<MallHidePCLProductHandle> _lazy = new Lazy<MallHidePCLProductHandle>(() => { return new MallHidePCLProductHandle("商场隐藏公共商品库商品C端展示任务"); });
        public static MallHidePCLProductHandle GetInstance => _lazy.Value;
        #endregion

        /// <summary>
        /// 每十分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private MallHidePCLProductHandle(string serverName = "商场隐藏公共商品库商品C端展示任务")
            : base(serverName)
        {
            isFirst = false;
        }

        /// <summary>
        /// 重载
        /// </summary>
        public MallHidePCLProductHandle()
           : base("商场隐藏公共商品库商品C端展示任务")
        {
            isFirst = false;
        }

        /// <summary>
        /// 设置时间 三分钟执行一次
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(3*60);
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
                //MallHidePCLProductService.GetInstance.Job();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(string.Format("MallHidePCLProductService Error,message：{0}", ex.ToString()));
            }
        }
    }
}
