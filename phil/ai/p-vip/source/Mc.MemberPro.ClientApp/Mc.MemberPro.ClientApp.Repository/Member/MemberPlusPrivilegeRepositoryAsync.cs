using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 付费会员权益
    /// </summary>
    public class MemberPlusPrivilegeRepositoryAsync : MemberProBaseRepositoryAsync_Mongo<MemberPlusPrivilege, long>
    {
        /// <summary>
        /// 根据mid获取付费会员权益list
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<MemberPlusPrivilege>> GetListByMid_Back(long mallID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.And(Filter.Eq(nameof(MemberPlusPrivilege.MallID), mallID), Filter.Eq(nameof(MemberPlusPrivilege.Del), false), Filter.Eq(nameof(MemberPlusPrivilege.Status), 1));

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.Rank).Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 根据mid获取付费会员权益list
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<MemberPlusPrivilege>> GetListByMid(long mallID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Del == false && x.Status == 1 && (x.ShowForever || (x.ShowStartTime <= DateTime.Now && x.ShowEndTime >= DateTime.Now)));
            var sort = Sort.Descending(x => x.Rank).Descending(x => x.ID);

            int skipCount = (pageIndex - 1) * pageSize;

            return await GetListAsync(filter, sort: sort, limit: pageSize, skip: skipCount);
        }

        /// <summary>
        /// 根据ID获取付费会员权益
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<MemberPlusPrivilege> GetByID(long mallID, long id)
        {
            return await base.GetAsync(x => x.MallID == mallID && x.ID == id && x.Status == 1 && !x.Del);
        }

        /// <summary>
        /// 获取卡内权益
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardLevelId"></param>
        /// <returns></returns>
        public async Task<List<MemberPlusPrivilege>> GetIncludePrivilgeList(long mallID, long cardLevelId)
        {

            var filter = Filter.And(
                Filter.Eq(nameof(MemberPlusPrivilege.MallID), mallID),
                Filter.Eq(nameof(MemberPlusPrivilege.Del), false),
                Filter.Eq(nameof(MemberPlusPrivilege.Status), 1),
                Filter.Or(
                    Filter.And(
                        Filter.Lte(nameof(MemberPlusPrivilege.ShowStartTime), DateTime.Now),
                        Filter.Gte(nameof(MemberPlusPrivilege.ShowEndTime), DateTime.Now)
                        ),
                    Filter.Eq(nameof(MemberPlusPrivilege.ShowForever), true),
                    Filter.Exists(nameof(MemberPlusPrivilege.ShowForever), false)
                     ),
                Filter.Or(
                      Filter.Regex(nameof(MemberPlusPrivilege.SupportCardList), cardLevelId.ToString()),
                      Filter.Eq(nameof(MemberPlusPrivilege.IncludeAllCardConfig), true)
                     )
                );

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.Rank).Descending(x => x.ID));

            return list;
        }
    }
}
