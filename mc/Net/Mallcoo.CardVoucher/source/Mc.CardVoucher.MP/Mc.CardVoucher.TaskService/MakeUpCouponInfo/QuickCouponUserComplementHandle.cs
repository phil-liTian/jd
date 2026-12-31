using Mc.CardVoucher.TaskService.MakeUpCouponInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 卡券用户信息补全任务 - 快速补全最新数据
    /// </summary>
    public class QuickCouponUserComplementHandle : Handle
    {
        #region GetInstance

        private static Lazy<QuickCouponUserComplementHandle> _instance = new Lazy<QuickCouponUserComplementHandle>(() => new QuickCouponUserComplementHandle("【券信息中缺失的用户信息补偿【快速补偿最新】】"));
        public static QuickCouponUserComplementHandle GetInstance
        {
            get { return _instance.Value; }
        }
        /// <summary>
        /// 私有构造函数
        /// </summary>
        /// <param name="serverName"></param>
        private QuickCouponUserComplementHandle(string serverName) : base(serverName)
        {
            base.isFirst = false;
        }

        #endregion


        #region 执行补偿券信息中的用户信息

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMinutes(ConfigHelper.QuickMakeCouponUserTaskTime);
        }

        /// <summary>
        /// 执行方法
        /// </summary>
        protected override Action ProcessWorkAction
        {
            get
            {
                return MakeUpCoupleWithUserMessage;
            }
        }

        /// <summary>
        /// 执行补偿券信息中的用户信息【快速补偿】
        /// </summary>
        private void MakeUpCoupleWithUserMessage()
        {
            try
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("QuickCouponUserComplementHandle Job Start");
                QuickCouponUserComplementTask.GetInstance.QuickMCUTProcess().Wait();
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("QuickCouponUserComplementHandle Error，Message：{0}", ex.ToString());
            }
        }
        #endregion
    }
}
