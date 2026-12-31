using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository.CouponCenter
{
    /// <summary>
    /// 券中心 - 各渠道券模板变更通知任务表仓储
    /// </summary>
    public class RuleChangeNotifyTaskRepository : CouponCenterRepositoryAsync_Mongo<RuleChangeNotifyTask, string>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(RuleChangeNotifyTask entity)
        {
            await InsertAsync(entity);
        }

        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="mallID"></param>
        /// <param name="cvrID"></param>
        /// <param name="cvrNo"></param>
        /// <returns></returns>
        public async Task Add(long groupID, long mallID, long cvrID, string cvrNo)
        {
            RuleChangeNotifyTask entity = new RuleChangeNotifyTask()
            {
                GroupID = groupID,
                MallID = mallID,
                PlatformType = CouponBusiness.PLATFORMTYPE_VALUE,
                PlatformID = cvrID,
                PlatformRuleNo = cvrNo,
                TaskStatus = 1,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };
            await Add(entity);
        }
    }
}
