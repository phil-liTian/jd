package com.jd.mallcoo.cardvoucher.entity.typehandler;

import com.jd.mallcoo.cardvoucher.entity.rule.GraphicDesc;

/**
 * GraphicDesc 列表类型处理器
 * 适用于: CardVoucherRule.graphicDescList, CouponAffiliate.graphicDescList
 */
public class GraphicDescListTypeHandler extends JsonObjectListTypeHandler<GraphicDesc> {

    public GraphicDescListTypeHandler() {
        super(GraphicDesc.class);
    }
}
