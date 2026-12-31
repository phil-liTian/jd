using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.ThirdParty;
using Mc.OpenPlatform.Repository.Mongo;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.Repository.ThirdParty
{
    /// <summary>
    /// 第三方开发者商户编号--异步仓储
    /// </summary>
    public class ThirdPartySysTypeRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<ThirdPartySysType, string>
    {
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
