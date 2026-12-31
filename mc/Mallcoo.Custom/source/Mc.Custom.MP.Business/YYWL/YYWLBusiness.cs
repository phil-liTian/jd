using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.WeBank;
using Mc.Custom.Entity.YYWL;
using Mc.Custom.MP.Repository.YYWL;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.YYWL
{
    public class YYWLBusiness : BaseBusiness
    {
        private static ShopMappingForESalesDataSyncRepository shopMappingRepository => RepositoryContainer.Resolve<ShopMappingForESalesDataSyncRepository>();

       /// <summary>
       /// 查询商户映射
       /// </summary>
       /// <param name="mallid"></param>
       /// <param name="shopID"></param>
       /// <param name="storeCode"></param>
       /// <param name="pageIndex"></param>
       /// <param name="pageSize"></param>
       /// <returns></returns>
        public async Task<Tuple<List<ShopMappingForESalesDataSync>, long>> GetShopMappingList(long mallid, long? shopID, string storeCode, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Builders<ShopMappingForESalesDataSync>.Filter.Where(e => e.MallID == mallid && !e.IsDel);
            if (shopID.HasValue)
            {
                filter = Builders<ShopMappingForESalesDataSync>.Filter.And(filter, Builders<ShopMappingForESalesDataSync>.Filter.Where(x => x.ShopID == shopID));
            }
            if (!string.IsNullOrEmpty(storeCode))
            {
                filter = Builders<ShopMappingForESalesDataSync>.Filter.And(filter,
                    Builders<ShopMappingForESalesDataSync>.Filter.Where(x => x.StoreCode.Contains(storeCode)));
            }
            long count = await shopMappingRepository.CountAsync(filter);
            var result = await shopMappingRepository.GetListAsync(filter, sort: Builders<ShopMappingForESalesDataSync>.Sort.Descending(x => x.UpdateTime),
                limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<ShopMappingForESalesDataSync>, long>(result, count);
        }

        public async Task<List<ShopMappingForESalesDataSync>> GetShopMappingList(long mallid, long? shopID, string storeCode)
        {
            var filter = Builders<ShopMappingForESalesDataSync>.Filter.Where(e => e.MallID == mallid && !e.IsDel);
            if (shopID.HasValue)
            {
                filter = Builders<ShopMappingForESalesDataSync>.Filter.And(filter, Builders<ShopMappingForESalesDataSync>.Filter.Where(x => x.ShopID == shopID));
            }
            if (!string.IsNullOrEmpty(storeCode))
            {
                filter = Builders<ShopMappingForESalesDataSync>.Filter.And(filter,
                    Builders<ShopMappingForESalesDataSync>.Filter.Where(x => x.StoreCode.Contains(storeCode)));
            }
            return await shopMappingRepository.GetListAsync(filter, sort: Builders<ShopMappingForESalesDataSync>.Sort.Descending(x => x.UpdateTime));
        }

        public async Task<ShopMappingForESalesDataSync> GetEntity(long id)
        {
            return await shopMappingRepository.GetAsync(id);
        }

        public async Task UpdateShopMappingStatus(ShopMappingForESalesDataSync entity)
        {
            await shopMappingRepository.UpdateShopMappingAsync(entity.ID, entity);
        }

        public async Task<string> UpdateOrInsertShopMapping(ShopMappingForESalesDataSync entity)
        {
            entity = DefaultVal<ShopMappingForESalesDataSync>(entity);
            ShopMappingForESalesDataSync mapping = null;
            if (entity.ID > 0)
            {
                mapping = await shopMappingRepository.GetAsync(e => e.ID == entity.ID);
                if(mapping != null && await shopMappingRepository.ExistsAsync(e => e.ID != mapping.ID && e.ShopID == entity.ShopID))
                {
                    return $"商户{entity.ShopName}已被关联";
                }
            }
            else
                mapping = await shopMappingRepository.GetAsync(e => e.ShopID == entity.ShopID && !e.IsDel);
            if (mapping == null)
            {
                await shopMappingRepository.InsertAsync(entity);
            }
            else
            {
                entity.ID = mapping.ID;
                entity.CreateTime = mapping.CreateTime;
                entity.Creator = mapping.Creator;
                entity.CreatorID = mapping.CreatorID;
                await shopMappingRepository.UpdateShopMappingAsync(entity.ID, entity);
            }
            return "";
        }
    }
}
