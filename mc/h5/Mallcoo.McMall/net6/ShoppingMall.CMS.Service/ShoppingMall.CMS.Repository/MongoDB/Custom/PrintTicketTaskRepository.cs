using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 打印小票
    /// </summary>
    public class PrintTicketTaskRepository : ShoppingMallCustomBaseRep_Mongo<PrintTicketTask, long>
    {
        #region 根据定制单ID查询
        /// <summary>
        /// 是否存在数据
        /// </summary>
        /// <param name="corderID"></param>
        /// <returns></returns>
        public bool IsExists(long corderID)
        {
            var filter = Filter.Eq(x => x.OrderID, corderID);
            return base.Exists(filter: filter);
        }
        #endregion
    }
}
