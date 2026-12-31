using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository
{

    public interface IDeliveryCouponRecordRepository
    {
        /// <summary>
        /// 根据Id获取发券记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        BatchDeliveryCouponRecord GetByIdSync(string id);

        /// <summary>
        /// 根据订单Id获取批次发券结果记录
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        List<BatchDeliveryCouponRecord> GetListByOrderIdSync(string orderId);
        /// <summary>
        /// 获取该订单项下批次发券记录
        /// </summary>
        /// <param name="orderItemId"></param>
        /// <returns></returns>
        List<BatchDeliveryCouponRecord> GetListByOrderItemIdSync(string orderItemId);


        BatchDeliveryCouponRecord FindOneAndUpdateRecord(BatchDeliveryCouponRecord record);
    }
}
