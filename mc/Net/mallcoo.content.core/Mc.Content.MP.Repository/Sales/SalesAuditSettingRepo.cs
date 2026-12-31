using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.Sales;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository.Sales
{
    /// <summary>
    /// 审核配置开关
    /// </summary>
    public class SalesAuditSettingRepo : ContentBaseRepository_Mongo<SalesAuditSetting, long>
    {
        /// <summary>
        /// 根据商场ID查询审核配置数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<SalesAuditSetting> getByMallID (long mallID)
        {
            var filter = Filter.Eq(x => x.MallID , mallID);
            return await base.GetAsync(filter);
        }

        public async Task<SalesAuditSetting> getNewByMallID(long mallID)
        {
            var filter = Filter.Eq(x => x.MallID, mallID);
            return await base.GetAsync(filter,readPreference:MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }

        public async Task<SalesAuditSetting> updateAuditSettingConfig(long mallID,bool isOpen,long userID,string userName)
        {
            var filter = Filter.Eq(x => x.MallID, mallID);
            var update = Update.Set(x => x.IsOpenAuditGroup, isOpen)
                               .Set(x => x.UpdatorID,userID)
                               .Set(x => x.Updator,userName)
                               .Set(x => x.UpdateTime,DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter, update);
        }


    }
}
