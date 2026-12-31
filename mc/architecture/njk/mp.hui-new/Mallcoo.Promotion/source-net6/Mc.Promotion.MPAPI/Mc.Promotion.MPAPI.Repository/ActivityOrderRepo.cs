using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using Mc.Promotion.MPAPI.ContractModel.Request_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.Repository
{
    /// <summary>
    /// 订单信息
    /// </summary>
    public class ActivityOrderRepo : MallSPBaseRepository_Mongo<PromotionOrder, long>
    {
        #region 获取订单列表数据
        public async Task<Tuple<List<PromotionOrder>,long>> GetOrderList(GetOrderListRequest request)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,request.MallID),
                                Filter.Eq(x => x.ShopID,request.ShopID),
                                Filter.Eq(x => x.IsShow,1)
                );
            if (!string.IsNullOrEmpty(request.Keyword))
            {
                filter = Filter.And(
                                filter,
                                Filter.Or(
                                       Filter.Eq(x => x.OrderNo,request.Keyword),
                                       Filter.Eq(x => x.Mobile,request.Keyword)
                                    )
                    );
            }
            if(!string.IsNullOrEmpty(request.StartTime) && !string.IsNullOrEmpty(request.EndTime))
            {
                filter = Filter.And(
                                filter,
                                Filter.Gte(x => x.CreateTime,Convert.ToDateTime(request.StartTime)),
                                Filter.Lt(x => x.CreateTime, Convert.ToDateTime(request.EndTime).AddDays(1))
                    );
            }
            if(request.SearchType > 0)
            {
                switch (request.SearchType)
                {
                    case 1:
                        filter = Filter.And(
                                        filter,
                                        Filter.Eq(x => x.OrderStatus, Mall.Enum.PromotionOrderStatus.Unpay)
                            );
                        break;
                    case 2:
                        filter = Filter.And(
                                        filter,
                                        Filter.Eq(x => x.OrderStatus, Mall.Enum.PromotionOrderStatus.AuditSuccess)
                            );
                        break;
                    case 3:
                        filter = Filter.And(
                                       filter,
                                       Filter.Or(
                                              Filter.Eq(x =>x.RefundStatus, Mall.Enum.PromotionRefundStatus.Refunding),
                                              Filter.Eq(x => x.RefundStatus, Mall.Enum.PromotionRefundStatus.RefundAudit),
                                              Filter.Eq(x => x.RefundStatus, Mall.Enum.PromotionRefundStatus.Refunded)
                                           )
                           );
                        break;
                        default:
                        break;
                }
            }
            var totalCount =await base.CountAsync(filter:filter);
            var skip = (request.PageIndex - 1) * request.PageSize;
            var sort = Sort.Descending(x => x.CreateTime);
            var list = await base.GetListAsync(filter: filter, sort: sort, limit: request.PageSize, skip: skip);
            return new Tuple<List<PromotionOrder>, long>(list, totalCount);
        }
        #endregion
    }
}
