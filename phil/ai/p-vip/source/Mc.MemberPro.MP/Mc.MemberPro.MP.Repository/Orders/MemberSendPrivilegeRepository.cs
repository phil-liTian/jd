using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.MP.Repository.Orders
{
    /// <summary>
    /// 会员发放权益表仓储
    /// </summary>
    public class MemberSendPrivilegeRepository : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberSendPrivilege, long>
    {
        /// <summary>
        /// 获取指定用户订单的所有可能要作废的权益
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="startTime">发放开始时间</param>
        /// <param name="endTime">发放结束时间</param>
        /// <returns></returns>
        public async Task<List<MemberSendPrivilege>> GetAllCanInvalidByOrder(long mallID, long userID, DateTime startTime, DateTime endTime)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.UserID == userID && x.SendTime >= startTime && x.SendTime <= endTime && !x.IsInvalid);

            return await GetListAsync(filter, limit: 999);
        }

        /// <summary>
        /// 根据ID集合获取其对应的数据集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ids">主键集合</param>
        /// <returns></returns>
        public async Task<List<MemberSendPrivilege>> GetListByIDs(long mallID, IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => x.MallID == mallID && ids.Contains(x.ID));

            return await GetListAsync(filter);
        }

        /// <summary>
        /// 修改券码
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="vcode">券码</param>
        public async void UpdateVCode(long id, string vcode)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.CouponVCode, vcode).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
    }
}
