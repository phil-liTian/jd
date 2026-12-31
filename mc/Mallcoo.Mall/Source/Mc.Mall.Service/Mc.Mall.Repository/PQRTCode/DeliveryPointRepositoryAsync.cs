using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 
    /// </summary>
    public class DeliveryPointRepositoryAsync: MallSPBaseRepository_Mongo<DeliveryPoint, long>
    {
        #region 查询
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<DeliveryPoint> GetByID(long id)
        {
            var filter = Filter.Eq(nameof(DeliveryPoint.ID),id);
            var projection = Projection.Include(x => x.ThirdPartyName);
            var findEn = await base.GetAsync(filter: filter, projection: projection);
            return findEn;
        }
            

        #endregion
    }
}
