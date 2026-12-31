using Mc.CardVoucher.Entity;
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
    /// 卡券用户信息补全任务
    /// </summary>
    public class CouponUserComplementTask
    {
        #region GetInstance
        private static readonly Lazy<CouponUserComplementTask> _lazy = new Lazy<CouponUserComplementTask>(() => { return new CouponUserComplementTask(); });
        public static CouponUserComplementTask GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private CouponUserComplementTask() { }
        #endregion

        #region 仓储Init

        /// <summary>
        /// 卡券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRep = RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 卡券用户信息补全任务
        /// </summary>
        private CouponUserComplementTaskRepositoryAsync cuctRep = RepositoryContainer.Resolve<CouponUserComplementTaskRepositoryAsync>();

        #endregion

        /// <summary>
        /// 任务最多执行次数
        /// </summary>
        private const int EXECUTECOUNT = 20;
        /// <summary>
        /// 每次获取的数据条数
        /// </summary>
        private const int LIMIT = 1000;

        #region 用户信息补全
        /// <summary>
        /// 用户信息补全
        /// </summary>
        /// <param name="id">分割批次的任务ID</param>
        /// <returns></returns>
        public async Task<long> MCUTProcess(long id = 0)
        {
            #region 基本数据获取及验证
            var taskList = await cuctRep.GetPending(id, LIMIT);
            if (taskList == null || taskList.Count == 0)
            {
                return 0;
            }
            //取得当前批次的最大任务ID
            var pre_MaxTaskID = taskList.Max(x => x.ID);
            //获取任务对应的券集合
            var cviIDs = taskList.Select(x => x.CVIID).ToList();
            var cviList = await cviRep.GetListByIDs(cviIDs);
            #endregion

            #region 需要执行和处理的卡券整理
            //需要处理的卡券信息集合
            List<CardVoucherInfo> cviList_NeedMake = new List<CardVoucherInfo>();
            foreach (var task in taskList)
            {
                var cvi = cviList.FirstOrDefault(x => x.ID == task.CVIID);
                //没有找到对应卡券 或者 已经有会员卡号、手机号、昵称的卡券，不需要再做补全
                if (cvi == null || (!string.IsNullOrEmpty(cvi.CardNo) && !string.IsNullOrEmpty(cvi.Mobile) && !string.IsNullOrEmpty(cvi.NickName)))
                {
                    #region 物理删除任务（表示该卡券信息已经完整补全，不需要再处理了）
                    var taskID = taskList.FirstOrDefault(x => x.CVIID == cvi.ID).ID;
                    await cuctRep.DeleteOneAsync(x => x.ID == taskID);
                    #endregion

                    continue;
                }
                cviList_NeedMake.Add(cvi);
            }
            #endregion

            #region 遍历卡券列表，执行更新操作
            await MakeUpUtil.GetInstance.MakeUpUserInfo(cviList_NeedMake);
            #endregion

            #region 将当前任务标识为已处理
            await cuctRep.UpdateProcess(taskList.Select(x => x.ID));
            #endregion

            #region 下一批
            if (taskList.Count >= LIMIT)
            {
                System.Threading.Thread.Sleep(10);
                return await MCUTProcess(pre_MaxTaskID);
            }
            #endregion

            return pre_MaxTaskID;
        }
        #endregion
    }
}
