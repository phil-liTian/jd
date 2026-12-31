using Mc.CardVoucher.Entity.Basic;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Repository.Basic
{
    /// <summary>
    /// 开关配置表仓储
    /// </summary>
    public class SwitchConfigRepository : CardVoucherBaseRepositoryAsync_Mongo<SwitchConfig, long>
    {
        /// <summary>
        /// 添加一条数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(SwitchConfig entity)
        {
            await InsertAsync(entity);
        }

        /// <summary>
        /// 修改一条指定的开关数据
        /// </summary>
        /// <param name="typeName"></param>
        /// <param name="switchState"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        public async Task UpdateByName(string typeName, string switchState, string desc)
        {
            var filter = Filter.Where(x => x.TypeName == typeName);
            var update = Update.Set(x => x.SwitchState, switchState).Set(x => x.UpdateTime, DateTime.Now);
            if (!string.IsNullOrWhiteSpace(desc))
            {
                update = update.Set(x => x.Desc, desc);
            }
            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 获取一条指定的开关配置
        /// </summary>
        /// <param name="typeName"></param>
        /// <returns></returns>
        public async Task<SwitchConfig> GetByName(string typeName)
        {
            var filter = Filter.Where(x => x.TypeName == typeName);
            return await GetAsync(filter);
        }

    }
}
