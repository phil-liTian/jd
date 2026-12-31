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
    /// 
    /// </summary>
    public class WarehousingRecordOperateRepository : ShoppingMallCustomBaseRep_Mongo<WarehousingRecordOperate, long>
    {
        #region 根据recordID 查询
        /// <summary>
        /// 根据recordID 查询
        /// </summary>
        /// <param name="recordID"></param>
        /// <param name="isPostOrder">是否邮寄订单</param>
        /// <returns></returns>
        public WarehousingRecordOperate GetByRecordID(long recordID,bool isPostOrder = true)
        {
            var filter = Filter.Eq(x => x.RecordId,recordID);
            if (!isPostOrder)
            {
                // 出库订单
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.OperateType, 60)
                    );
            }
            else
            {
                // 邮寄订单
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.OperateType, 55)
                    );
            }
            return base.Get(filter);
        }
        #endregion
    }
}
