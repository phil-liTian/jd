using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.BaseRepository.Mongo;
using Mc.AppStore.Entity;
using MongoDB.Repository;

namespace Mc.AppStore.MP.Repository
{
    public class BasicConfigRepository : AppStoreBaseRepository_Mongo<BasicConfig, string>
    {
        /// <summary>
        /// 添加基础配置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task Add(BasicConfig model)
        {
            await base.InsertAsync(model);
        }

        /// <summary>
        /// 更新基础配置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task Update(BasicConfig model)
        {
            await base.UpdateOneAsync(e=>e.ID == model.ID,model);
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<BasicConfig> Get(string id)
        {
            return await base.GetAsync(e => e.ID == id);
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <returns></returns>
        public async Task<List<BasicConfig>> GetList()
        {
            return await base.GetListAsync();
        }
    }
}
