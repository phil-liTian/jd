using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Repository
{
    public class ShopGiftRelationRepo : GiftBaseRepository_Mongo<ShopGiftRelation, string>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public ShopGiftRelationRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        /// <summary>
        /// 获取所有可用的优惠与商户对应关系
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopGiftRelation>> GetSGList()
        {
            List<FilterDefinition<ShopGiftRelation>> filterList = new List<FilterDefinition<ShopGiftRelation>>();
            var filter = Filter.And(filterList);

            var projection = Projection.Include(x => x.MallID).Include(x => x.GiftID).Include(x => x.ShopID);

            var result = await GetListAsync(filter, projection);
            return result;
        }

        /// <summary>
        /// 获取所有可用的优惠与商户对应关系
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopGiftRelation>> GetSGList(long mallId, long shopId)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.ShopID == shopId);

            var projection = Projection.Include(x => x.MallID).Include(x => x.GiftID).Include(x => x.ShopID);

            var result = await GetListAsync(filter, projection);
            return result;
        }
    }
}
