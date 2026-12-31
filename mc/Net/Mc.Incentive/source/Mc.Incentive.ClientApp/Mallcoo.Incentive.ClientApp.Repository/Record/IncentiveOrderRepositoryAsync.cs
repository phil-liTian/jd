using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using MongoDB.Driver;

namespace Mc.Incentive.ClientApp.Repository.Record
{
    /// <summary>
    /// 满赠订单-异步仓储
    /// </summary>
    public class IncentiveOrderRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<IncentiveOrder, long>
    {
        /// <summary>
        /// 满赠参与记录（分页）
        /// </summary>
        /// <param name="groupID">groupID</param>
        /// <param name="mid">MallID</param>
        /// <param name="uid">UserID</param>
        /// <param name="pageSize">每页显示条数</param>
        /// <param name="pageIndex">当前页码</param>
        /// <returns></returns>
        public async Task<List<IncentiveOrder>> GetList(long groupID, long mid, long uid, int pageSize, int pageIndex)
        {
            var filter = Filter.Where(x => (x.MallID == mid || x.GroupID == groupID) && x.UserID == uid && x.State == Enum.StateType.Normal);
            var projection = Projection.Include(x => x.ID).Include(x => x.IBRID).Include(x => x.IARID).Include(x => x.CreateTime).Include(x => x.OrderState);

            var sort = Sort.Descending(x => x.CreateTime);
            if (pageIndex <= 0)
            {
                pageIndex = 1;
            }
            return await GetListAsync(filter: filter, projection: projection, sort: sort, limit: pageSize, skip: ((pageIndex - 1) * pageSize));
        }

        /// <summary>
        /// 根据ID获取满赠参与记录实体
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <param name="uid">UserID</param>
        /// <param name="id">满赠参与记录主键ID</param>
        /// <returns></returns>
        public async Task<IncentiveOrder> GetByID(long groupID, long mid, long uid, long id)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mid && x.UserID == uid);
            var result = await GetAsync(filter: filter);
            if (result == null && groupID > 0)
            {
                filter = Filter.Where(x => x.ID == id && x.GroupID == groupID && x.UserID == uid);
                result = await GetAsync(filter: filter);
            }

            return result;
        }
    }
}
