using Mallcoo.BzLog.AOP;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Repository
{
    public class MallGiftConfigRepo : GiftBaseRepository_Mongo<MallGiftConfig, long>
    {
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
        [BzLogAdviceAsync(
           BzType = 6,
           ConnName = "MongoDB_SP_Mall",
           DBName = "SP_Gift",
           EntityName = "Mc.Gift.Entity.MallGiftConfig")]
        public async Task EditMallGiftConfig(long id,MallGiftConfig model)
        {
            await UpdateOneAsync(Filter.Where(e => e.ID == model.ID), model);
        }
    }
}
