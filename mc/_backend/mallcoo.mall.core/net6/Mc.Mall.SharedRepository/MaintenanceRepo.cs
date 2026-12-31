using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.SharedRepository
{
    /// <summary>
    /// 维保信息
    /// </summary>
    public class MaintenanceRepo : SPMallBaseRepository_Mongo<Maintenance, long>
    {
        #region 通过商场ID查询维保信息
        /// <summary>
        /// 通过商场ID查询维保信息
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public Maintenance GetByMallID(long mallId)
        {
            var filter = Filter.Eq(nameof(Maintenance.MallID), mallId);
            return base.Get(filter: filter);
        }

        #endregion
    }
}
