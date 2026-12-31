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
    public class MallGiftConfigRepo : GiftBaseRepository_Mongo<MallGiftConfig, long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public MallGiftConfigRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        /// <summary>
        /// 礼品基础配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallGiftConfig> GetMallGiftConfig(long mallID)
        {
            var filter = Filter.Where(c => c.MallID == mallID);
            return await GetAsync(filter,readPreference:ReadPreference.Primary);
        }

        /// <summary>
        /// 添加配置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task AddMallGiftConfig(MallGiftConfig model)
        {
            await InsertAsync(model);
        }

        /// <summary>
        /// 修改配置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <summary>
        /// 编辑礼品
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task EditMallGiftConfig(long id,MallGiftConfig model)
        {
            await UpdateOneAsync(Filter.Where(e => e.ID == model.ID), model);
        }
    }
}
