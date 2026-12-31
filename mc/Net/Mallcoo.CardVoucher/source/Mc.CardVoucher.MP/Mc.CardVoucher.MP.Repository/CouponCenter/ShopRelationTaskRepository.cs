using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository.CouponCenter
{
    /// <summary>
     /// 商户与业务绑定关系变更表 仓储
     /// </summary>
    public class ShopRelationTaskRepository : CouponCenterRepositoryAsync_Mongo<ShopRelationTask, string>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cvrID"></param>
        /// <param name="cvrNo"></param>
        /// <param name="picmID"></param>
        /// <param name="tpID"></param>
        /// <param name="shopIDList"></param>
        /// <param name="putinChannelID">投放渠道ID（PICID）</param>
        /// <param name="operateType">数据操作类型</param>
        /// <returns></returns>
        public async Task<ShopRelationTask> Add(long mallID, long cvrID, string cvrNo, long picmID, string tpID, List<long> shopIDList, long putinChannelID, int operateType)
        {
            ShopRelationTask task = new ShopRelationTask()
            {
                MallID = mallID,
                CVRID = cvrID,
                CVRNo = cvrNo,
                PICMID = picmID,
                ThirdPartyID = tpID,
                ShopIDList = shopIDList,
                PutInChannelID = putinChannelID,
                OperateType = operateType,
                TaskStatus = 1,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };

            await InsertAsync(task);
            return task;
        }
    }
}
