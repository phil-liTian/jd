using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    /// <summary>
    /// 订单商品仓储
    /// </summary>
    public interface IOrderGoodsInfoRepository
    {
        /// <summary>
        /// 查询订单详情商品
        /// </summary>
        /// <param name="orderItemIds"></param>
        /// <returns></returns>
        Task<List<OrderGoodsInfo>> GetGoodsInfosByOrderItemIdsAsync(List<string> orderItemIds);

        List<OrderGoodsInfo> GetGoodsInfosByOrderItemIds(List<string> orderItemIds);

        /// <summary>
        /// 根据ids获取订单商品信息列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        List<OrderGoodsInfo> GetGoodsInfosByIds(List<long> ids);
    }
}
