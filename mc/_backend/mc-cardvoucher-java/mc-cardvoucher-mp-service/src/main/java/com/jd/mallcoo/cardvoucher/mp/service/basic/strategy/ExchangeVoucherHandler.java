package com.jd.mallcoo.cardvoucher.mp.service.basic.strategy;

import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import org.springframework.stereotype.Component;

/**
 * 兑换券 (type=3) 处理策略
 */
@Component
public class ExchangeVoucherHandler implements CardVoucherTypeHandler {

    @Override
    public String validate(CardVoucherRuleV2 cvrV2) {
        if (cvrV2.getExchangeInfo() == null || cvrV2.getExchangeInfo().isEmpty()) {
            return "兑换券必须填写兑换说明";
        }
        return null;
    }
}