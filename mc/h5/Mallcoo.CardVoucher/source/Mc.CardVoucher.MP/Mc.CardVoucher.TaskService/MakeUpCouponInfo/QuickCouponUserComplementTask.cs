using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.MakeUpCouponInfo
{
    /// <summary>
    /// 卡券用户信息补全任务 - 快速补全最新数据
    /// </summary>
    public class QuickCouponUserComplementTask
    {
        #region GetInstance
        private static Lazy<QuickCouponUserComplementTask> _lazy = new Lazy<QuickCouponUserComplementTask>(() => { return new QuickCouponUserComplementTask(); });
        public static QuickCouponUserComplementTask GetInstance
        {
            get { return _lazy.Value; }
        }
        private QuickCouponUserComplementTask() { }
        #endregion

        #region Init
        /// <summary>
        /// 卡券用户信息补全任务
        /// </summary>
        private CouponUserComplementTaskRepositoryAsync cuctRep = RepositoryContainer.Resolve<CouponUserComplementTaskRepositoryAsync>();
        #endregion

        /// <summary>
        /// 当前执行到的任务最大ID
        /// </summary>
        public long MaxTaskID { get; private set; }

        public async Task QuickMCUTProcess()
        {
            //取最新一条任务，从此任务往后快速补全
            if (MaxTaskID <= 0)
            {
                var couponUserComplement = await cuctRep.GetPending_LatestOne();
                if (couponUserComplement != null) { MaxTaskID = couponUserComplement.ID; }
            }
            if (MaxTaskID <= 0)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("QuickCouponUserComplementTask，MaxTaskID is {0}", MaxTaskID);
                return;
            }

            var pre_MaxtTaskID = await CouponUserComplementTask.GetInstance.MCUTProcess(MaxTaskID);

            if (pre_MaxtTaskID > MaxTaskID)
            {
                MaxTaskID = pre_MaxtTaskID;
            }
        }
    }
}
