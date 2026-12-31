using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Mall.Enum;

namespace Mc.CardVoucher.MP.Repository.Shared
{
    /// <summary>
    /// 商场信息-异步仓储
    /// </summary>
    public class MallRepositoryAsync : MallBaseRepositoryAsync_Mongo<Mc.Mall.Entity.Mall, long>
    {
        ///// <summary>
        ///// 通过商场ID查询商场是否有是否有独有业态
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <returns></returns>
        //public async Task<Mall1> GetByHaveCustCommercial(long mallID)
        //{
        //    return await this.GetAsync(p => p.ID == mallID, x => new { x.ID, x.HaveCustCommercial, x.HasPasswordForVerify });
        //}

        ///// <summary>
        ///// 通过商场ID查询商场Logo
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <returns></returns>
        //public Task<Mc.Mall.Entity.Mall> GetMallLogo(long mallID)
        //{
        //    return this.GetAsync(p => p.ID == mallID, x => new { x.ID, x.Name, x.Logo });
        //}

        /// <summary>
        /// 通过商场ID查询商场基本信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<Mc.Mall.Entity.Mall> GetMallBaseInfo(long mallID)
        {
            return this.GetAsync(p => p.ID == mallID, x => new { x.ID, x.Name, x.Logo, x.SubGroupID, x.GroupID });
        }

        #region 获取集团下所有商场 或 指定的商场
        /// <summary>
        /// 获取集团下所有商场 或 指定的商场
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<List<Mc.Mall.Entity.Mall>> GetMallBaseInfoList(long groupID, long mallID)
        {
            var filter = Filter.Where(x => x.Status == Mall.Enum.Status.Normal);
            if (mallID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ID == mallID));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(x => x.GroupID == groupID));
            }
            var projection = Projection.Include(x => x.ID).Include(x => x.Name)
                .Include(x => x.Logo).Include(x => x.SubGroupID).Include(x => x.GroupID);
            return await GetListAsync(filter, projection);
        }
        #endregion

        ///// <summary>
        ///// 获取商户名称
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <returns></returns>
        //public async Task<string> GetNameByID(long mallID)
        //{
        //    var mall = await this.GetAsync(p => p.ID == mallID, x => new { x.Name });
        //    return (mall == null ? null : mall.Name);
        //}

        ///// <summary>
        ///// 获取所有商场
        ///// </summary>
        ///// <returns></returns>
        //public Task<List<Mc.Mall.Entity.Mall>> GetAll()
        //{
        //    var filter = Filter.Empty;
        //    return this.GetListAsync(filter);
        //}

        #region 获取指定集团下的指定商场列表分页
        /// <summary>
        /// 获取指定集团下的指定商场列表分页
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallIDList">商场ID集合</param>
        /// <param name="pageSize">每页条数</param>
        /// <param name="pageIndex">当前页码</param>
        /// <returns></returns>
        public async Task<List<Mc.Mall.Entity.Mall>> GetPageByGroupID(long groupID, List<long> mallIDList, int pageSize, int pageIndex)
        {
            var filter = GetPageByGroupIDSearchWhere(groupID, mallIDList);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name);
            var skipCount = (pageIndex - 1) * pageSize;

            return await GetListAsync(filter: filter, projection: projection, limit: pageSize, skip: skipCount);
        }

        /// <summary>
        /// 获取指定集团下的指定商场列表数量
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallIDList">商场ID集合</param>
        /// <returns></returns>
        public async Task<long> GetPageCountByGroupID(long groupID, List<long> mallIDList)
        {
            var filter = GetPageByGroupIDSearchWhere(groupID, mallIDList);

            return await CountAsync(filter);
        }

        /// <summary>
        /// 获取指定集团下的指定商场列表分页 查询条件
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <returns></returns>
        private FilterDefinition<Mc.Mall.Entity.Mall> GetPageByGroupIDSearchWhere(long groupID, List<long> mallIDList)
        {
            var filter = Filter.Where(x => x.GroupID == groupID && mallIDList.Contains(x.ID) && x.Status == Status.Normal);
            return filter;
        }
        #endregion
    }
}
