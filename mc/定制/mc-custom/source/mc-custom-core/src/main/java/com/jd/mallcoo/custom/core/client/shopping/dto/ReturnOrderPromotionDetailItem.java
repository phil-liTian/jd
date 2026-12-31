package com.jd.mallcoo.custom.core.client.shopping.dto;

import java.util.List;

public class ReturnOrderPromotionDetailItem {
    //
    // 摘要:
    //     自增主键
    public long ID ;

    //
    // 摘要:
    //     原订单ID
    public long OrderID ;

    //
    // 摘要:
    //     退款表ID
    public long ReturnOrderID ;

    //
    // 摘要:
    //     订单编号
    public String OrderNo ;

    //
    // 摘要:
    //     订单详情Id
    public long OrderDetailId ;

    //
    // 摘要:
    //     优惠项信息
    public List<PromotionDetailItem> PromotionItems ;
}
