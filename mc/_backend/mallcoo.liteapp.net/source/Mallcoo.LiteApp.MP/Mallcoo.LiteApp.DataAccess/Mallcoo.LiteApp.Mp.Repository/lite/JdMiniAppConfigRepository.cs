using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity.MiniApp.jd;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Mp.Repository.lite
{
    [DependencyIoc(typeof(JdMiniAppConfigRepository))]
    public  class JdMiniAppConfigRepository : LiteAppBaseRepository_Mongo<JdMiniAppConfig, long>
    {
        /// <summary>
        /// 查询小程序配置列表
        /// </summary>
        /// <param name="pageCount"></param>
        /// <param name="PageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<JdMiniAppConfig>, long>> GetPageList(int pageIndex, int PageSize, long mallid)
        {
            var filter = Filter.Eq(nameof(JdMiniAppConfig.Status), Status.Normal);

            if (mallid > 0)
            {
                filter = filter & Filter.Eq(nameof(JdMiniAppConfig.MallID), mallid);
            }

            var skip = (pageIndex - 1) * PageSize;
            var limit = PageSize;
            var sort = Sort.Descending(nameof(JdMiniAppConfig.ID));
            var list = await this.GetListAsync(filter, null, sort, limit, skip);
            long totalCount = await this.CountAsync(filter);
            return new Tuple<List<JdMiniAppConfig>, long>(list, totalCount);
        }

        /// <summary>
        /// 删除小程序配置
        /// </summary>
        /// <param name="ConfigId"></param>
        /// <returns></returns>
        public async Task DeleteOne(long ConfigId)
        {
            var filter = Filter.Eq(nameof(JdMiniAppConfig.ID), ConfigId);
            var update = Update.Set(nameof(JdMiniAppConfig.Status), Status.Deleted);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 更新元素
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task updateOne(JdMiniAppConfig config)
        {
            var filter = Filter.Eq(nameof(JdMiniAppConfig.ID), config.ID);
            var update = Update.Set(nameof(JdMiniAppConfig.AppID), config.AppID)
                .Set(nameof(JdMiniAppConfig.AppSecrect), config.AppSecrect)
                .Set(nameof(JdMiniAppConfig.MallID), config.MallID)
                .Set(nameof(JdMiniAppConfig.Updator), config.Updator)
                .Set(nameof(JdMiniAppConfig.UpdatorID), config.UpdatorID)
                .Set(nameof(JdMiniAppConfig.UpdateTime), config.UpdateTime);
            await this.UpdateOneAsync(filter, update);
        }

        //public async Task UpdateIsCanGetToken(long id, bool isOpenGetToken)
        //{
        //    var filter = Filter.Eq(nameof(JdMiniAppConfig.ID), id);
        //    var update = Update.Set(nameof(JdMiniAppConfig.IsOpenGetToken), isOpenGetToken)
        //        .Set(nameof(JdMiniAppConfig.UpdateTime), DateTime.Now);
        //    await this.UpdateOneAsync(filter, update);
        //}
    }
}
