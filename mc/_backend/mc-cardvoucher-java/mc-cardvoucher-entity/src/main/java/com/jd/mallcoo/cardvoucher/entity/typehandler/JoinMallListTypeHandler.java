package com.jd.mallcoo.cardvoucher.entity.typehandler;

import com.jd.mallcoo.cardvoucher.entity.rule.JoinMall;

/**
 * JoinMall 列表类型处理器
 * 适用于: CardVoucherRule.joinMallList, VerificationRule.joinMallList
 */
public class JoinMallListTypeHandler extends JsonObjectListTypeHandler<JoinMall> {

    public JoinMallListTypeHandler() {
        super(JoinMall.class);
    }
}
