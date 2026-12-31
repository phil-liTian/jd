using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 团购
    /// </summary>
    public class TuanService
    {
        /// <summary>
        /// 查询团购订单详情
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public static async Task<Tuan.API.ContractModel.Order.OrderDetailModel> GetOrderDetailByOrderNo(long mallId, long uid, string orderNo)
        {
            var orderRes = await Mc.Tuan.Service.Client.APIClient.GetInstance.QueryOrderDetailAsync(new Tuan.API.ContractModel.Order.OrderDetailParam()
            {
                MallId = mallId,
                UserId = uid,
                OrderItemId = orderNo,
            });
            if (orderRes.Code == 1 && orderRes.Data != null)
            {
                return orderRes.Data.Order;
            }
            return null;
        }
    }
}
