using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using System.Linq;

namespace Mc.Incentive.Service.Repository.Rule
{
    /// <summary>
    /// 满赠基础规则表 - 异步仓储
    /// </summary>
    public class IncentiveBaseRuleRepositoryAsync : IncentiveBaseRepositoryAsync_Mongo<IncentiveBaseRule, long>
    {
        #region 获取满赠基础规则数据，支持分页及多条件查询

        /// <summary>
        /// 获取满赠基础规则数据，支持多条件查询
        /// </summary>
        /// <param name="request">查询条件DTO</param>
        /// <returns></returns>
        public async Task<List<IncentiveBaseRule>> GetPageList(GetRuleInfoListRequest request)
        {
            var filter = GetPageListWhere(request);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID).Include(x => x.GroupID)
                    .Include(x => x.Name)
                    .Include(x => x.IsExtraChance)
                    .Include(x => x.EnableBeginTime).Include(x => x.EnableEndTime)
                    .Include(x => x.ShowBeginTime).Include(x => x.ShowEndTime)
                    .Include(x => x.State)

            #region 计算规则

                    .Include(x => x.IsActivityHeapConsume)
                    .Include(x => x.IsEverydayHeapConsume)
                    .Include(x => x.IsSingleConsume)

            #endregion

            #region 计算方式

                    .Include(x => x.IsConsumeQuota)
                    .Include(x => x.IsConsumeMoney)
                    .Include(x => x.IsConsumeScore)
                    .Include(x => x.IsConsumeNumber)

            #endregion

                ;

            var sort = Sort.Descending(x => x.Sort).Descending(x => x.CreateTime);
            int skipCount = (request.PageIndex - 1) * request.PageSize;

            return await GetListAsync(filter: filter, projection: projection, sort: sort, limit: request.PageSize, skip: skipCount);
        }

        /// <summary>
        /// 获取满赠基础规则数据总条数，支持多条件查询
        /// </summary>
        /// <param name="request">查询条件DTO</param>
        /// <returns></returns>
        public async Task<long> GetPageCount(GetRuleInfoListRequest request)
        {
            var filter = GetPageListWhere(request);
            return await CountAsync(filter);
        }

        /// <summary>
        /// 组装多条件查询的Mongodb查询条件
        /// </summary>
        /// <param name="request">查询条件DTO</param>
        /// <returns></returns>
        private FilterDefinition<IncentiveBaseRule> GetPageListWhere(GetRuleInfoListRequest request)
        {
            var filter = Filter.Where(x => (x.MallID == request.MallID || (x.GroupID == request.GroupID && x.JoinMallList.Any(m => m.ID == request.MallID))) && x.State == Enum.StateType.Normal);

            //var filter = request.GroupID > 0
            //    ? Filter.Where(x => x.GroupID == request.GroupID && x.State == Enum.StateType.Normal)
            //    : Filter.Where(x => x.MallID == request.MallID && x.State == Enum.StateType.Normal);

            #region 查询类别

            if (request.SearchType > 0)
            {
                switch (request.SearchType)
                {
                    case 1:
                        filter = Filter.Where(x => x.State == Enum.StateType.Normal && x.EnableEndTime > DateTime.Now);
                        break;
                }
            }

            #endregion

            #region 满赠基础规则ID

            if (request.IBRIDList != null && request.IBRIDList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => request.IBRIDList.Contains(x.ID)));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(x => x.State == Enum.StateType.Normal));
            }

            #endregion

            if (request.IsExtraChance.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.IsExtraChance == request.IsExtraChance));
            }

            #region 活动时间段

            if (request.StartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.EnableBeginTime >= request.StartTime));
            }

            if (request.EndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.EnableEndTime <= request.EndTime));
            }

            #endregion

            #region 活动名称

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Name.Contains(request.Name)));
            }

            #endregion

            return filter;
        }

        #endregion

        #region { 获取还在展示时间内的满赠基本信息 }

        /// <summary>
        /// 获取还在展示时间内的满赠基本信息（分页）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<IncentiveBaseRule>> GetPageListInShowTimeAsync(GetIncentiveBaseListParam request) //long mid, int incentiveType, int pageSize, int pageIndex)
        {
            var nowTime = DateTime.Now;
            var filter = Filter.Where(x => (x.MallID == request.MallID || (x.GroupID == request.GroupID && x.JoinMallList.Any(m => m.ID == request.MallID))) && x.State == Enum.StateType.Normal && x.ShowBeginTime <= nowTime && x.ShowEndTime >= nowTime);
            switch (request.IncentiveType)
            {
                case 1: //即将开始数据
                    filter = Filter.And(filter, Filter.Where(x => x.EnableBeginTime > nowTime));
                    break;
                case 2: //进行中数据
                    filter = Filter.And(filter, Filter.Where(x => x.EnableBeginTime <= nowTime && x.EnableEndTime >= nowTime));
                    break;
                case 3: //往期数据
                    filter = Filter.And(filter, Filter.Where(x => x.EnableEndTime < nowTime));
                    break;
                case 0: //所有数据（不区分是正常还是已结束）
                default:
                    break;
            }

            var projection = Projection
                .Include(x => x.ID)
                .Include(x => x.PictureOne)
                .Include(x => x.PictureTow)
                .Include(x => x.Name)
                .Include(x => x.EnableBeginTime)
                .Include(x => x.EnableEndTime);
            var sort = Sort.Descending(x => x.Sort).Descending(x => x.ShowBeginTime);

            if (request.PageIndex < 1) request.PageIndex = 1;
            int skipCount = (request.PageIndex - 1) * request.PageSize;
            return await GetListAsync(filter: filter, sort: sort, projection: projection, limit: request.PageSize, skip: skipCount);
        }

        #endregion

        #region { 根据ID获取当前商场下对应的满赠基础信息 }

        /// <summary>
        /// 根据ID获取当前商场下对应的满赠基础信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <param name="state">状态（不需要此条件时请传None）</param>
        /// <returns></returns>
        public async Task<IncentiveBaseRule> GetByID(long mid, long id, Enum.StateType state = Enum.StateType.Normal)
        {
            var filter = Filter.Where(x => x.ID == id && x.JoinMallList.Any(m => m.ID == mid));

            if (state != Enum.StateType.None)
            {
                filter = Filter.And(filter, Filter.Where(x => x.State == state));
            }

            var projection = Projection
                .Exclude(x => x.CreateID)
                .Exclude(x => x.CreateName)
                .Exclude(x => x.CreateTime)
                .Exclude(x => x.Sort)
                .Exclude(x => x.UpdateID)
                .Exclude(x => x.UpdateName)
                .Exclude(x => x.UpdateTime)
                .Exclude(x => x.ShowBeginTime)
                .Exclude(x => x.ShowEndTime);
            return await GetAsync(filter: filter, projection: projection);
        }

        #endregion

        #region 获取指定满赠支持的特殊玩法

        /// <summary>
        /// 获取指定满赠支持的特殊玩法
        /// </summary>
        /// <param name="ibrIDs">满赠规则主键ID集合</param>
        /// <returns></returns>
        public async Task<List<IncentiveBaseRule>> GetSpecialByIDs(IEnumerable<long> ibrIDs)
        {
            var filter = Filter.Where(x => ibrIDs.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID).Include(x => x.GroupID).Include(x => x.LevelType).Include(x => x.IsExtraChance);

            return await GetListAsync(filter, projection);
        }

        #endregion
    }
}