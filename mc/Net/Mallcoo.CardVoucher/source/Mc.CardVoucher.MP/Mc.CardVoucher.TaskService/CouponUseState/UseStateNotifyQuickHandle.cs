using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.CouponUseState
{
    /// <summary>
    /// 券状态变更推送任务 快速推送
    /// </summary>
    public class UseStateNotifyQuickHandle : Handle
    {
        #region GetInstance
        private readonly static Lazy<UseStateNotifyQuickHandle> _lazy = new Lazy<UseStateNotifyQuickHandle>(() => { return new UseStateNotifyQuickHandle("券状态变更快速推送任务"); });
        public static UseStateNotifyQuickHandle GetInstance => _lazy.Value;
        #endregion

        private UseStateNotifyQuickHandle(string serverName) : base(serverName)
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
                Mallcoo.Extensions.NLogFactory.Instance.Info("UseStateNotifyQuickHandle Job Start");
                UseStateNotifyQuickTask.GetInstance.Notify().Wait();
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("UseStateNotifyQuickHandle Error，Message：{0}", ex.ToString());
            }
        }
    }
}
