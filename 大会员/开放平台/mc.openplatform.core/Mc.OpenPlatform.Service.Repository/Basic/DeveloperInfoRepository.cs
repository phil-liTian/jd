using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.Repository.Basic
{
    /// <summary>
    /// 开发者信息-异步仓储
    /// </summary>
    public class DeveloperInfoRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<DeveloperInfo, long>
    {
        /// <summary>
        /// 根据ID查询当前开发者信息是否存在且可用
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> ExistsByID(long id)
        {
            return await this.ExistsAsync(x => x.ID == id && x.State == Mall.Enum.Status.Normal);
        }

        #region 查询所有开发者
        /// <summary>
        /// 查询所有开发者
        /// </summary>
        /// <returns></returns>
        public async Task<List<DeveloperInfo>> GetDeveloperInfoList()
        {
            var data = await this.GetListAsync(); ;
            return data;
        }
        #endregion
    }
}
