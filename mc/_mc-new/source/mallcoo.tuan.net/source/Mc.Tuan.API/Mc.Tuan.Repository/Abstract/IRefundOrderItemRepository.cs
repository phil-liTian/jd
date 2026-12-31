using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.Entity;

namespace Mc.Tuan.Repository.Abstract
{
    public interface IRefundOrderItemRepository
    {
        RefundOrderItem GetRefundOrderItem(string id);

        RefundOrderItem GetRefundOrderItemByOrderItemId(string orderItemId);

        List<RefundOrderItem> GetRefundOrderItemListByRefundOrderId(string refundOrderId);


        List<RefundOrderItem> GetRefundOrderItemsByOrderItemIds(List<string> orderItemIds);

        int GetRefundOrderItemCountByRefundOrderId(string refundOrderId);
    }
}
