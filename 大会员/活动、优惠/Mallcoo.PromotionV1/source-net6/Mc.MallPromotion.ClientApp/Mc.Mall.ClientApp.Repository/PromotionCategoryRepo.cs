using Mc.Mall.ClientApp.ActivityEntity;
using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 活动分类
    /// </summary>
    public class PromotionCategoryRepo : MallSPBaseRepository_Mongo<PromotionCategory, long>
    {

        #region 获取活动优惠分类数据
        /// <summary>
        /// 获取活动优惠分类数据
        /// </summary>
        /// <param name="mallid">商场</param>
        /// <param name="categoryID">分类ID</param>
        /// <param name="type">（优惠、活动）</param>
        /// <returns></returns>
        public async Task<List<PromotionCategory>> GetListByMallAID(long mallid,long? categoryID, PromotionUsedForType type)
        {
            var filter = Filter.Eq(nameof(PromotionCategory.MallID), mallid) & Filter.Eq(nameof(PromotionCategory.UsedForType), type) & Filter.Eq(nameof(PromotionCategory.Status), Status.Normal);
            if(categoryID.HasValue && categoryID.Value>0)
            {
                filter = filter & Filter.Eq(nameof(PromotionCategory.ParentID), categoryID.Value);
            }
            else
            {
                filter = filter & Filter.Eq(nameof(PromotionCategory.ParentID), -1);
            }

            return await base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 根据商场ID与类型查询总分类ID
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<long> GetCategoryID(long mallid, PromotionUsedForType type)
        {
            var filter = Filter.Eq(nameof(PromotionCategory.MallID), mallid) & Filter.Eq(nameof(PromotionCategory.UsedForType), type) & Filter.Eq(nameof(PromotionCategory.Status), Status.Normal) & Filter.Eq(nameof(PromotionCategory.ParentID), -1);
            var model = await base.GetAsync(filter: filter);
            if (model != null)
                return model.ID;
            else
                return 0;
        }

        /// <summary>
        /// 根据商场ID与类型查询总分类ID 返回ID/PromotionDisplayStyle/IsLookBackShow/
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<PromotionCategory> GetCategoryBySomeID(long mallid, PromotionUsedForType type)
        {
            var filter = Filter.Eq(nameof(PromotionCategory.MallID), mallid) & Filter.Eq(nameof(PromotionCategory.UsedForType), type) & Filter.Eq(nameof(PromotionCategory.Status), Status.Normal) & Filter.Eq(nameof(PromotionCategory.ParentID), -1);
            var projection = Projection.Include(x=>x.ID).Include(x=>x.PromotionDisplayStyle).Include(x=>x.IsLookBackShow).Include(x => x.IsSupportBilling).Include(x => x.IsAntiBrushing);
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion

        /// <summary>
        /// 活动分类
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="type">类型(优惠、团购)</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<PromotionCategory>> GetList(long mallID, PromotionUsedForType type)
        {
            List<FilterDefinition<PromotionCategory>> filterList = new List<FilterDefinition<PromotionCategory>>();
            filterList.Add(Filter.Eq(nameof(PromotionCategory.MallID), mallID));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.UsedForType), type));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.Status), Status.Normal));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.NotShowInList), false));

            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter,sort:Sort.Ascending(x=>x.Rank));

            return list;
        }

        /// <summary>
        /// 查询需要的返回值
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="type">查询类型[1:活动;2:优惠]</param>
        /// <param name="projectionType">查询返回字段,默认返回[ID\Name\ParentID\Rank\TypeIcon],2增加[Photo\IsLookBackShow]</param>
        /// <returns></returns>
        public async Task<List<PromotionCategory>> GetListByMallIDAndUsedForType(long mallID, PromotionUsedForType type,int projectionType=1)
        {
            List<FilterDefinition<PromotionCategory>> filterList = new List<FilterDefinition<PromotionCategory>>();
            filterList.Add(Filter.Eq(nameof(PromotionCategory.MallID), mallID));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.UsedForType), type));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.Status), Status.Normal));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.NotShowInList), false));

            var filter = Filter.And(filterList);

            //默认返回参数
            var projection = Projection.Include(nameof(PromotionCategory.ID))
                                       .Include(nameof(PromotionCategory.ParentID))
                                       .Include(nameof(PromotionCategory.Name))
                                       .Include(nameof(PromotionCategory.Rank))
                                       .Include(nameof(PromotionCategory.Photo))
                                       .Include(nameof(PromotionCategory.IsLookBackShow))
                                       .Include(nameof(PromotionCategory.CalendarBGImg))
                                       .Include(x => x.IsNotShowInHome)
                                       .Include(nameof(PromotionCategory.TypeIcon));
            switch (projectionType)
            {
                case 2:
                    projection = projection.Include(nameof(PromotionCategory.Photo));
                    break;
            }


            var sort = Sort.Ascending(x => x.Rank);

            return await base.GetListAsync(filter: filter, projection: projection, sort: sort);
        }


        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="type"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<PromotionCategory> GetEntityByID(long mallid, PromotionUsedForType type,long pid)
        {
            List<FilterDefinition<PromotionCategory>> filterList = new List<FilterDefinition<PromotionCategory>>();
            filterList.Add(Filter.Eq(nameof(PromotionCategory.MallID), mallid));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.UsedForType), type));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.Status), Status.Normal));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.NotShowInList), false));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.ParentID), pid));

            var filter = Filter.And(filterList);
            return await GetAsync(filter);
        }


        #region 查询分类数据
        /// <summary>
        /// 查询分类的父类数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<PromotionCategory> GetParentCategory(long id,long mallID, PromotionUsedForType type)
        {
            var filter = Filter.Eq(nameof(PromotionCategory.MallID),mallID);
            if(id>0)
            {
                filter = Filter.Eq(nameof(PromotionCategory.ID), id);
            }
            else
            {
                filter = filter & Filter.Eq(nameof(PromotionCategory.ParentID),-1) & Filter.Eq(nameof(PromotionCategory.UsedForType),type);
            }
            var projection = Projection.Include(x => x.ID).Include(x => x.PromotionDisplayStyle).Include(x => x.IsSmallType).Include(x => x.IsLookBackShow).Include(x=>x.CalendarBGImg);
            return await base.GetAsync(filter: filter, projection: projection);
        }

        #endregion

        #region 查询所有的有效分类数据
        /// <summary>
        /// 查询所有的有效分类数据
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="type">查询类型</param>
        /// <returns></returns>
        public async Task<List<PromotionCategory>> GetCategoryList(long mallId, PromotionUsedForType type,bool isSearchShowInList = true)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallId),
                                Filter.Eq(x => x.Status, Status.Normal)                               
                );
            if (isSearchShowInList)
            {
                filter = Filter.And(
                                filter,
                                 Filter.Eq(x => x.NotShowInList, false)
                    );
            }
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.ParentID)
                                       .Include(x => x.Level)
                                       .Include(x => x.PromotionDisplayStyle);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 查询不在列表中展示的分类数据
        /// <summary>
        /// 查询指定商场与用途类型下所有不在列表中展示的分类数据（含一级/二级分类）
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="type">用途类型【1:活动；2:优惠】</param>
        /// <returns></returns>
        public async Task<List<PromotionCategory>> GetNotShowInListCategoryList(long mallId, PromotionUsedForType type)
        {
            var filter = Filter.And(
                                Filter.Eq(nameof(PromotionCategory.MallID), mallId),
                                Filter.Eq(nameof(PromotionCategory.UsedForType), type),
                                Filter.Eq(nameof(PromotionCategory.Status), Status.Normal),
                                Filter.Eq(nameof(PromotionCategory.NotShowInList), true)
                );
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.Level);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 查询父级分类推送配置信息
        /// <summary>
        /// 查询父级分类推送配置信息[默认查询活动父类]
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="type">类型【1、活动；2、优惠】</param>
        /// <returns></returns>
        public async Task<PromotionCategory> GetParentCategory(long mallId,PromotionUsedForType type= PromotionUsedForType.Activity)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallId),
                                Filter.Eq(x => x.ParentID, -1),
                                Filter.Eq(x => x.UsedForType, type),
                                Filter.Eq(x => x.Status, Status.Normal)
                );
            return await base.GetAsync(filter: filter);
        }
        #endregion


        #region 获取父级分类
        public async Task<PromotionCategory> GetParentCategory(long mallid)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallid),
                                Filter.Eq(x => x.UsedForType, PromotionUsedForType.Activity),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.ParentID, -1)
                );
            return await base.GetAsync(filter: filter);
        }
        #endregion
    }
}
