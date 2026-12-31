package com.jd.mallcoo.cardvoucher.mp.service.basic.strategy;

import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import org.springframework.stereotype.Component;

/**
 * 优惠券 (type=4) 处理策略
 */
@Component
public class CouponHandler implements CardVoucherTypeHandler {

    @Override
    public String validate(CardVoucherRuleV2 cvrV2) {
        if (cvrV2.getSingleCosts() <= 0) {
            return "优惠券单张成本必须大于0";
        }
        return null;
    }
}