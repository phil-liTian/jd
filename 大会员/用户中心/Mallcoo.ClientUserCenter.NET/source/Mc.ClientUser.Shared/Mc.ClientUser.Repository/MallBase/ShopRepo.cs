
using Mc.ClientUser.Entity;
using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using MongoDB.Driver;
using Mc.Mall.Enum;


namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 商户
    /// </summary>
    public class ShopRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.Shop, long>
    {
        /// <summary>
        /// 通过商户的id获取当前商场的id
        /// </summary>
        /// <param name="id">商户id</param>
        /// <returns></returns>
        public long GetMallIDByShopID(long id)
        {
            long mallID = 0;
            var shop = GetAsync(x => x.ID == id);
            if (shop != null)
            {
                mallID = shop.Result.MallID;
            }
            return mallID;
        }

        /// <summary>
        /// 根据名称获取商家列表(限制数据条数)
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="city"></param>
        /// <param name="limit"></param>
        /// <param name="isNormal"></param>
        /// <returns></returns>
        public async Task<List<Shop>> GetShopList(long? mallId, string name)
        {
            List<FilterDefinition<Shop>> fieldlist = new List<FilterDefinition<Shop>>();
            if (mallId.HasValue)
            {
                fieldlist.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }
            if (!string.IsNullOrEmpty(name))
            {

                fieldlist.Add(Filter.Or(Filter.Where(x => x.Name.ToLower().Contains(name.ToLower())), Filter.Where(x => x.PinYin.ToLower().Contains(name.ToLower())), Filter.Where(x => x.SecondaryName.ToLower().Contains(name.ToLower())), Filter.Where(x => x.SearchNum.ToLower().Contains(name.ToLower()))));
            }
            fieldlist.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(fieldlist);
            var list = await GetListAsync(filter);
            return list;
        }
        public async Task<List<Shop>> GetShopListForDropDown(long? mallId, string name)
        {
            List<FilterDefinition<Shop>> fieldlist = new List<FilterDefinition<Shop>>();
            if (mallId.HasValue)
            {
                fieldlist.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }
            if (!string.IsNullOrEmpty(name))
            {

                fieldlist.Add(Filter.Or(Filter.Where(x => x.Name.ToLower().Contains(name.ToLower())), Filter.Where(x => x.PinYin.ToLower().Contains(name.ToLower())), Filter.Where(x => x.SecondaryName.ToLower().Contains(name.ToLower())), Filter.Where(x => x.SearchNum.ToLower().Contains(name.ToLower()))));
            }
            fieldlist.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(fieldlist);
            var projection = Projection.Include(t => t.MallID).Include(t => t.ID).Include(t => t.Name).Include(t => t.Logo);
            var list = await GetListAsync(filter, projection);
            return list;
        }

        /// <summary>
        /// 根据名称获取商家列表(限制数据条数&&根据不同条件不同权重查询)
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopIDStr"></param>
        /// <param name="shopCode"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<List<Shop>> GetShopListByCondition(long mallId, string shopIDStr, string shopCode, string name)
        {
            List<FilterDefinition<Shop>> fieldlist = new List<FilterDefinition<Shop>>();
            long shopID;
            Mc.Mall.Entity.Shop shopEntity = null;
            List<Mc.Mall.Entity.Shop> shopList = null;
            if (long.TryParse(shopIDStr, out shopID))
            {
                shopEntity = await GetAsync(s => s.MallID == mallId && s.ID == shopID && s.Status == Mall.Enum.Status.Normal);
            }
            if (shopEntity == null&&!string.IsNullOrWhiteSpace(shopCode))
            {
                shopEntity = await GetAsync(s => s.MallID == mallId && s.ShopCode == shopCode && s.Status == Mall.Enum.Status.Normal);
            }

            if (shopEntity != null)
            {
                shopList = new List<Shop>() { shopEntity };
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(name))
                {
                    shopList = await GetShopList(mallId, name);
                }
            }

            return shopList;
        }

        public async Task<List<Shop>> GetListByIds(IEnumerable<long> ids)
        {
            var list = await GetListAsync(x => ids.Contains(x.ID));
            return list.ToList();
        }

        public async Task<List<Shop>> GetListByIds(long mallID, IEnumerable<long> shopIDList)
        {
            var list = await GetListAsync(x =>x.MallID==mallID&& shopIDList.Contains(x.ID));
            return list.ToList();
        }

        /// <summary>
        /// 根据名称获取商户列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="shopIDList">需要排除的商户集合</param>
        /// <returns></returns>
        public async Task<List<Shop>> GetShopListBySampleVerify(long? mallId, string name, List<long> shopIDList)
        {
            List<FilterDefinition<Shop>> fieldlist = new List<FilterDefinition<Shop>>();
            if (mallId.HasValue)
            {
                fieldlist.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }
            if (!string.IsNullOrEmpty(name))
            {

                fieldlist.Add(Filter.Or(Filter.Where(x => x.Name.ToLower().Contains(name.ToLower())), Filter.Where(x => x.PinYin.ToLower().Contains(name.ToLower())), Filter.Where(x => x.SecondaryName.ToLower().Contains(name.ToLower())), Filter.Where(x => x.SearchNum.ToLower().Contains(name.ToLower()))));
            }
            if (shopIDList?.Count > 0)
            {
                fieldlist.Add(Filter.Where(x =>!shopIDList.Contains(x.ID)));
            }
            fieldlist.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(fieldlist);
            var list = await GetListAsync(filter);
            return list;
        }
    }
}
