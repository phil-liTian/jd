package com.jd.mallcoo.cardvoucher.mp.service.basic.strategy;

import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import org.springframework.stereotype.Component;

/**
 * 团购券 (type=6) 处理策略
 */
@Component
public class BuyCouponsHandler implements CardVoucherTypeHandler {

    @Override
    public String validate(CardVoucherRuleV2 cvrV2) {
        if (cvrV2.getSingleCosts() <= 0) {
            return "团购券单张成本必须大于0";
        }
        return null;
    }
}