using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.BaseRepository
{
    /// <summary>
    /// 接口配置
    /// </summary>
    public class InterfaceConfigRepo : BaseRepository<InterfaceConfig, string>
    {
        public InterfaceConfigRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 获取配置信息
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public async Task<InterfaceConfig> GetConfig(long mid, bool queryStatus = true, long pid = 0)
        {
            //默认取相同车场ID的配置，如果没有，则取全局配置 edit by wulefu 20200821
            InterfaceConfig config = await GetAsync(c => c.MallID == mid && c.PID == pid);
            if (config == null)
            {
                config = await GetAsync(c => c.MallID == mid && c.PID == 0);
            }

            //if ((config.MappingMallID != 0) && (config.MappingMallID != mid))
            //    config = await GetAsync(c => c.MallID == config.MappingMallID);

            return config;
        }

        public async Task UpdateAsync(string id, Mc.Park.Entity.InterfaceConfig entity, MongoDB.Bson.BsonDocument entityold, bool isUpset = false)
        {
            await base.UpdateAsync(x => x.ID == id, entity, entityold);
        }

        //[BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.InterfaceConfig", IDFieldType = Mallcoo.BzLog.Enum.IDFieldType.String)]
        public async Task UpdateStatusAsync(string id, int index, string updator)
        {
            await base.FindOneAndUpdateAsync(x => x.ID == id, x => x.Set(m => m.MethodConfigs[index].Status, Status.Normal)
             .Set(m => m.UpdateTime, DateTime.Now)
             .Set(m => m.Updator, updator));
        }
    }
}
