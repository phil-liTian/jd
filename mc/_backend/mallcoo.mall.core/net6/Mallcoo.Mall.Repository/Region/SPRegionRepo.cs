using Mallcoo.Mall.BaseRepository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Mall.Repository
{
    /// <summary>
    /// 标准版
    /// </summary>
    public class SPRegionRepo: MallSPBaseRepository_Mongo<Region, long>
    {
        public async Task<List<Region>> GetRegionList()
        {
            return await base.GetListAsync();
        }

        public async Task Modify_All_Status_Verson()
        {
            var filter = Filter.Gt(nameof(Region.ID), 0);
            var update = Update.Set(nameof(Region.Status), 1).Set(nameof(Region.Verson), 1);
            await base.UpdateManyAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 删除数据【状态更新】
        /// </summary>
        /// <param name="idList"></param>
        /// <param name="verson"></param>
        /// <returns></returns>
        public async Task Modify_Status_ByIDList(List<long> idList, int verson)
        {
            var filter = Filter.In(nameof(Region.ID), idList);
            var update = Update.Set(nameof(Region.Status), -1)
                               .Set(nameof(Region.Verson), verson)
                               .Set(nameof(Region.UpdatorID), 1)
                               .Set(nameof(Region.Updator), "定时任务")
                               .Set(nameof(Region.UpdateTime), DateTime.Now);
            await base.UpdateManyAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 修改名称
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="verson"></param>
        /// <returns></returns>
        public async Task ModifyName(long id, string name,int verson)
        {
            var filter = Filter.Eq(nameof(Region.ID), id);
            var update = Update.Set(nameof(Region.Name), name)
                               .Set(nameof(Region.Verson), verson)
                               .Set(nameof(Region.UpdatorID), 1)
                               .Set(nameof(Region.Updator), "定时任务")
                               .Set(nameof(Region.UpdateTime), DateTime.Now);
            var res =  await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 更新版本号及名称
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="verson"></param>
        /// <returns></returns>
        public async Task Modify_RegionVersion_ByID(long id, string name, int status, int verson)
        {
            var filter = Filter.Eq(nameof(Region.ID), id);
            var update = Update.Set(nameof(Region.Name), name)
                               .Set(nameof(Region.Status), status)
                               .Set(nameof(Region.Verson), verson)
                               .Set(nameof(Region.UpdatorID), 1)
                               .Set(nameof(Region.Updator), "定时任务")
                               .Set(nameof(Region.UpdateTime), DateTime.Now);
            await base.UpdateOneAsync(filter: filter, update: update);
        }

        public async Task UpdateStatus(long id, int status)
        {
            var filter = Filter.Eq(nameof(Region.ID), id);
            var update = Update.Set(nameof(Region.Status), 1)
                               .Set(nameof(Region.UpdatorID), 1)
                               .Set(nameof(Region.Updator), "定时任务")
                               .Set(nameof(Region.UpdateTime), DateTime.Now);
            var res = await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

    }
}
