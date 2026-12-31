using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 活动仓储层
    /// </summary>
    public class ActivityRepo : MallSPBaseRepository_Mongo<Mall.Entity.Promotion, long>
    {
        /// <summary>
        /// 查询活动列表
        /// </summary>
        /// <param name="activiIDList">活动ID列表</param>
        /// <param name="mallIDList">商场列表</param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Promotion>> GetActivityListByIDList(List<long> activiIDList, List<long> mallIDList)
        {
            var filter = Filter.Where(x => x.UsedForType == Mall.Enum.PromotionUsedForType.Activity);
            if (activiIDList != null && activiIDList.Count > 0)
            {
                filter = filter & Filter.Where(x => activiIDList.Contains(x.ID));
            }
            if (mallIDList != null && mallIDList.Count > 0)
            {
                filter = filter & Filter.Where(x => mallIDList.Contains(x.MallID));
            }
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <param name="idList">Id集合</param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Promotion>> GetActivityList(List<long> idList)
        {
            var filter = Filter.In(x => x.ID, idList);
            var projection = Projection.Include(x => x.StartTime)
                                       .Include(x => x.IsNeedSign)
                                       .Include(x => x.SignStartTime);
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        #region 根据ID查询
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Promotion>> GetByIDList(long mallID, List<long> idList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.In(x => x.ID, idList)
                );
            var projection = Projection.Exclude(x => x.ArticleList)
                .Exclude(x => x.Article)
                .Exclude(x => x.MemberLimit)
                .Exclude(x => x.RewardPlanList)
                .Exclude(x => x.PSingleFieldList)
                .Exclude(x => x.Pact)
                .Exclude(x => x.WeixinRelay);

            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 和悦广场定制

        #region 查询商户活动 -- 只需要ID与名称 用于下拉选择
        /// <summary>
        /// 查询商户活动【正常可报名】
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Promotion>> GetHYActivityList(long mallID,long shopID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.ShopID, shopID),
                                Filter.Eq(x => x.UsedForType, Mall.Enum.PromotionUsedForType.Activity),
                                Filter.Eq(x => x.Status, Mall.Enum.Status.Normal),
                                Filter.Eq(x => x.IsMerchantCreation,true),
                                Filter.Eq(x => x.MerchantReviewStatus, Mall.Enum.MerchantReviewStatus.OnLine),
                                Filter.Gte(x => x.EndTime,DateTime.Now)
                );
            var projection = Projection.Include(x => x.Name)
                                       .Include(x => x.StartTime)
                                       .Include(x => x.EndTime)
                                       .Include(x => x.ID);
            return await base.GetListAsync(filter:filter,projection:projection);
        }
        #endregion

        #region 详情
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="actID"></param>
        /// <returns></returns>
        public async Task<Mall.Entity.Promotion> GetHYActivityByID(long actID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, actID),
                                Filter.Eq(x => x.UsedForType, Mall.Enum.PromotionUsedForType.Activity)
                );
            var projection = Projection.Include(x => x.ShopName)
                                       .Include(x => x.Name)
                                       .Include(x => x.MallID)
                                       .Include(x => x.ShopID)
                                       .Include(x => x.StartTime)
                                       .Include(x => x.EndTime)
                                       .Include(x => x.ID)
                                       .Include(x => x.CategoryName)
                                       .Include(x => x.SubCategoryName)
                                       .Include(x => x.SubTitle)
                                       .Include(x => x.IsNeedSign)
                                       .Include(x => x.SignStartTime)
                                       .Include(x => x.SignEndTime)
                                       //.Include(x => x.Pact)
                                       //.Include(x => x.Article)
                                       ;
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion

        #endregion


        #region 根据商场ID或商户ID集合 查询开启了适用范围的有效活动优惠数据
        /// <summary>
        /// 根据商场ID或商户ID集合 查询开启了适用范围的有效活动优惠数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="marketType">用促销类型[1、活动；2、优惠]</param>
        /// <param name="shopIdList">商户集合</param>
        /// <param name="sortType">排序</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页</param>
        /// <returns></returns>
        public async Task<Tuple<List<Mall.Entity.Promotion>,long>> GetMarketList(long mallID, int marketType, List<long> shopIdList = null, int sortType= 0,int pageIndex = 1,int pageSize = 10)
        {
            PromotionUsedForType usedForType = PromotionUsedForType.Activity;
            if(marketType == 2 )
            {
                usedForType = PromotionUsedForType.Promotion;
            }
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.UsedForType,usedForType),
                                Filter.Eq(x => x.NotShowInList,false),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.IsUseScope, true),
                                Filter.Eq(x => x.IsOpenScope,true),
                                Filter.Gt(x => x.EndTime, DateTime.Now),
                                Filter.Or(
                                      Filter.Where(x => !x.ShowEndTime.HasValue),
                                      Filter.Where(x => x.ShowStartTime.HasValue && x.ShowStartTime.Value<DateTime.Now && x.ShowEndTime.HasValue && x.ShowEndTime.Value > DateTime.Now)
                                   )
                );
            if(shopIdList != null && shopIdList.Count > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.ScopeType,2),
                                Filter.AnyIn(x => x.ShopIDList, shopIdList)
                    );
            }
            var count = await base.CountAsync(filter: filter);
            //排序 默认按权重排序，其次按上线时间倒序；1、按活动结束时间+ID；2、权重+ID
            var sort = Sort.Descending(x => x.Rank).Descending(x => x.UpdateTime).Descending(x => x.ID);
            switch(sortType)
            {
                case 1:
                    sort = Sort.Descending(x => x.EndTime).Descending(x => x.ID);
                    break;
                case 2:
                    sort = Sort.Descending(x => x.Rank).Descending(x => x.ID);
                    break;
            }
            var projection = Projection.Include(x => x.Name)
                                       .Include(x => x.IsNeedSign)
                                       .Include(x => x.MallID)
                                       .Include(x => x.UsedForType)
                                       .Include(x => x.PayType)
                                       .Include(x => x.PayAmount)
                                       .Include(x => x.DeductionBonus)
                                       .Include(x => x.StartTime)
                                       .Include(x => x.EndTime)
                                       .Include(x => x.Photo)
                                       .Include(x => x.SignStartTime)
                                       .Include(x => x.SignEndTime)

                                       ;
            var skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: sort, projection: projection, limit: pageSize, skip: skip);
            return new Tuple<List<Mall.Entity.Promotion>, long>(list, count);
        }
        #endregion

        #region 是否存在
        /// <summary>
        /// 是否存在有效活动
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="marketType">用促销类型[1、活动；2、优惠]</param>
        /// <param name="shopIdList">商户集合</param>
        /// <returns></returns>
        public async Task<bool> GetIsHasMarket(long mallID, int marketType, List<long> shopIdList = null)
        {
            PromotionUsedForType usedForType = PromotionUsedForType.Activity;
            if (marketType == 2)
            {
                usedForType = PromotionUsedForType.Promotion;
            }
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.UsedForType, usedForType),
                                Filter.Eq(x => x.NotShowInList, false),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.IsUseScope, true),
                                Filter.Eq(x => x.IsOpenScope, true),
                                Filter.Gt(x => x.EndTime, DateTime.Now),
                                Filter.Or(
                                      Filter.Where(x => !x.ShowEndTime.HasValue),
                                      Filter.Where(x => x.ShowEndTime.HasValue && x.ShowEndTime.Value > DateTime.Now)
                                   )
                );
            if (shopIdList != null && shopIdList.Count > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.ScopeType, 2),
                                Filter.AnyIn(x => x.ShopIDList, shopIdList)
                    );
            }
            return await base.ExistsAsync(filter: filter);
        }
        #endregion

        #region 根据商场ID或商户ID集合 查询开启了适用范围的有效活动优惠数据【固定权重排序，有权重的排前面，其他的随机】
        /// <summary>
        /// 根据商场ID或商户ID集合 查询开启了适用范围的有效活动优惠数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="marketType">用促销类型[1、活动；2、优惠]</param>
        /// <param name="shopIdList">商户集合</param>
        /// <param name="sortType">排序</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页</param>
        /// <param name="isSearchRank">查询权重【0、所有；1、权重大于0；2、权重等于0；】</param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Promotion>> GetConsumeCardList(long mallID, int marketType, List<long> categoryIdList, List<long> subCategoryIdList, List<long> shopIdList = null, int sortType = 0, int pageIndex = 1, int pageSize = 10,int isSearchRank = 0)
        {
            PromotionUsedForType usedForType = PromotionUsedForType.Activity;
            if (marketType == 2)
            {
                usedForType = PromotionUsedForType.Promotion;
            }
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.UsedForType, usedForType),
                                Filter.Eq(x => x.NotShowInList, false),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.IsUseScope, true),
                                Filter.Eq(x => x.IsOpenScope, true),
                                Filter.Gt(x => x.EndTime, DateTime.Now),
                                Filter.Or(
                                      Filter.Where(x => !x.ShowEndTime.HasValue),
                                      Filter.Where(x => x.ShowStartTime.HasValue && x.ShowStartTime.Value < DateTime.Now && x.ShowEndTime.HasValue && x.ShowEndTime.Value > DateTime.Now)
                                   )
                );
            if (categoryIdList != null && categoryIdList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CategoryID.HasValue && categoryIdList.Contains(x.CategoryID.Value)));
            }
            if (subCategoryIdList != null && subCategoryIdList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => !x.SubCategoryID.HasValue || x.SubCategoryID.Value == 0 || (x.SubCategoryID.HasValue && subCategoryIdList.Contains(x.SubCategoryID.Value))));
            }
            if (shopIdList != null && shopIdList.Count > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.ScopeType, 2),
                                Filter.AnyIn(x => x.ShopIDList, shopIdList)
                    );
            }
            if (isSearchRank > 0)
            {
                switch (isSearchRank)
                {
                    case 1:
                        filter = Filter.And(
                                        filter,
                                        Filter.Gt(x => x.Rank,0)
                            );
                        break;
                    case 2:
                        filter = Filter.And(
                                        filter,
                                        Filter.Eq(x => x.Rank, 0)
                            );
                        break;
                }
            }
            //排序 默认按权重排序，其次按上线时间倒序；1、按活动结束时间+ID；2、权重+ID
            var sort = Sort.Descending(x => x.Rank).Descending(x => x.UpdateTime).Descending(x => x.ID);
            switch (sortType)
            {
                case 1:
                    sort = Sort.Descending(x => x.EndTime).Descending(x => x.ID);
                    break;
                case 2:
                    sort = Sort.Descending(x => x.Rank).Descending(x => x.ID);
                    break;
            }
            //var projection = Projection.Include(x => x.Name)
            //                           .Include(x => x.IsNeedSign)
            //                           .Include(x => x.MallID)
            //                           .Include(x => x.UsedForType)
            //                           .Include(x => x.PayType)
            //                           .Include(x => x.PayAmount)
            //                           .Include(x => x.DeductionBonus)
            //                           .Include(x => x.StartTime)
            //                           .Include(x => x.EndTime)
            //                           .Include(x => x.SignStartTime)
            //                           .Include(x => x.SignEndTime)
            //                           .Include(x => x.Article)
            //                           .Include(x => x.Pact)
            //                           .Include(x => x.Photo)
            //                           .Include(x => x.PhotoForList)
            //                           .Include(x => x.ScopeType)
            //                           .Include(x => x.ShopIDList)
            //                           .Include(x => x.IsNeedCardType)
            //                           .Include(x => x.IsAllCardType)
            //                           .Include(x => x.MallCardTypeIDList)
            //                           .Include(x => x.MallCardTypeName)
            //                           .Include(x => x.MemberLimit)
            //                           .Include(x => x.IsIncludeVipCard)
            //                           .Include(x => x.VipCardTypeIDList)
            //                           .Include(x => x.VipCardTypeName)
            //                           .Include(x => x.CategoryName)
            //                           ;
            var skip = (pageIndex - 1) * pageSize;
            return await base.GetListAsync(filter: filter, sort: sort, /*projection: projection,*/ limit: pageSize, skip: skip);
        }
        #endregion


        #region 查询多场次周期循环的且未过期的
        /// <summary>
        /// 查询多场次周期循环的且未过期的
        /// </summary>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Promotion>> GetCycleSessionActivityList()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UsedForType, PromotionUsedForType.Activity),
                                Filter.Eq(x => x.IsNeedSign,true),
                                Filter.Eq(x => x.IsMultiSession,true),
                                Filter.Eq(x => x.SessionType , PromotionSessionType.Multi),
                                Filter.Eq(x => x.MultiSessionType,1),
                                Filter.Gt(x => x.EndTime,DateTime.Now),
                                Filter.Gt(x => x.SignEndTime,DateTime.Now)
                );
            return await base.GetListAsync(filter: filter);
        }
        #endregion


        #region 获取有效的周期数据
        /// <summary>
        /// 获取有效的周期数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Promotion>> GetNormalCycleSessionActivityList()
        {
            var filter = Filter.And(
                                Filter.Gt(x => x.EndTime, DateTime.Now),
                                Filter.Eq(x => x.IsNeedSign, true),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.IsMultiSession, true),
                                Filter.Eq(x => x.MultiSessionType, 1),
                                Filter.Eq(x => x.SessionType, PromotionSessionType.Multi),
                                Filter.Eq(x => x.UsedForType, PromotionUsedForType.Activity)
                );
            return await base.GetListAsync(filter: filter);
        }
        #endregion


        #region 根据商场ID或商户ID集合 查询开启了适用范围的有效活动优惠数据【固定权重排序，有权重的排前面，其他的随机】
        /// <summary>
        /// 根据商场ID或商户ID集合 查询开启了适用范围的有效活动优惠数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="marketType">用促销类型[1、活动；2、优惠]</param>
        /// <param name="name">名称</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页</param>
        /// <returns></returns>
        public async Task<Tuple<List<Mc.Mall.Entity.Promotion>, long>> GetRecommendList(long mallID, int marketType, string name, List<long> categoryIdList, List<long> subCategoryIdList, int pageIndex = 1, int pageSize = 10)
        {
            PromotionUsedForType usedForType = PromotionUsedForType.Activity;
            if (marketType == 2)
            {
                usedForType = PromotionUsedForType.Promotion;
            }
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.UsedForType, usedForType),
                                Filter.Eq(x => x.NotShowInList, false),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.IsUseScope, true),
                                Filter.Eq(x => x.IsOpenScope, true),
                                Filter.Gt(x => x.EndTime, DateTime.Now),
                                Filter.Or(
                                      Filter.Where(x => !x.ShowEndTime.HasValue),
                                      Filter.Where(x => x.ShowStartTime.HasValue && x.ShowStartTime.Value < DateTime.Now && x.ShowEndTime.HasValue && x.ShowEndTime.Value > DateTime.Now)
                                   )
                );
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(filter,Filter.Where(x => x.Name.Contains(name)));
            }
            if (categoryIdList != null && categoryIdList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CategoryID.HasValue && categoryIdList.Contains(x.CategoryID.Value)));
            }
            if (subCategoryIdList != null && subCategoryIdList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => !x.SubCategoryID.HasValue || x.SubCategoryID.Value==0 || ( x.SubCategoryID.HasValue && subCategoryIdList.Contains(x.SubCategoryID.Value))));
            }
            var totalCount = await base.CountAsync(filter: filter);
            //排序 默认按权重排序，其次按上线时间倒序；
            var sort = Sort.Descending(x => x.Rank).Descending(x => x.UpdateTime).Descending(x => x.ID);
            var skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: skip);
            return new Tuple<List<Mall.Entity.Promotion>, long>(list, totalCount);
        }
        #endregion

        #region 根据商场ID或商户ID集合 查询开启了适用范围的有效活动优惠数据【固定权重排序，有权重的排前面，其他的随机】
        /// <summary>
        /// 根据商场ID或商户ID集合 查询开启了适用范围的有效活动优惠数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="marketType">用促销类型[1、活动；2、优惠]</param>
        /// <param name="idList">Id集合</param>
        /// <param name="categoryIdList">一级分类</param>
        /// <param name="subCategoryIdList">二级分类</param>
        /// <param name="status">状态【1、有效】</param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Promotion>> GetListIdList(long mallID, int marketType,List<long> idList, List<long> categoryIdList, List<long> subCategoryIdList,int status)
        {
            PromotionUsedForType usedForType = PromotionUsedForType.Activity;
            if (marketType == 2)
            {
                usedForType = PromotionUsedForType.Promotion;
            }
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.UsedForType, usedForType),
                                Filter.In(x => x.ID,idList)
                );
            if(status == 1)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.NotShowInList, false),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.IsUseScope, true),
                                Filter.Eq(x => x.IsOpenScope, true),
                                Filter.Gt(x => x.EndTime, DateTime.Now),
                                Filter.Or(
                                      Filter.Where(x => !x.ShowEndTime.HasValue),
                                      Filter.Where(x => x.ShowStartTime.HasValue && x.ShowStartTime.Value < DateTime.Now && x.ShowEndTime.HasValue && x.ShowEndTime.Value > DateTime.Now)
                                   )
                    );               
            }
            if (status == 1)
            {
                if (categoryIdList != null && categoryIdList.Count > 0)
                {
                    filter = Filter.And(filter, Filter.Where(x => x.CategoryID.HasValue && categoryIdList.Contains(x.CategoryID.Value)));
                }
                if (subCategoryIdList != null && subCategoryIdList.Count > 0)
                {
                    filter = Filter.And(filter, Filter.Where(x => !x.SubCategoryID.HasValue || x.SubCategoryID.Value == 0 || (x.SubCategoryID.HasValue && subCategoryIdList.Contains(x.SubCategoryID.Value))));
                }
            }
            //排序 默认按权重排序，其次按上线时间倒序；
            var sort = Sort.Descending(x => x.Rank).Descending(x => x.UpdateTime).Descending(x => x.ID);
            return await base.GetListAsync(filter: filter, sort: sort);
        }
        #endregion

    }
}