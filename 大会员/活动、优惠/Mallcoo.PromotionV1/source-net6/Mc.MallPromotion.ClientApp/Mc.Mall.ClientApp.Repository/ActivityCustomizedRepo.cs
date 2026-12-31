using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 活动定制
    /// </summary>
    public class ActivityCustomizedRepo : MallSPBaseRepository_Mongo<Promotion, long>
    {
        #region 根据条件获取列表
        /// <summary>
        /// 根据条件获取列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="type">类型【1、活动；2、优惠】</param>
        /// <param name="searchType">查询类型【0、全部；1、即将上线；2、进行中；3、往期】</param>
        /// <param name="categoryID">一级分类ID</param>
        /// <param name="subCategoryID">二级分类ID</param>
        /// <param name="keyword">关键字</param>
        /// <param name="isUseTimePeriod">是否使用区间</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="isShowParentData">是否展示往期回顾【在不传时间时使用】</param>
        /// <param name="orderField">排序</param>
        /// <param name="categoryIdList">一级分类集合</param>
        /// <param name="subCategoryIdList">二级分类集合</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据></param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetList(long mallID, PromotionUsedForType type, int searchType,long categoryID,long subCategoryID,string keyword,bool isUseTimePeriod, DateTime? startTime,
                                                   DateTime? endTime,bool isShowParentData, int orderField, List<long> categoryIdList, List<long> subCategoryIdList, int pageIndex=1,int pageSize = 10)
        {
            var filter = GetListFilter(mallID:mallID, type:type, searchType:searchType, categoryID: categoryID, subCategoryID: subCategoryID, keyword: keyword, isUseTimePeriod: isUseTimePeriod, startTime: startTime, endTime: endTime,isShowParentData:isShowParentData, categoryIdList: categoryIdList,subCategoryIdList: subCategoryIdList);
            var sort = GetListSort(orderField: orderField);
            var skip = (pageIndex - 1) * pageSize;
            return await base.GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: skip);
        }
        #endregion

        #region 根据参数拼接条件
        private FilterDefinition<Promotion> GetListFilter(long mallID, PromotionUsedForType type, int searchType, long categoryID, long subCategoryID, string keyword, bool isUseTimePeriod, DateTime? startTime,
                                                   DateTime? endTime, bool isShowParentData, List<long> categoryIdList, List<long> subCategoryIdList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.UsedForType,type),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.NotShowInList,false)                                
                );
            if(categoryID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.CategoryID,categoryID)
                    );
            }
            if (subCategoryID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.SubCategoryID, subCategoryID)
                    );
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                filter = Filter.And(
                              filter,
                              Filter.Where(x => x.Name.ToLower().Contains(keyword.ToLower()) || (!string.IsNullOrEmpty(x.SubTitle) && x.SubTitle.ToLower().Contains(keyword.ToLower())))
                  ) ;
            }
            if (isUseTimePeriod && startTime.HasValue && endTime.HasValue)
            {
                filter = Filter.And(
                                filter,
                                Filter.Or(
                                       Filter.And(
                                              Filter.Lt(x => x.StartTime,startTime.Value),
                                              Filter.Gt(x => x.EndTime,startTime.Value)
                                           ),
                                       Filter.And(
                                              Filter.Gt(x => x.StartTime, startTime.Value),
                                              Filter.Lt(x => x.StartTime, endTime.Value)
                                           )
                                    )
                    );
                filter = Filter.And(
                                filter,
                                Filter.Or(
                                     Filter.Where(x => !x.ShowStartTime.HasValue || !x.ShowEndTime.HasValue), // 没配置展示时间
                                     Filter.Where(x => x.ShowStartTime.HasValue && x.ShowEndTime.HasValue && (
                                                       (x.ShowStartTime.Value < startTime.Value && x.ShowEndTime.Value > startTime.Value ) || 
                                                        x.ShowStartTime.Value > startTime.Value && x.ShowStartTime.Value < endTime.Value )
                                                       )
                                    )
                    );
            }
            else
            {
                if (!isShowParentData)
                {
                    filter = Filter.And(
                                    filter,
                                    Filter.Or(
                                         Filter.Where(x => !x.ShowStartTime.HasValue || !x.ShowEndTime.HasValue), // 都没有值
                                         Filter.Where(x => x.ShowStartTime.HasValue && x.ShowEndTime.HasValue && x.ShowStartTime.Value < DateTime.Now && x.ShowEndTime.Value > DateTime.Now)
                                        )
                        );
                }
                else
                {
                    filter = Filter.And(
                                    filter,
                                    Filter.Where(x => !x.ShowStartTime.HasValue || !x.ShowEndTime.HasValue) // 都没有值
                        );
                }
            }
            if (categoryIdList != null && categoryIdList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CategoryID.HasValue && categoryIdList.Contains(x.CategoryID.Value)));
            }
            if (subCategoryIdList != null && subCategoryIdList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.SubCategoryID.HasValue && subCategoryIdList.Contains(x.SubCategoryID.Value)));
            }
            if (searchType > 0)
            {
                var cTime = DateTime.Now;
                switch (searchType)
                {
                    case 1: //即将上线
                        filter = Filter.And(
                                        filter,
                                        Filter.Gt(x => x.StartTime, cTime)
                            );
                        break;
                    case 2: //进行中
                        filter = Filter.And(
                                        filter,
                                        Filter.Lte(x => x.StartTime, cTime),
                                        Filter.Gt(x => x.EndTime, cTime)
                            );
                        break;
                    case 3:
                        filter = Filter.And(
                                        filter,
                                        Filter.Lte(x => x.EndTime, cTime)
                            );
                        break;
                }
            }


            return filter;
        }
        #endregion

        #region 获取排序
        /// <summary>
        /// 获取排序
        /// </summary>
        /// <param name="orderField"></param>
        /// <returns></returns>
        private SortDefinition<Promotion> GetListSort(int orderField)
        {
            var sortBy = Sort.Descending(x => x.ID);
            switch (orderField)
            {
                case 1:
                    //默认选择权重排序（权重相同时按照活动开始时间升序排列）
                    sortBy = Sort.Descending(x => x.Rank).Ascending(x => x.StartTime).Ascending(x => x.ID);
                    break;
                case 2://开始时间升序
                    sortBy = Sort.Ascending(x => x.StartTime).Ascending(x => x.ID);
                    break;
                case 3://开始时间降序
                    sortBy = Sort.Descending(x => x.StartTime).Descending(x => x.ID);
                    break;
                case 4: //结束时间升序
                    sortBy = Sort.Ascending(x => x.EndTime).Ascending(x => x.ID);
                    break;
                case 5://结束时间降序
                    sortBy = Sort.Descending(x => x.EndTime).Descending(x => x.ID);
                    break;
                case 6://权重倒序
                    sortBy = Sort.Descending(x => x.Rank).Descending(x => x.ID);
                    break;
                case 7://发布时间倒序-->改为创建时间倒序
                    sortBy = Sort.Descending(x => x.CreateTime).Descending(x => x.ID);
                    break;
            }
            return sortBy;
        }
        #endregion
    }
}
