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
    /// 订单状态变更任务
    /// </summary>
    public class CustomOrderStatusTaskRepository : ShoppingMallCustomBaseRep_Mongo<CustomOrderStatusTask, long>
    {
        #region 查询任务数据
        public CustomOrderStatusTask GetTask(long cOrderID,int billType,int beforeStatus)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.COrderID, cOrderID),
                                Filter.Eq(x => x.BillType, billType),
                                Filter.Eq(x => x.BeforeChangeStatus,beforeStatus)
                );
            return base.Get(filter: filter, sort: Sort.Descending(x => x.ID));
        }
        #endregion
    }
}
