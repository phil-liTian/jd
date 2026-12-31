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
    public class MallShopRelationRepo : GiftBaseRepository_Mongo<MallShopRelation, string>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public MallShopRelationRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        public async Task<List<MallShopRelation>> getList(int pageIndex, int pageSize)
        {
            try
            {
                return await GetListAsync(Filter.Empty,sort:Sort.Ascending(x=>x.UpdateTime), limit: pageSize, skip: 0);
            }
            catch (Exception ex)
            {

                return new List<MallShopRelation>();
            }
         
        }
    }
}
