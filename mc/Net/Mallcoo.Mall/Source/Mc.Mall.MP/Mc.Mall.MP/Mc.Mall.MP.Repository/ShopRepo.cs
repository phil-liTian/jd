﻿﻿﻿using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class ShopRepo : MallBase_OPLog_Repository_Mongo<Mc.Mall.Entity.Shop, long>
    {
        /// <summary>
        /// 通过商户的id获取当前商场的id
        /// </summary>
        /// <param name="id">商户id</param>
        /// <returns></returns>
        public async Task<long> GetMallIDByShopID(long id)
        {
            long mallID = 0;
            Dictionary<string, int> dict = new Dictionary<string, int>();
            dict.Add("MallID", 1);
            var shop = await GetAsync(t => t.ID == id, includeFieldExp: t => new { t.MallID });
            if (shop != null)
            {
                mallID = shop.MallID;
            }
            return mallID;
        }

        /// <summary>
        /// 获取商户列表 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopType"></param>
        /// <param name="commercialTypeID"></param>
        /// <param name="status"></param>
        /// <param name="infoIntegrity"></param>
        /// <param name="blockID"></param>
        /// <param name="floorID"></param>
        /// <param name="doorNo"></param>
        /// <param name="keyword"></param>
        /// <param name="sf">排序字段信息</param>
        /// <param name="sd">排序方式：升序或是降序</param>
        /// <param name="memberShopType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        public async Task<List<Shop>> GetList(long? mallID, int? shopType, int? commercialTypeID, int? status, int? floorID, string doorNo, int? infoID, int? blockID, string shopCode, string keyword, string sf = "_id", string sd = "desc", int pageIndex = 1, int pageSize = 0, int shelfOffStatus = 0, int opStatus = 0, int? serviceId = null, string aiTagKeyword = null, int? aiTagStatus = null)
        {
            var filter = GetFilter(mallID, shopType, commercialTypeID, status, floorID, doorNo, infoID, blockID, shopCode, keyword, shelfOffStatus: shelfOffStatus, opStatus: opStatus, serviceId: serviceId, aiTagKeyword: aiTagKeyword, aiTagStatus: aiTagStatus);

            SortDefinition<Shop> sort = null;
            switch (sf)
            {
                case "Rank":
                    sort = sd == "desc" ? Sort.Descending(t => t.Rank) : Sort.Ascending(t => t.Rank);
                    break;
                case "PraiseSum":
                    sort = sd == "desc" ? Sort.Descending(t => t.PraiseSum) : Sort.Ascending(t => t.PraiseSum);
                    break;
                case "CommentCount":
                    sort = sd == "desc" ? Sort.Descending(t => t.CommentCount) : Sort.Ascending(t => t.CommentCount);
                    break;
                case "UpdateTime":
                    sort = sd == "desc" ? Sort.Descending(t => t.UpdateTime) : Sort.Ascending(t => t.UpdateTime);
                    break;
            }
            if (sort == null)
            {
                sort = Sort.Descending(x => x.ID);
            }
            else
            {
                sort = sort.Descending(x => x.ID);
            }

            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            //count = await CountAsync(filter);
            var rlis = list.ToList();
            return rlis;
        }


        /// <summary>
        /// 获取商户列表 Count
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopType"></param>
        /// <param name="commercialTypeID"></param>
        /// <param name="status"></param>
        /// <param name="infoIntegrity"></param>
        /// <param name="blockID"></param>
        /// <param name="floorID"></param>
        /// <param name="doorNo"></param>
        /// <param name="keyword"></param>
        /// <param name="sf">排序字段信息</param>
        /// <param name="sd">排序方式：升序或是降序</param>
        /// <param name="memberShopType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="fields"></param>
        /// <param name="shelfOffStatus">展示状态</param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, int? shopType, int? commercialTypeID, int? status, int? floorID, string doorNo, int? infoID, int? blockID, string shopCode, string keyword, string sf = "_id", string sd = "desc", int shelfOffStatus = 0, int opStatus = 0, int? serviceId = null, string aiTagKeyword = null, int? aiTagStatus = null)
        {
            var filter = GetFilter(mallID, shopType, commercialTypeID, status, floorID, doorNo, infoID, blockID, shopCode, keyword, shelfOffStatus: shelfOffStatus, opStatus: opStatus, serviceId: serviceId, aiTagKeyword: aiTagKeyword, aiTagStatus: aiTagStatus);
            long count = await CountAsync(filter);
            return count;
        }


        public FilterDefinition<Shop> GetFilter(long? mallID, int? shopType, int? commercialTypeID, int? status, int? floorID, string doorNo, int? infoID, int? blockID, string shopCode, string keyword, int shelfOffStatus = 0, int opStatus = 0, int? serviceId = null, string aiTagKeyword = null, int? aiTagStatus = null)
        {
            List<FilterDefinition<Shop>> filterList = new List<FilterDefinition<Shop>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq("MallID", mallID.Value));
            }
            if (shopType.HasValue)
            {
                filterList.Add(Filter.Eq("ShopType", shopType.Value));
            }
            if (commercialTypeID.HasValue)
            {
                filterList.Add(Filter.Eq("CommercialTypeID", commercialTypeID.Value));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq("Status", status.Value));
            }
            else
            {
                filterList.Add(Filter.Ne("Status", Status.Deleted));
            }
            if (floorID.HasValue)
            {
                filterList.Add(Filter.ElemMatch("ShopFloorList", (new FilterDefinitionBuilder<ShopFloor>()).In("FloorID", new BsonArray(new List<long> { floorID.Value }))));
            }
            if (!string.IsNullOrEmpty(doorNo))
            {
                //filterList.Add(Filter.ElemMatch(t=>t.ShopFloorList, (new FilterDefinitionBuilder<Shop>()).In("DoorNo", new BsonArray(new List<string> { doorNo }))));
                filterList.Add(Filter.ElemMatch("ShopFloorList", (new FilterDefinitionBuilder<ShopFloor>()).In("DoorNo", new BsonArray(new List<string> { doorNo }))));
            }
            if (infoID.HasValue)
            {
                //<option value="0">完整</option>
                //<option value="1">缺落位</option>
                //<option value="2">缺logo</option>
                //<option value="3">缺头图</option>
                //<option value="4">缺电话</option>
                //<option value="5">缺简介</option>
                //<option value="6">缺必填项</option>
                if (infoID.Value == 0)
                {
                    filterList.Add(Filter.Where(t => t.ShopFloorList != null && t.ShopFloorList.Count > 0 && !string.IsNullOrEmpty(t.Logo) && !string.IsNullOrEmpty(t.Photo) && t.TelphoneList != null && t.TelphoneList.Count > 0 && !string.IsNullOrEmpty(t.Desc)));
                }
                else if (infoID.Value == 1)
                {
                    filterList.Add(Filter.Where(t => t.ShopFloorList == null || t.ShopFloorList.Count == 0));
                }
                else if (infoID.Value == 2)
                {
                    filterList.Add(Filter.Where(t => string.IsNullOrEmpty(t.Logo)));
                }
                else if (infoID.Value == 3)
                {
                    filterList.Add(Filter.Where(t => string.IsNullOrEmpty(t.Photo)));
                }
                else if (infoID.Value == 4)
                {
                    filterList.Add(Filter.Where(t => t.TelphoneList == null || t.TelphoneList.Count == 0));
                }
                else if (infoID.Value == 5)
                {
                    filterList.Add(Filter.Where(t => string.IsNullOrEmpty(t.Desc)));
                }
                else if (infoID.Value == 6)
                {
                    filterList.Add(Filter.Where(t => string.IsNullOrEmpty(t.Name) || string.IsNullOrEmpty(t.PinYin) || t.CommercialTypeID == 0 || t.SubCommercialTypeID == 0));
                }
            }
            if (blockID.HasValue)
            {
                filterList.Add(Filter.Eq("BlockID", blockID.Value));
            }
            if (!string.IsNullOrEmpty(shopCode))
            {
                filterList.Add(Filter.Eq("ShopCode", shopCode));
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                long id = 0;

                if (long.TryParse(keyword, out id))
                {
                    filterList.Add(Filter.Where(t => t.ID.Equals(id) || t.Name.ToLower().Contains(keyword.ToLower()) || t.PinYin.ToLower().Contains(keyword.ToLower()) || t.SecondaryName.ToLower().Contains(keyword.ToLower())));
                }
                else
                {
                    filterList.Add(Filter.Where(t => t.Name.ToLower().Contains(keyword.ToLower()) || t.PinYin.ToLower().Contains(keyword.ToLower()) || t.SecondaryName.ToLower().Contains(keyword.ToLower())));
                }

            }
            if(shelfOffStatus > 0)
            {
                if(shelfOffStatus == 1)
                {
                    //filterList.Add(Filter.Eq(x => x.ShelfOff,false));
                    filterList.Add(Filter.Where(x => x.ShelfOff is DBNull || !x.ShelfOff));
                }
                else if (shelfOffStatus == 2)
                {
                    filterList.Add(Filter.Eq(x => x.ShelfOff, true));
                }
            }
            if(opStatus > 0)
            {
                filterList.Add(Filter.Eq(x => x.OpStatus, ChangeOpStatus(opStatus)));
            }

            if (serviceId.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ServiceId, serviceId.Value));
            }

            //AI标签模糊查询
            if (!string.IsNullOrEmpty(aiTagKeyword))
            {
                var kw = aiTagKeyword.ToLower();
                filterList.Add(Filter.Where(t => t.AiTagList != null && t.AiTagList.Any(a => a.ToLower().Contains(kw))));
            }
            //AI标签状态筛选
            if (aiTagStatus.HasValue)
            {
                if (aiTagStatus.Value == (int)AiTagStatus.None)
                {
                    // 历史商户可能未保存状态字段，读取时默认为无标签，但直接匹配 0 会漏查。
                    // 同时要求标签为空，且不能把删除全部标签后仍未更新的商户算作无标签。
                    var noTagStatus = Filter.Eq(x => x.AiTagStatus, AiTagStatus.None)
                        | Filter.Exists(x => x.AiTagStatus, false);
                    var emptyTags = Filter.Eq(x => x.AiTagList, (List<string>)null)
                        | Filter.Size(x => x.AiTagList, 0);
                    filterList.Add(noTagStatus & emptyTags);
                }
                else
                {
                    filterList.Add(Filter.Eq(x => x.AiTagStatus, (AiTagStatus)aiTagStatus.Value));
                }
            }

            //新增，给大悦城做的定制
            filterList.Add(Filter.Ne(x => x.IsShowMP, false));

            var filter = Filter.And(filterList);
            return filter;
        }

        private OperatingStatus ChangeOpStatus(int opStatus)
        {
            OperatingStatus operatingStatus = OperatingStatus.Open;
            try
            {
                operatingStatus = (OperatingStatus)opStatus;
            }
            catch
            {

            }
            return operatingStatus;
        }

        /// <summary>
        /// 根据名称获取商家列表(限制数据条数)
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<Shop>> GetShopListAsync(long mallId, string name = "")
        {
            var fieldlist = new List<FilterDefinition<Shop>>
            {
                Filter.Eq(x => x.MallID, mallId),
                Filter.Eq(x => x.Status, Status.Normal)
            };
            if (!string.IsNullOrEmpty(name))
            {
                fieldlist.Add(Filter.Or(Filter.Where(x => x.Name.Contains(name)), Filter.Where(x => x.PinYin.Contains(name)), Filter.Where(x => x.SearchNum.Contains(name))));
            }
            var filter = Filter.And(fieldlist);
            var list = await GetListAsync(filter);
            return list;
        }

        /// <summary>
        /// 所有餐饮商户
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<Shop>> GetCateringShopListAsync(long mallId)
        {
            var list = await GetListAsync(Filter.Where(m => m.MallID == mallId));
            return list;
        }
        /// <summary>
        /// 更新商户信息
        /// </summary>
        /// <param name="shopID"></param>
        /// <param name="shop"></param>
        /// <param name="Desc"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 2, ConnName = "MongoDB_SP_Mall", DBName = "SP_Mall", EntityName = "Mc.Mall.Entity.Shop", IDFieldType = IDFieldType.Long)]
        public async Task UpdateShop(long shopID, Shop shop, long UpdatorID, string Updator, string Desc, bool isMallMap)
        {
            var update = Update.Set(x => x.Name, shop.Name)
                               .Set(x => x.SecondaryName, shop.SecondaryName)
                               .Set(x => x.PinYin, shop.PinYin)
                               .Set(x => x.ShopCode, shop.ShopCode)
                               .Set(x => x.MainID, shop.MainID)
                               .Set(x => x.SearchNum, shop.SearchNum)
                               .Set(x => x.Address, shop.Address)
                               .Set(x => x.Desc, Desc)
                               .Set(x => x.CommercialTypeID, shop.CommercialTypeID)
                               .Set(x => x.CommercialTypeName, shop.CommercialTypeName)
                               .Set(x => x.SubCommercialTypeID, shop.SubCommercialTypeID)
                               .Set(x => x.SubCommercialTypeName, shop.SubCommercialTypeName)
                               .Set(x => x.ShopType, shop.ShopType)
                               .Set(x => x.ShopMode, shop.ShopMode)
                               .Set(x => x.ShopLeaseType, shop.ShopLeaseType)
                               .Set(x => x.OpStatus, shop.OpStatus)
                               .Set(x => x.Logo, shop.Logo)
                               .Set(x => x.Photo, shop.Photo)
                               .Set(x=>x.Photos,shop.Photos)
                               .Set(x=>x.IsSupportCarousel,shop.IsSupportCarousel)
                               .Set(x => x.CarouselFrequency, shop.CarouselFrequency)
                               .Set(x => x.TelphoneList, shop.TelphoneList)
                               .Set(x => x.PraiseSum, shop.PraiseSum)
                               .Set(x => x.PromotionEndTime, shop.PromotionEndTime)
                               .Set(x => x.PromotionInfo, shop.PromotionInfo)
                               .Set(x => x.PerCost, shop.PerCost)
                               .Set(x => x.Rank, shop.Rank)
                               .Set(x => x.TagList, shop.TagList)
                               .Set(x => x.Corner, shop.Corner)
                               .Set(x => x.ConerColor, shop.ConerColor)
                               .Set(x => x.BlockID, shop.BlockID)
                               .Set(x => x.BlockName, shop.BlockName)
                               .Set(x => x.Area, shop.Area)
                               .Set(x => x.UpdatorID, UpdatorID)
                               .Set(x => x.Updator, Updator)
                               .Set(x => x.BusinessHours, shop.BusinessHours)
                               .Set(x => x.UpdateTime, shop.UpdateTime)
                               .Set(x => x.ServiceId, shop.ServiceId)
                               .Set(x => x.ServiceAreaCode, shop.ServiceAreaCode)
                               .Set(x => x.ServiceAreaName, shop.ServiceAreaName)
                               .Set(x => x.AiAssistantConfig, shop.AiAssistantConfig)
                               .Set(x => x.AiTagList, shop.AiTagList)
                               .Set(x => x.AiTagStatus, shop.AiTagStatus);
            if (!isMallMap)
            {
                update = update.Set(x => x.ShopFloorList, shop.ShopFloorList);
            }
            //更新shop字段
            await UpdateOneAsync(t => t.ID == shopID, update);

        }

        /// <summary>
        /// 异步更新商户AI标签状态（用于AI生成/更新向量库等异步流程）
        /// </summary>
        /// <param name="shopID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task UpdateAiTagStatus(long shopID, AiTagStatus status)
        {
            var update = Update.Set(x => x.AiTagStatus, status);
            await UpdateOneAsync(t => t.ID == shopID, update);
        }

        /// <summary>
        /// 更新商户AI标签列表及状态
        /// </summary>
        /// <param name="shopID"></param>
        /// <param name="aiTagList"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task UpdateAiTagListAndStatus(long shopID, List<string> aiTagList, AiTagStatus status)
        {
            var update = Update.Set(x => x.AiTagList, aiTagList)
                                .Set(x => x.AiTagStatus, status);
            await UpdateOneAsync(t => t.ID == shopID, update);
        }


        /// <summary>同步前标记更新中；只标记仍与本次提交内容一致的商户，不覆盖新保存的标签状态。</summary>
        public Task<bool> TryStartAiTagUpdate(long shopID, long mallID, List<string> submittedTags,
            AiTagStatus submittedStatus)
        {
            return TryChangeAiTagUpdateStatus(shopID, mallID, submittedTags, submittedStatus, AiTagStatus.Updating);
        }

        /// <summary>仅在标签和状态均与预期一致时回写结果；期间保存的新标签保持未更新。</summary>
        public Task<bool> TryFinishAiTagUpdate(long shopID, long mallID, List<string> submittedTags,
            AiTagStatus submittedStatus, AiTagStatus resultStatus)
        {
            return TryChangeAiTagUpdateStatus(shopID, mallID, submittedTags, submittedStatus, resultStatus);
        }

        private async Task<bool> TryChangeAiTagUpdateStatus(long shopID, long mallID, List<string> submittedTags,
            AiTagStatus submittedStatus, AiTagStatus resultStatus)
        {
            // 历史数据中的缺失、null 和空数组都表示空标签，避免同步删除时匹配失败。
            var tagsFilter = submittedTags == null || submittedTags.Count == 0
                ? Filter.Eq(x => x.AiTagList, (List<string>)null) | Filter.Size(x => x.AiTagList, 0)
                : Filter.Eq(x => x.AiTagList, submittedTags);
            var filter = Filter.Eq(x => x.ID, shopID)
                & Filter.Eq(x => x.MallID, mallID)
                & Filter.Eq(x => x.AiTagStatus, submittedStatus)
                & tagsFilter;
            var result = await GetCollection().WithWriteConcern(WriteConcern.Acknowledged)
                .UpdateOneAsync(filter, Update.Set(x => x.AiTagStatus, resultStatus));
            return result.IsAcknowledged && result.MatchedCount == 1;
        }

        /// <summary>批量生成结束后按已校验的商户 ID 保存结果；生成失败时保留原有标签。</summary>
        public async Task<bool> TrySaveAiTagGenerationResult(long shopID, List<string> generatedTags)
        {
            var filter = Filter.Eq(x => x.ID, shopID);
            var update = generatedTags == null
                ? Update.Set(x => x.AiTagStatus, AiTagStatus.GenerateFailed)
                : Update.Set(x => x.AiTagList, generatedTags).Set(x => x.AiTagStatus, AiTagStatus.NotUpdated);
            var result = await GetCollection().WithWriteConcern(WriteConcern.Acknowledged).UpdateOneAsync(filter, update);
            return result.IsAcknowledged && result.MatchedCount == 1;
        }

        #region 通过IDList获取商户
        /// <summary>
        /// 通过ID获取商户
        /// </summary>
        /// <param name="IDList"></param>
        /// <returns></returns>
        public async Task<List<long>> GetByIDList(List<long> IDList, long mid)
        {
            var filter = Filter.In(nameof(Shop.ID), IDList) & Filter.Eq(nameof(Shop.MallID), mid) & Filter.Eq(nameof(Shop.Status), Mc.Mall.Enum.Status.Normal);
            var list = await base.GetListAsync(filter: filter);
            if (list != null && list.Count > 0)
            {
                return list.Select(o => o.ID).ToList();
            }
            else
            {
                return new List<long>();
            }
        }

        #endregion

        #region 获取商场下所有的非删除商户数据
        /// <summary>
        /// 获取商场下所有的非删除商户数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<Shop>> GetNotDelShopList(long mallID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Or(
                                       Filter.Eq(x => x.Status, Status.Normal),
                                       Filter.Eq(x => x.Status, Status.Freezed)
                                    )
                );
            var projection = Projection.Include(x => x.CommercialTypeID)
                                       .Include(x => x.SubCommercialTypeID);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 根据商户ID修改一级业态数据
        /// <summary>
        /// 根据商户ID修改一级业态数据
        /// </summary>
        /// <param name="shopID">商户ID</param>
        /// <param name="commercialTypeName">一级业态名称</param>
        /// <returns></returns>
        public async Task ModifyCommercialTypeName(long shopID, string commercialTypeName)
        {
            var filter = Filter.Eq(x => x.ID, shopID);
            var update = Update.Set(x => x.CommercialTypeName, commercialTypeName);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        /// <summary>
        /// 根据业态来修改商户业态数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="categoryCode"></param>
        /// <param name="categoryName"></param>
        /// <param name="isParentCategory"></param>
        /// <returns></returns>
        public async Task UpdateShopCategoryNames(long mallID, int categoryCode, string categoryName, bool isParentCategory)
        {
            var update = Builders<Shop>.Update;
            UpdateDefinition<Shop> shopUpdate;

            if (isParentCategory)
            {
                shopUpdate = update.Set(s => s.CommercialTypeName, categoryName);
            }
            else
            {
                shopUpdate = update.Set(s => s.SubCommercialTypeName, categoryName);
            }

            await UpdateManyAsync(
                s => s.MallID == mallID &&
                     ((isParentCategory && s.CommercialTypeID == categoryCode) ||
                      (!isParentCategory && s.SubCommercialTypeID == categoryCode)),
                shopUpdate
            );
        }
    }
}
