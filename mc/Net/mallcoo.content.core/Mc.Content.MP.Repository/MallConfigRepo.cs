using Mallcoo.BzLog.AOP;
using Mc.Content.BaseRepository.Mongo;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository
{
    public class SPMallConfigRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.MallConfig, long>
    {
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <returns></returns>
        public async Task<Mc.Mall.Entity.MallConfig> GetAsync(long mallID)
        {
            var result = await base.GetAsync(x => x.MallID == mallID);

            return result;
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 1, ConnName = "MongoDB_SP_Mall", DBName = "SP_Mall", EntityName = "Mc.Mall.Entity.MallConfig", IDFieldName = "MallID")]
        public async Task<bool> UpdateAsync(long mallID, bool isOpenAdsMask, long UpdatorID=0, string Updator="")
        {
            await base.UpdateOneAsync(x => x.MallID == mallID, Update.Set(x => x.IsOpenAdsMask, isOpenAdsMask) 
                                                                     .Set(x => x.UpdatorID, UpdatorID)
                                                                     .Set(x => x.Updator, Updator)
                                                                     .Set(x => x.UpdateTime, DateTime.Now));
            return true;
        }

        [BzLogAdviceAsync(BzType = 1, ConnName = "MongoDB_SP_Mall", DBName = "SP_Mall", EntityName = "Mc.Mall.Entity.MallConfig", IDFieldName = "MallID")]
        public async Task<bool> UpdateAsyncFloat(long mallID, bool isOpenAdsFloat,long UpdatorID,string Updator)
        {
            await base.UpdateOneAsync(x => x.MallID == mallID, Update.Set(x => x.IsOpenAdsFloat, isOpenAdsFloat)
                                                                     .Set(x => x.UpdatorID, UpdatorID)
                                                                     .Set(x => x.Updator, Updator)
                                                                     .Set(x => x.UpdateTime, DateTime.Now));
            return true;
        }

        /// <summary>
        /// 销售数据相关配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="isSaleDataNeedApprove"></param>
        /// <param name="isSaleDataNeedPhoto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsyncSales(long mallID, bool isSaleDataNeedApprove, bool isSaleDataNeedPhoto,bool isSalesShopGroup,bool isBusinessHours)
        {
            var update = Builders<MallConfig>.Update
                .Set(x => x.IsSaleDataNeedApprove, isSaleDataNeedApprove)
                .Set(x => x.IsSaleDataNeedPhoto, isSaleDataNeedPhoto)
                .Set(x => x.IsSalesShopGroup, isSalesShopGroup)
                .Set(x => x.IsBusinessHours, isBusinessHours);

            await base.UpdateOneAsync(x => x.MallID == mallID, update);

            return true;
        }
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <returns></returns>
        public async Task<MallConfig> GetConfigAsync(long mallID)
        {
            var result = await base.GetAsync(x => x.MallID == mallID, includeFieldExp: x => new { x.ID, x.IsOpenAdsMask, x.IsOpenAdsFloat });

            return result;
        }

        public async Task<MallConfig> GetByMallId(long mallId)
        {
            var d = await GetAsync(x => x.MallID == mallId);
            return d;
        }

    }
}
