using Mc.CardVoucher.Entity;
using Mc.CardVoucher.TS.Repository.Coupon;
using Mc.CardVoucher.TS.Repository.DorisDB;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.TaskR
{
    /// <summary>
    /// 券全部成功时，只有部分成功的券数据废弃（从es中物理删除）
    /// </summary>
    public class SendAbandonedTaskService
    {
        #region GetInstance
        private static Lazy<SendAbandonedTaskService> _lazy = new Lazy<SendAbandonedTaskService>(() => { return new SendAbandonedTaskService(); });
        public static SendAbandonedTaskService GetInstance => _lazy.Value;
        private SendAbandonedTaskService() { }
        #endregion

        #region Init
        private SendAbandonedTaskRepositoryAsync sendAbandonedTaskRep => RepositoryContainer.Resolve<SendAbandonedTaskRepositoryAsync>();

        private CardVoucherInfoRepository_ES couponRep_Es => RepositoryContainer.Resolve<CardVoucherInfoRepository_ES>();

        private CardVoucherInfoRepository_Doris couponRep_Doris => RepositoryContainer.Resolve<CardVoucherInfoRepository_Doris>();
        #endregion

        private const int LIMIT = 100;

        /// <summary>
        /// 废弃券（代码级别的废弃）
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> AbandonedCoupon()
        {
            #region 获取一批可用任务
            List<SendAbandonedTask> taskList = await sendAbandonedTaskRep.GetBatchWait(LIMIT);
            if (taskList.Count == 0) { return JobResponse.Ok("", "未找到需执行的任务"); }
            #endregion

            #region 执行任务
            foreach (SendAbandonedTask task in taskList)
            {
                await Handle(task);
            }
            #endregion

            //将执行过的任务全部删除
            await sendAbandonedTaskRep.Finish(taskList.Select(x => x.ID));

            return JobResponse.Ok("", string.Format("本次共处理 {0} 条任务", taskList.Count));
        }

        private async Task Handle(SendAbandonedTask task)
        {
            if (task.CouponIDList == null || task.CouponIDList.Count == 0)
            {
                return;
            }

            //foreach (long couponID in task.CouponIDList)
            //{
            //    //将es中的对应数据删除
            //    await couponRep_Es.DeleteByID(couponID);
            //}

            //将doris中的对应数据批量删除
            await couponRep_Doris.DeleteByIDs(task.CouponIDList);
        }
    }
}
