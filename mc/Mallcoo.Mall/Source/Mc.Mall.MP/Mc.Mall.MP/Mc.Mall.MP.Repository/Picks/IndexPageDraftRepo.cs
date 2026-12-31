using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class IndexPageDraftRepo : BaseETRepo<IndexPageDraft, long>, IPageRepo
    {
        private FilterDefinition<IndexPageDraft> GetFilterForList(long mallID, PlatForm? platForm, PageType? pageType)
        {
            var filterList = new List<FilterDefinition<IndexPageDraft>>();
            filterList.Add(Filter.Where(t => t.MallID == mallID));
            filterList.Add(Filter.Where(t => t.Status != Status.Deleted));
            if (platForm.HasValue)
            {
                filterList.Add(Filter.Where(t => t.PlatForm == platForm));
            }
            if (pageType.HasValue)
            {
                filterList.Add(Filter.Where(t => t.PageType == pageType));
            }

            var filter = Filter.And(filterList);
            return filter;
        }
        public async Task<List<IndexPageDraft>> GetList(long mallID, PlatForm? platForm, PageType? pageType)
        {
            var filter = GetFilterForList(mallID, platForm, pageType);
            MongoDB.Driver.SortDefinition<IndexPageDraft> sort = Sort.Descending(t => t.IsActive).Descending(t => t.UpdateTime);
            var list = await GetListAsync(filter, sort: sort);
            return list;
        }

        public async Task<List<IndexPageDraft>> GetList(long mallID, PlatForm? platForm, PageType? pageType, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilterForList(mallID, platForm, pageType);

            SortDefinition<IndexPageDraft> sort = null;
            switch (sf)
            {
                case "Name":
                    sort = sd == "desc" ? Sort.Descending(t => t.IsActive).Descending(t => t.PageSettingName) : Sort.Descending(t => t.IsActive).Ascending(t => t.PageSettingName);
                    break;
                case "UpdateTime":
                    sort = sd == "desc" ? Sort.Descending(t => t.IsActive).Descending(t => t.UpdateTime) : Sort.Descending(t => t.IsActive).Ascending(t => t.UpdateTime);
                    break;
                default:
                    sort = Sort.Descending(t => t.IsActive).Descending(t => t.UpdateTime);
                    break;
            }
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;


            var list = await GetListAsync(filter, sort: sort, limit: limit, skip: skip);
            return list;
        }

        public async Task<long> GetCount(long mallID, PlatForm? platForm, PageType? pageType)
        {
            var filter = GetFilterForList(mallID, platForm, pageType);
            var count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 名称在商场内判重
        /// </summary>
        /// <param name="rid"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public Task<bool> ExistsName(long mallID, long ID, string name, PlatForm platForm, PageType pageType)
        {
            List<FilterDefinition<IndexPageDraft>> filterList = new List<FilterDefinition<IndexPageDraft>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.PageSettingName, name));
            filterList.Add(Filter.Ne(x => x.Status, Enum.Status.Deleted));
            filterList.Add(Filter.Eq(x => x.PlatForm, platForm));
            filterList.Add(Filter.Eq(x => x.PageType, pageType));

            if (ID > 0)//编辑
            {
                filterList.Add(Filter.Ne(x => x.ID, ID));
            }
            var filter = Filter.And(filterList);

            return ExistsAsync(filter);
        }

        /// <summary>
        /// 名称在商场内判重
        /// </summary>
        /// <param name="rid"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public Task<bool> ExistsName(long mallID, long ID, string name, List<PlatForm> platForms, PageType pageType)
        {
            List<FilterDefinition<IndexPageDraft>> filterList = new List<FilterDefinition<IndexPageDraft>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.PageSettingName, name));
            filterList.Add(Filter.Ne(x => x.Status, Enum.Status.Deleted));
            filterList.Add(Filter.Where(x => platForms.Contains(x.PlatForm)));
            filterList.Add(Filter.Eq(x => x.PageType, pageType));

            if (ID > 0)//编辑
            {
                filterList.Add(Filter.Ne(x => x.ID, ID));
            }
            var filter = Filter.And(filterList);

            return ExistsAsync(filter);
        }

        public Task SetActive(long mallID, long ID, PlatForm platForm, PageType pageType, string appId = "")
        {
            if (string.IsNullOrEmpty(appId))
                return UpdateManyAsync(t => t.MallID == mallID && t.ID != ID &&string.IsNullOrEmpty(t.AppId) && t.PlatForm == platForm && t.PageType == pageType, x => Update.Set("PublishState", 0).Set("IsActive", false), writeConcern: WriteConcern.Acknowledged);
            else
                return UpdateManyAsync(t => t.MallID == mallID && t.ID != ID && t.PlatForm == platForm && t.PageType == pageType && t.AppId == appId, x => Update.Set("PublishState", 0).Set("IsActive", false), writeConcern: WriteConcern.Acknowledged);
        }

        public Task<IndexPageDraft> GetAsync(long mallID, long ID, PlatForm platForm, PageType pageType)
        {
            return GetAsync(t => t.MallID == mallID && t.ID == ID && t.PlatForm == platForm && t.PageType == pageType && t.Status == Status.Normal);
        }

        public async Task<IndexPage> GetAsync(long mallID, PlatForm platForm, PageType pageType)
        {
            return await GetAsync(t => t.MallID == mallID && t.PlatForm == platForm && t.PageType == pageType && t.Status == Status.Normal);
        }
        public new async Task<IndexPage> GetOne(long ID)
        {
            return await GetAsync(t => t.ID == ID && t.Status != Status.Deleted);
        }

        public Task UpdateOne(IndexPage entity, BsonDocument entityold, long userID, string userName, DateTime? updateTime = null, bool acknowledged = false)
        {
            if (entity.ID > 0)
            {
                return UpdateAsync(entity, entityold, userID, userName, updateTime, acknowledged);
            }
            else
            {
                return InsertAsync(entity, userID, userName, updateTime, acknowledged);
            }
        }

        #region 查询数据
        /// <summary>
        /// 根据条件查询数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<IndexPageDraft> GetIndexPageDraftByID(long id,long mallID)
        {
            var filter = Filter.And(Filter.Eq(nameof(IndexPageDraft.ID), id), Filter.Eq(nameof(IndexPageDraft.MallID), mallID));
            var projection = Projection.Include(nameof(IndexPageDraft.ID)).Include(nameof(IndexPageDraft.PageItemList));
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion


        #region 页面管理2.0

        #region 查询列表数据
        /// <summary>
        /// 查询列表数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="platForm">应用平台</param>
        /// <param name="pageType">应用页面</param>
        /// <param name="key">查询数据</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<IndexPageDraft>, long>> GetPageListV2(long mallID, PlatForm? platForm, PageType? pageType, string key, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.And(Filter.Eq(nameof(IndexPageDraft.MallID), mallID),
                                    Filter.Eq(nameof(IndexPageDraft.Status), Status.Normal),
                                    Filter.Ne(nameof(IndexPageDraft.PageType), PageType.WxMiniLogin));
            //应用平台
            if (platForm.HasValue & platForm.Value > 0)
            {
                filter = Filter.And(filter, Filter.ElemMatch(x => x.PageApplyPlatformList, (new FilterDefinitionBuilder<PageApplyPlatform>()).Where(y => y.PlatForm == platForm.Value)));
            }
            //应用页面
            if (pageType.HasValue && pageType.Value > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(IndexPageDraft.PageType), pageType.Value));
            }
            //搜索数据 ID与小程序AppID全匹配 页面名称模糊
            if (!string.IsNullOrEmpty(key))
            {
                var filterOr = Filter.Or(Filter.Where(x => x.PageSettingName.ToLower().Contains(key.ToLower())),
                                         Filter.ElemMatch(x => x.PageApplyPlatformList, (new FilterDefinitionBuilder<PageApplyPlatform>()).Where(y => y.AppID.ToLower() == key.ToLower()))
                                         );
                // 判断Key是不是全数字 如果是则可以查询是否为ID查询
                long pageId = 0;
                if (long.TryParse(key, out pageId))
                {
                    //可以为数字
                    filterOr = Filter.Or(filterOr, Filter.Eq(nameof(IndexPageDraft.ID), pageId));
                }
                filter = Filter.And(filter, filterOr);
            }
            // 查询列表时只需要返回自己需要的
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.MallID)
                                       .Include(x => x.PageSettingName)
                                       .Include(x => x.IsActive)
                                       .Include(x => x.PublishState)
                                       .Include(x => x.CreateTime)
                                       .Include(x => x.Creator)
                                       .Include(x => x.UpdateTime)
                                       .Include(x => x.PlatForm)
                                       .Include(x => x.PageType)
                                       .Include(x => x.Updator)
                                       .Include(x => x.Verson)
                                       .Include(x => x.PageDesc)
                                       .Include(x => x.PageApplyPlatformList);
            var sort = Sort.Descending(x => x.PublishState).Descending(x=> x.IsActive).Descending(x => x.UpdateTime);
            var count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, projection: projection, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);

            return new Tuple<List<IndexPageDraft>, long>(list, count);
        }

        #endregion

        #region 获取需要展示的页面设置数据
        /// <summary>
        /// 获取需要展示的页面设置数据
        /// </summary>
        /// <param name="pageId">页面ID</param>
        /// <returns></returns>
        public async Task<IndexPageDraft> GetPageSettingPage(long pageId)
        {
            var filter = Filter.Eq(nameof(IndexPageDraft.ID), pageId);
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.PageSettingName)
                                       .Include(x => x.MallID)
                                       .Include(x => x.PageDesc)
                                       .Include(x => x.PageType)
                                       .Include(x => x.PageApplyPlatformList)
                                       .Include(x => x.Status);
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 查询商场配置信息
        /// <summary>
        /// 查询商场配置信息
        /// </summary>
        /// <param name="pageId">页面ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<IndexPageDraft> GetIndexPageEntity(long pageId, long mallID)
        {
            var filter = Filter.And(Filter.Eq(nameof(IndexPageDraft.ID), pageId),
                                   Filter.Eq(nameof(IndexPageDraft.MallID), mallID),
                                   Filter.Eq(nameof(IndexPageDraft.Status), Status.Normal)
                                   );
            var projection = Projection.Include(nameof(IndexPageDraft.PageApplyPlatformList))
                                       .Include(nameof(IndexPageDraft.PageSettingName))
                                       .Include(nameof(IndexPageDraft.PageType))
                                       .Include(nameof(IndexPageDraft.BottomMenu))
                                       .Include(nameof(IndexPageDraft.PublishState))
                                       .Include(nameof(IndexPageDraft.PageItemList));

            return await base.GetAsync(filter: filter, projection: projection);
        }

        #endregion

        #region 保存页面设置信息
        /// <summary>
        /// 页面设置信息保存
        /// </summary>
        /// <param name="pageId">页面ID</param>
        /// <param name="pageName">页面名称</param>
        /// <param name="pageDesc">页面描述</param>
        /// <param name="pageType">页面类型</param>
        /// <param name="pageApplyList">绑定的应用数据</param>
        /// <returns></returns>
        public async Task<bool> ModifyPageSetting(long pageId, string pageName, string pageDesc, PageType pageType, List<PageApplyPlatform> pageApplyList, string userName, long userId)
        {
            var filter = Filter.Eq(nameof(IndexPageDraft.ID), pageId);
            var update = Update.Set(x => x.PageSettingName, pageName)
                               .Set(x => x.PageDesc, pageDesc)
                               .Set(x => x.PublishState, 0)
                               //.Set(x => x.IsActive, false)
                               .Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.Updator, userName)
                               .Set(x => x.UpdatorID, userId)
                               .Set(x => x.PageApplyPlatformList, pageApplyList)
                               .Set(x => x.PageType, pageType);
            var modifyEntity = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return modifyEntity != null;
        }
        #endregion

        #region 更改页面位置
        public async Task<bool> ModifyPageTypeByID(long pageId,PageType pageType)
        {
            var filter = Filter.Eq(nameof(IndexPageDraft.ID), pageId);
            var update = Update.Set(x => x.PageType, pageType);
            var modifyEntity = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return modifyEntity != null;

        }

        #endregion

        #region 删除页面
        /// <summary>
        /// 删除页面
        /// </summary>
        /// <param name="pageId"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<bool> PageDoDelete(long pageId, long mallId, long userId, string userName)
        {
            if (pageId < 1)
            {
                return false;
            }
            var filter = Filter.And(Filter.Eq(nameof(IndexPageDraft.ID), pageId), Filter.Eq(nameof(IndexPageDraft.MallID), mallId), Filter.Eq(nameof(IndexPageDraft.Status), Status.Normal));
            var update = Update.Set(nameof(IndexPageDraft.Status), Status.Deleted)
                               .Set(nameof(IndexPageDraft.UpdateTime), DateTime.Now)
                               .Set(nameof(IndexPageDraft.Updator), userName)
                               .Set(nameof(IndexPageDraft.UpdatorID), userId);
            var delEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return delEn != null;
        }
        #endregion

        #region 修改发布配置
        /// <summary>
        /// 修改发布配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pageID">页面ID</param>
        /// <param name="pageApplicationList">绑定的应用</param>
        /// <param name="isModifyPublishStatus">发布状态修改【0、不对发布状态进行操作；1、把发布状态改为已发布；2、把发布状态改为未发布】</param>
        /// <returns></returns>
        public async Task<bool> ModifyApplicationConfig(long mallID, long pageID, List<PageApplyPlatform> pageApplicationList, int isModifyPublishStatus = 0)
        {
            var filter = Filter.And(Filter.Eq(nameof(IndexPageDraft.ID), pageID), Filter.Eq(nameof(IndexPageDraft.MallID), mallID));
            var update = Update.Set(nameof(IndexPageDraft.PageApplyPlatformList), pageApplicationList);
            switch (isModifyPublishStatus)
            {
                case 1:
                    update = update.Set(nameof(IndexPageDraft.PublishState), 1).Set(nameof(IndexPageDraft.IsActive), true);
                    break;
                case 2:
                    update = update.Set(nameof(IndexPageDraft.PublishState), 0).Set(nameof(IndexPageDraft.IsActive), false);
                    break;
            }
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }
        #endregion

        #region 修改电商的发布配置
        /// <summary>
        /// 修改电商的发布配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageID"></param>
        /// <param name="publishState">发布状态修改【0、不对发布状态进行操作；1、把发布状态改为已发布；2、把发布状态改为未发布】</param>
        /// <returns></returns>
        public async Task<bool> ModifyShoppingMallConfig(long mallID,long pageID,int publishState)
        {
            var filter = Filter.And(Filter.Eq(nameof(IndexPageDraft.ID), pageID), Filter.Eq(nameof(IndexPageDraft.MallID), mallID));
            var update = Update.Set(x => x.PublishState, publishState);
            switch (publishState)
            {
                case 1:
                    update = update.Set(x => x.IsActive,true);
                    break;
                case 2:
                    update = update.Set(x => x.IsActive, false).Set(x => x.PublishState, 0);
                    break;
            }
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }

        #endregion

        #region 查询商场下和条件一样的已发布配置信息
        /// <summary>
        /// 查询商场下和条件一样的已发布配置信息
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="pageID">页面ID</param>
        /// <param name="platForm">应用平台</param>
        /// <param name="pageType">页面类型</param>
        /// <param name="appId">小程序AppID</param>
        /// <returns></returns>
        public async Task<List<IndexPageDraft>> GetPublishIndexPage(long mallId, long pageID, PlatForm platForm, PageType pageType, string appId)
        {// 定义应用到Filter
            var elemmaatchFilter = (new FilterDefinitionBuilder<PageApplyPlatform>());
            // 查询页面下平台下appId也相同的已发布数据
            var filter = Filter.And(Filter.Eq(nameof(IndexPageDraft.MallID), mallId),
                                  Filter.Eq(nameof(IndexPageDraft.Status), Status.Normal),
                                  Filter.Ne(nameof(IndexPageDraft.ID), pageID),
                                  Filter.Eq(nameof(IndexPageDraft.PublishState), 1),
                                  Filter.ElemMatch(nameof(IndexPageDraft.PageApplyPlatformList),
                                                elemmaatchFilter.Where(x => x.AppID == appId & x.PageType == pageType && x.PlatForm == platForm))
                                  );
            var projection = Projection.Include(x => x.ID).Include(nameof(IndexPageDraft.PageApplyPlatformList)).Include(nameof(IndexPageDraft.MallID));
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region  查询已发布的电商数据
        /// <summary>
        /// 查询已发布的电商数据
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="pageID">主键ID</param>
        /// <returns></returns>
        public async Task<List<IndexPageDraft>> GetPublishShoppingIndexPage(long mallId, long pageID, PageType pageType = PageType.ShoppingIndex)
        {
            var filter = Filter.And( 
                         Filter.Eq(x => x.MallID,mallId),
                         Filter.Eq(x => x.PublishState,1),
                         Filter.Eq(x => x.PageType, pageType),
                         Filter.Ne(x => x.ID,pageID)
                         );
            var projection = Projection.Include(x => x.ID).Include(nameof(IndexPageDraft.MallID));
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 配置名称是否存在
        /// <summary>
        /// 配置名称是否存在
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pageID">页面ID</param>
        /// <param name="name"></param>
        /// <returns></returns>
        public Task<bool> ExistsConfigName(long mallID, long pageID, string name)
        {
            List<FilterDefinition<IndexPageDraft>> filterList = new List<FilterDefinition<IndexPageDraft>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.PageSettingName, name));
            filterList.Add(Filter.Ne(x => x.Status, Enum.Status.Deleted));

            if (pageID > 0)//编辑
            {
                filterList.Add(Filter.Ne(x => x.ID, pageID));
            }
            var filter = Filter.And(filterList);

            return ExistsAsync(filter);
        }
        #endregion

        #region 查询数据
        /// <summary>
        /// 根据条件查询数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<IndexPageDraft> GetIndexPageDraftByIDV2(long id, long mallID)
        {
            var filter = Filter.And(Filter.Eq(nameof(IndexPageDraft.ID), id), Filter.Eq(nameof(IndexPageDraft.MallID), mallID));
            var projection = Projection.Include(nameof(IndexPageDraft.ID)).Include(nameof(IndexPageDraft.PageItemList));
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 查询需要刷的数据列表
        /// <summary>
        /// 查询需要刷的数据列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<IndexPageDraft>> GetNeedRefreshPageList(long mallID)
        {
            var filter = Filter.And(Filter.Eq(nameof(IndexPageDraft.MallID), mallID),
                                    Filter.Eq(nameof(IndexPageDraft.Status), Status.Normal),
                                    Filter.Ne(nameof(IndexPageDraft.Verson), 2),
                                    Filter.Ne(nameof(IndexPageDraft.PageType), PageType.WxMiniLogin),
                                    Filter.Where(x => x.PageApplyPlatformList == null || x.PageApplyPlatformList.Count < 1));
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.PlatForm)
                                       .Include(x => x.MallID)
                                       .Include(x => x.PageType)
                                       .Include(x => x.PublishState)
                                       .Include(x => x.AppId)
                                       .Include(x => x.UpdatorID)
                                       .Include(x => x.Updator)
                                       .Include(x => x.UpdateTime);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 批量刷数据
        /// <summary>
        /// 批量刷数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<IndexPageDraft>> GetNeedRefreshPageListByMallIdList(List<long> mallIDList)
        {
            var filter = Filter.And(Filter.In(nameof(IndexPageDraft.MallID), mallIDList),
                                    Filter.Eq(nameof(IndexPageDraft.Status), Status.Normal),
                                    Filter.Ne(nameof(IndexPageDraft.Verson), 2),
                                    Filter.Ne(nameof(IndexPageDraft.PageType), PageType.WxMiniLogin),
                                    Filter.Where(x => x.PageApplyPlatformList == null || x.PageApplyPlatformList.Count < 1));
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.PlatForm)
                                       .Include(x => x.MallID)
                                       .Include(x => x.PageType)
                                       .Include(x => x.PublishState)
                                       .Include(x => x.AppId)
                                       .Include(x => x.UpdatorID)
                                       .Include(x => x.Updator)
                                       .Include(x => x.UpdateTime);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 修改数据
        /// <summary>
        /// 修改数据
        /// </summary>
        /// <param name="pageId"></param>
        /// <param name="pageApplyPlatList"></param>
        /// <returns></returns>
        public async Task<IndexPageDraft> ModifyRefreshPageIndex(long pageId, List<PageApplyPlatform> pageApplyPlatList)
        {
            var filter = Filter.Eq(nameof(IndexPageDraft.ID), pageId);
            var update = Update.Set(nameof(IndexPageDraft.Verson), 2).Set(nameof(IndexPageDraft.PageApplyPlatformList), pageApplyPlatList);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region  查询已发布的付费会员数据
        /// <summary>
        /// 查询已发布的电商数据
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="pageID">主键ID</param>
        /// <returns></returns>
        public async Task<List<IndexPageDraft>> GetPublishVipCardIndexPage(long mallId, long pageID)
        {
            var filter = Filter.And(
                         Filter.Eq(x => x.MallID, mallId),
                         Filter.Eq(x => x.PublishState, 1),
                         Filter.Eq(x => x.PageType, PageType.VipMember),
                         Filter.Ne(x => x.ID, pageID)
                         );
            var projection = Projection.Include(x => x.ID).Include(nameof(IndexPageDraft.MallID));
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 修改付费会员
        public async Task<bool> ModifyVipCardConfig(long mallID, long pageID)
        {
            var filter = Filter.And(Filter.Eq(nameof(IndexPageDraft.ID), pageID), Filter.Eq(nameof(IndexPageDraft.MallID), mallID));
            var update = Update.Set(x => x.IsActive, false).Set(x => x.PublishState, 0);            
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }

        #endregion


        #region 定制 -- 查询自定义的数据
        /// <summary>
        /// 查询有效的自定义页面列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="pageType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<IndexPageDraft>,long>> GetCustomPageList(long mallId,string name,PageType pageType = PageType.Custom,int pageIndex = 1,int pageSize = 10)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallId),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.PageType, pageType)
                );
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(
                                filter,
                                Filter.Where(x=> x.PageSettingName.ToLower().Contains(name.ToLower()))
                    );
            }
            var count = await base.CountAsync(filter: filter);
            if(count < 1)
            {
                return new Tuple<List<IndexPageDraft>, long>(new List<IndexPageDraft>(), 0);
            }
            var projection = Projection.Include(x => x.PageSettingName)
                                       .Include(x => x.ID)
                                       .Include(x => x.MallID)
                                       .Include(x => x.UpdateTime)
                                       .Include(x => x.CreateTime)
                                       .Include(x => x.Updator)
                                       .Include(x => x.UpdatorID);                
            var sort = Sort.Descending(x => x.UpdateTime).Descending(x => x.ID);
            var skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, projection: projection, sort: sort, limit: pageSize, skip: skip);

            return new Tuple<List<IndexPageDraft>, long>(list, count);
        }
        #endregion

        #endregion
    }
}
