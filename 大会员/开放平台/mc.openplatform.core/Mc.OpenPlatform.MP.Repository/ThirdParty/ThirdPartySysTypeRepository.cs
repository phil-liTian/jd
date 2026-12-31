using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.ThirdParty;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository.ThirdParty
{
    /// <summary>
    /// 
    /// </summary>
    public class ThirdPartySysTypeRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<ThirdPartySysType, string>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        public const string TableName = nameof(ThirdPartySysType);

        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        #endregion

        /// <summary>
        /// 判断id是否存在
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> IsExists(string id)
        {
            var filter = Filter.Eq(nameof(ThirdPartySysType.ID), id.ToLower());
            return (await base.CountAsync(filter: filter)) > 0;
        }

        /// <summary>
        /// 新增第三方商户类型
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Insert_Async(ThirdPartySysType entity)
        {
            await base.InsertAsync(entity: entity);            
        }

        public async Task Modify_Async(ThirdPartySysType entity)
        {
            var filter = Filter.Eq(nameof(ThirdPartySysType.ID), entity.ID.ToLower());
            var update = Update.Set(nameof(ThirdPartySysType.Name), entity.Name);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 获取所有
        /// </summary>
        /// <returns></returns>
        public async Task<List<ThirdPartySysType>> GetAll()
        {
            var filter = Filter.Empty;

            return await this.GetListAsync(filter);
        }
    }
}
