package com.jd.mallcoo.cardvoucher.entity.typehandler;

import com.jd.mallcoo.cardvoucher.entity.rule.JoinShop;

/**
 * JoinShop 列表类型处理器
 * 适用于: CardVoucherRule.joinShopList, VerificationRule.joinShopList, JoinShopS.joinShopList
 */
public class JoinShopListTypeHandler extends JsonObjectListTypeHandler<JoinShop> {

    public JoinShopListTypeHandler() {
        super(JoinShop.class);
    }
}
