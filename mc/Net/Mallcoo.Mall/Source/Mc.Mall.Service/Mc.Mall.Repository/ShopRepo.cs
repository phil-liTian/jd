using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    public class ShopRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.Shop, long>
    {
        /// <summary>
        /// 根据商场ID获取商家列表(限制数据条数)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<Shop>> GetShopList(long mallID, int? floorID, string keyword, int count, ShopType? shopType = null,int? blockID=null)
        {
            var filterlist = new List<FilterDefinition<Shop>>
            {
                Filter.Eq(x => x.MallID, mallID),
                Filter.Eq(x => x.Status, Status.Normal),
                Filter.Ne(x => x.ShelfOff, true)
            };
            if (floorID.HasValue)
            {
                //filterlist.Add(Filter.ElemMatch("ShopFloorList", (new FilterDefinitionBuilder<Shop>()).In("FloorID", new BsonArray(new List<int> { floorID.Value }))));
                filterlist.Add(Filter.ElemMatch(t => t.ShopFloorList, v => v.FloorID == floorID.Value));
            }
            if (string.IsNullOrWhiteSpace(keyword) == false)
            {
                keyword = keyword.ToLower();
                filterlist.Add(Filter.Or(Filter.Where(t => t.Name.ToLower().Contains(keyword)), Filter.Where(t => t.PinYin.ToLower().Contains(keyword))));
            }
            if (shopType.HasValue)
            {
                filterlist.Add(Filter.Where(t => t.ShopType == shopType));
            }
            if (blockID.HasValue)
            {
                filterlist.Add(Filter.Where(t => t.BlockID == blockID));
            }

            var sort = Sort.Descending(x => x.Rank).Ascending(x => x.PinYin);
            var filter = Filter.And(filterlist);
            var list = await GetListAsync(filter, limit: count,sort: sort);
            return list;
        }

        public Task UpdateShopFloor(long mallID, long shopID, List<ShopFloor> shopFloorList)
        {
            return UpdateOneAsync(t => t.ID == shopID && t.MallID == mallID, Update.Set(x => x.ShopFloorList, shopFloorList));
        }

        public Task UpdateShopStatus(long mallID, long shopID, Status status)
        {
            return UpdateOneAsync(t => t.ID == shopID && t.MallID == mallID, Update.Set(x => x.Status, status).Set(x => x.UpdateTime,DateTime.Now));
        }

        public async Task<string> UpdateShopDoorLoc(long mallID, long shopID, string mapAreaID, double innerLocationX, double innerLocationY)
        {
            string err = "";
            var shop = await GetAsync(t => t.ID == shopID && t.MallID == mallID);
            if (shop == null)
            {
                err = "找不到商户" + shopID.ToString();
                return err;
            }
            if (shop.ShopFloorList == null)
            {
                err = "找不到楼层" + shopID.ToString();
                return err;
            }
            var floor = shop.ShopFloorList.FirstOrDefault(t => t.MapAreaID == mapAreaID);
            if (floor == null)
            {
                err = "找不到楼层" + shopID.ToString() + "，" + mapAreaID;
                return err;
            }

            floor.InnerLocationX = innerLocationX;
            floor.InnerLocationY = innerLocationY;
            await UpdateOneAsync(t => t.ID == shopID, shop);
            return err;
        }

        #region 商户是否有优惠和团购变更

        /// <summary>
        /// 根据商户与优惠或团购的对应关系，来设置对应的商户有没有优惠和团购
        /// </summary>
        /// <param name="hasPromotion">是否拥有优惠</param>
        /// <param name="hasGroup">是否拥有团购</param>
        /// <param name="shopPList">所有可用优惠关系对应的ShopIDList</param>
        /// <param name="shopGList">所有可用团购关系对应的ShopIDList</param>
        /// <returns></returns>
        private async Task UpdatePGAHas(bool hasPromotion, bool hasGroup,bool hasActivity, List<long> shopPList = null, List<long> shopGList = null, List<long> shopIDAList = null)
        {
            List<FilterDefinition<Shop>> filterList = new List<FilterDefinition<Shop>>();
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));

            UpdateDefinition<Shop> update = null;

            #region 优惠
            if (shopPList != null)
            {
                if (hasPromotion)
                {
                    filterList.Add(Filter.Where(x => shopPList.Contains(x.ID)));
                }
                else
                {
                    filterList.Add(Filter.Where(x => !shopPList.Contains(x.ID)));
                }
                update = Update.Set(x => x.HasPromotion, hasPromotion);
            }
            #endregion
            #region 活动
            else if (shopIDAList != null)
            {
                if (hasActivity)
                {
                    filterList.Add(Filter.Where(x => shopIDAList.Contains(x.ID)));
                }
                else
                {
                    filterList.Add(Filter.Where(x => !shopIDAList.Contains(x.ID)));
                }
                update = Update.Set(x => x.HasActivity, hasActivity);
            }
            #endregion
            #region 团购
            else if (shopGList != null)
            {
                if (hasGroup)
                {
                    filterList.Add(Filter.Where(x => shopGList.Contains(x.ID)));
                }
                else
                {
                    filterList.Add(Filter.Where(x => !shopGList.Contains(x.ID)));
                }
                update = Update.Set(x => x.HasGroupon, hasGroup);
            }
            #endregion
            if (update != null)
            {
                var filter = Filter.And(filterList);
                await UpdateManyAsync(filter, update);
            }
        }

        /// <summary>
        /// 调整商户是否有优惠
        /// </summary>
        /// <param name="shopPList">商户ID集合</param>
        /// <returns></returns>
        public async Task UpdatePHas(List<long> shopPList)
        {
            //将所有没有对应关系的商户的是否有优惠调整为false
            await UpdatePGAHas(false, false, false, shopPList);
            //将所有有对应关系的商户的是否有优惠调整为true
            await UpdatePGAHas(true, true, true, shopPList);
        }

        /// <summary>
        /// 调整商户是否有团购
        /// </summary>
        /// <param name="shopGList">商户ID集合</param>
        /// <returns></returns>
        public async Task UpdateGHas(List<long> shopGList)
        {
            //将所有没有对应关系的商户的是否有团购调整为false
            await UpdatePGAHas(false, false, false, null, shopGList);
            //将所有没有对应关系的商户的是否有团购调整为true
            await UpdatePGAHas(true, true, true, null, shopGList);
        }

        /// <summary>
        /// 调整商户是否有活动
        /// </summary>
        /// <param name="shopAList"></param>
        /// <returns></returns>
        public async Task UpdateShopHasActivity(List<long> shopIDAList)
        {
            //将所有没有对应关系的商户的"是否有活动"调整为false
            await UpdatePGAHas(false, false, false, null, null, shopIDAList);
            //将所有没有对应关系的商户的"是否有活动"调整为true
            await UpdatePGAHas(true, true, true, null, null, shopIDAList);
        }

        #endregion


        /// <summary>
        /// 获取商户列表(支持分页)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="key">商户名称、别名、拼音、二级业态</param>
        /// <param name="floorID">楼层</param>
        /// <param name="commercialTypeID">业态</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Shop>> GetList(long mallID, string key = null, int ?floorID = null,int ? blockID = null, long? commercialTypeID = 0, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, key:key, floorID: floorID, commercialTypeID:commercialTypeID, blockID: blockID);

            var sort = Sort.Descending(x => x.Rank).Ascending(x => x.PinYin);

            var list = await GetListAsync(filter, sort:sort, limit:pageSize, skip:(pageIndex - 1) * pageSize);

            return list;
        }

        public FilterDefinition<Shop> GetFilter(long mallID, string key = null, int? blockID = null, int? floorID = null, long? commercialTypeID = 0, int? orderDirect = 1, long? subCommercialTypeID = 0, List<long> SubCommercialTypeIDList = null, ShopMode? shopMode = ShopMode.RealityShop)
        {
            List<FilterDefinition<Shop>> filterList = new List<FilterDefinition<Shop>>();
            filterList.Add(Filter.Eq(nameof(Shop.MallID), mallID));
            filterList.Add(Filter.Eq(nameof(Shop.Status), Status.Normal));
            filterList.Add(Filter.Ne(nameof(Shop.ShelfOff), true));
            if (!string.IsNullOrWhiteSpace(key))
            {
                filterList.Add(Filter.And(Filter.Or(
                    Filter.Where(t => t.Name.ToLower().Contains(key.ToLower())),
                    Filter.Where(t => t.SecondaryName.ToLower().Contains(key.ToLower())),
                    Filter.Where(t => t.PinYin.ToLower().Contains(key.ToLower())),
                    Filter.Where(t => t.SubCommercialTypeName.ToLower().Contains(key.ToLower())),
                    Filter.Where(t => t.TagList.Any(x => x.ToLower().Contains(key.ToLower())))
                    )));
            }
            if (blockID.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.BlockID, blockID.Value));
            }
            if (floorID.HasValue)
            {
                filterList.Add(Filter.ElemMatch(t => t.ShopFloorList, v => v.FloorID == floorID.Value));
            }
            if (commercialTypeID.HasValue && commercialTypeID.Value != 0)
            {
                filterList.Add(Filter.Eq(nameof(Shop.CommercialTypeID), commercialTypeID.Value));
            }
            if (subCommercialTypeID.HasValue && subCommercialTypeID.Value != 0)
            {
                filterList.Add(Filter.Eq(nameof(Shop.SubCommercialTypeID), subCommercialTypeID.Value));
            }
            if (SubCommercialTypeIDList != null && SubCommercialTypeIDList.Count > 0)
            {
                filterList.Add(Filter.In(nameof(Shop.SubCommercialTypeID), SubCommercialTypeIDList));
            }
            if (shopMode.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(Shop.ShopMode), shopMode));
            }

            var filter = Filter.And(filterList);
            return filter;
        }


        #region 修改商家信息【商户名称、商户自定义编号、营业面积】
        /// <summary>
        /// 修改商家信息【商户名称、商户自定义编号、营业面积】
        /// </summary>
        /// <param name="id">商户ID</param>
        /// <param name="area">面积</param>
        /// <param name="name">商户名称</param>
        /// <param name="shopCode">商户Code</param>
        /// <returns></returns>
        public async Task<bool> ModifyShopFieldSync(long id,double area,string name,string shopCode,long updatorID,string updator)
        {
            var filter = Filter.Eq(nameof(Shop.ID), id) & Filter.Eq(nameof(Shop.Status), Status.Normal);
            var update = Update.Set(nameof(Shop.UpdateTime), DateTime.Now);
            if (area > 0)
            {
                update = update.Set(nameof(Shop.Area), area);
            }
            if (!string.IsNullOrEmpty(name))
            {
                update = update.Set(nameof(Shop.Name), name);
            }
            if (!string.IsNullOrEmpty(shopCode))
            {
                update = update.Set(nameof(Shop.ShopCode), shopCode);
            }
            update = update.Set(nameof(Shop.Updator), updator);
            update = update.Set(nameof(Shop.UpdatorID), updatorID);
            update = update.Set(nameof(Shop.UpdateTime), DateTime.Now);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (findEn != null)
                return true;
            else
                return false;
        }
        #endregion

        /// <summary>
        /// 获取商户列表(后台分页)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ShopType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<Shop>, long>> GetListWithTotal(long mallID, ShopType? ShopType ,string keyword = "", int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(nameof(Shop.MallID), mallID));

            if (ShopType.HasValue) 
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Shop.ShopType), ShopType));
            }
            
            if (!string.IsNullOrEmpty(keyword))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Name.ToLower().Contains(keyword.ToLower())));
            }

            //排序
            SortDefinition<Shop> sort = null;
            sort = Sort.Descending(x => x.Rank).Ascending(x => x.PinYin);

            long count = 0;
            try
            {
                count = await CountAsync(filter);
            }
            catch (Exception e)
            {
            }
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            var list = await GetListAsync(filter, sort: sort, limit: limit, skip: skip);

            return new Tuple<List<Shop>, long>(list, count);
        }

    }
}
