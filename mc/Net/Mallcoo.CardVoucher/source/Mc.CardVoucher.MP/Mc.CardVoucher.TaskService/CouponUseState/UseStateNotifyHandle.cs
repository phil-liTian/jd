using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.CouponUseState
{
    /// <summary>
    /// 券状态变更推送任务
    /// </summary>
    /*public class UseStateNotifyHandle : Handle
    {
        #region GetInstance
        private readonly static Lazy<UseStateNotifyHandle> _lazy = new Lazy<UseStateNotifyHandle>(() => { return new UseStateNotifyHandle("券状态变更普通推送任务"); });
        public static UseStateNotifyHandle GetInstance => _lazy.Value;
        #endregion

        private UseStateNotifyHandle(string serverName) : base(serverName)
        {
            this.isFirst = false;
        }

        /// <summary>
        /// 获取执行间隔
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(ConfigHelper.CouponUseStateNotifyTaskTime);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessCouponExpired; }
        }

        /// <summary>
        /// 调用方法
        /// </summary>
        public void ProcessCouponExpired()
        {
            try
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("UseStateNotifyHandle Job Start");
                UseStateNotifyTask.GetInstance.Notify().Wait();
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("UseStateNotifyHandle Error，Message：{0}", ex.ToString());
            }
        }
    }*/
}
