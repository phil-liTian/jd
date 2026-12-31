using System.Threading.Tasks;
using Mc.Incentive.Entity.Log;
using Mc.Incentive.Repository.Mongo;

namespace Mc.Incentive.ClientApp.Repository.Log
{
    public class JsLogRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<JsLog, string>
    {
        /// <summary>
        /// 新增数据
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task Add(JsLog entity)
        {
            await InsertAsync(entity);
        }
    }
}
