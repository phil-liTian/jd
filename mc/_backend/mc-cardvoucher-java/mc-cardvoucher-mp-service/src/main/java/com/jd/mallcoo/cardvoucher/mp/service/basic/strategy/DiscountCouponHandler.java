package com.jd.mallcoo.cardvoucher.mp.service.basic.strategy;

import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import org.springframework.stereotype.Component;

/**
 * 折扣券 (type=2) 处理策略
 */
@Component
public class DiscountCouponHandler implements CardVoucherTypeHandler {

    @Override
    public String validate(CardVoucherRuleV2 cvrV2) {
        Double discountAmount = cvrV2.getDiscountAmount();
        if (discountAmount == null || discountAmount < 1 || discountAmount > 9.9) {
            return "折扣额度必须有值且介于1~9.9之间";
        }
        return null;
    }
}