package com.jd.mallcoo.cardvoucher.mp.service.basic.strategy;

import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import org.springframework.stereotype.Component;

/**
 * 代金券 (type=1) 处理策略
 */
@Component
public class VouchersHandler implements CardVoucherTypeHandler {

    @Override
    public String validate(CardVoucherRuleV2 cvrV2) {
        if (cvrV2.getReduceMoney() == null) {
            return "代金券金额不能为空";
        }
        return null;
    }
}