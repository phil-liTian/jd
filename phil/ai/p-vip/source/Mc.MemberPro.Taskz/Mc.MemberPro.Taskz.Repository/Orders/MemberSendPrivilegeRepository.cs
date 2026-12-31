using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.Taskz.Repository.Orders
{
    /// <summary>
    /// 会员发放权益表仓储
    /// </summary>
    public class MemberSendPrivilegeRepository : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberSendPrivilege, long>
    {
        /// <summary>
        /// 批量新增数据
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public async Task AddBatch(IEnumerable<MemberSendPrivilege> entityList)
        {
            if (entityList == null || entityList.Count() == 0)
            {
                return;
            }

            await InsertBatchAsync(entityList).ConfigureAwait(false);
        }

        /// <summary>
        /// 获取一批指定ID对应的数据集合
        /// </summary>
        /// <param name="ids">主键集合</param>
        /// <returns></returns>
        public async Task<List<MemberSendPrivilege>> GetListByIDs(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));

            return await GetListAsync(filter);
        }

        /// <summary>
        /// 作废指定发放权益
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="refundNo">退款单号</param>
        /// <param name="backQuantity">本次退还的奖励数量</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人</param>
        /// <returns></returns>
        public async Task Invalid(long id, string refundNo, double backQuantity, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.IsInvalid, true).Set(x => x.RefundNo, refundNo).Inc(x => x.BackQuantity, backQuantity)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
    }
}
