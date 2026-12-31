package com.jd.mallcoo.custom.core.client.shopping.dto;

import java.util.List;

public class ReturnOrderSModel {
    //
    // 摘要:
    //     退款单列表
    public ReturnOrderItem ReturnOrderItem ;

    //
    // 摘要:
    //     退款单明细
    public List<OrderDetailItem> ReturnOrderDetailList ;

    //
    // 摘要:
    //     退单优惠明细
    public List<ReturnOrderPromotionDetailItem> OrderPromotionDetailItems ;
}
