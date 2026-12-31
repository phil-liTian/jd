package com.jd.mallcoo.cardvoucher.mp.service.basic.strategy;

import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import org.springframework.stereotype.Component;

/**
 * 停车券 (type=5) 处理策略
 */
@Component
public class ParkingTicketHandler implements CardVoucherTypeHandler {

    @Override
    public String validate(CardVoucherRuleV2 cvrV2) {
        if (cvrV2.getInsteadTime() <= 0 && cvrV2.getInsteadMoney() <= 0) {
            return "抵消时长或金额不能为空";
        }

        if (cvrV2.getInsteadMoney() > 0 && !decimalDigitsCheck(cvrV2.getInsteadMoney(), 2)) {
            return "抵用金额最多输入2位小数";
        }

        if (cvrV2.getInsteadTime() != 0 && !isPositiveInteger(cvrV2.getInsteadTime())) {
            return "抵消时长必须为正整数";
        }
        return null;
    }

    private boolean decimalDigitsCheck(double value, int maxDigits) {
        double scaled = value * Math.pow(10, maxDigits);
        return Math.abs(scaled - Math.round(scaled)) < 1e-10;
    }

    private boolean isPositiveInteger(long value) {
        return value > 0;
    }
}