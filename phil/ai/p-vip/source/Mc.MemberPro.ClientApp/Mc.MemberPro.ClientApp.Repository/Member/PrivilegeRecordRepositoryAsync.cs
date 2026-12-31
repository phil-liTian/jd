using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 付费会员权益发放记录
    /// </summary>
    public class PrivilegeRecordRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<PrivilegeRecord, long>
    {
        /// <summary>
        /// 根据userID、orderNo 和权益ID 获取会员权益发放记录的条数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<long> GetCountByUIDandOrderNoandPrivilegeID(long mallID, long userID, List<long> orderIDs, long privilegeID)
        {
            return await CountAsync(x =>
                x.MallID == mallID && x.UserID == userID && orderIDs.Contains(x.OrderID) && x.PrivilegeID == privilegeID &&
                !x.Del);
        }

        /// <summary>
        /// 根据userID获取付费会员权益发放记录list
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<PrivilegeRecord>> GetListByUID(long mallID, long userID, int pageIndex = 1, int pageSize = 10)
        {

            var filter = Filter.And(Filter.Eq(nameof(PrivilegeRecord.MallID), mallID), Filter.Eq(nameof(PrivilegeRecord.UserID), userID), Filter.Eq(nameof(PrivilegeRecord.Del), false));

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取该用户 所有权益价值
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<decimal> GetCostTotal(long mallID, long userID)
        {
            decimal costTotal = 0;
            var filter = Filter.And(Filter.Eq(nameof(PrivilegeRecord.MallID), mallID), Filter.Eq(nameof(PrivilegeRecord.UserID), userID), Filter.Eq(nameof(PrivilegeRecord.Del), false));
            var list = await GetListAsync(filter);
            costTotal = list != null && list.Count > 0 ? list.Sum(t => Convert.ToDecimal(t.Cost)) : 0;
            return costTotal;
        }
    }
}
