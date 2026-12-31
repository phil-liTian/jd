package com.jd.mallcoo.custom.core.client.shopping.dto;

import java.util.List;

public class OrderPromotionDetailItem {
    //
    // 摘要:
    //     自增主键
    public Long ID ;

    //
    // 摘要:
    //     原订单ID
    public Long OrderID ;

    //
    // 摘要:
    //     订单编号
    public String OrderNo ;

    //
    // 摘要:
    //     订单详情Id
    public Long OrderDetailId ;

    //
    // 摘要:
    //     优惠项信息
    public List<PromotionDetailItem> PromotionItems ;
}
