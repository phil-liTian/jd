package com.jd.mallcoo.cardvoucher.mp.service.basic.strategy;

import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.DateCycleType;
import com.jd.mallcoo.cardvoucher.enums.Basic.IndateType;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;

/**
 * 入场券 (type=7) 处理策略
 */
@Component
public class EntranceVoucherHandler implements CardVoucherTypeHandler {

    @Override
    public String validate(CardVoucherRuleV2 cvrV2) {
        if (cvrV2.getExchangeInfo() == null || cvrV2.getExchangeInfo().isEmpty()) {
            return "入场券说明不能为空";
        }
        return null;
    }

    @Override
    public void process(CardVoucherRuleV2 cvrV2) {
        // 入场券强制覆盖有效期：无有效期，清空所有时段
        cvrV2.setIndateType(IndateType.Empty.getCode());
        cvrV2.setFixedDateBegin(LocalDateTime.of(1, 1, 1, 0, 0, 0));
        cvrV2.setFixedDateEnd(LocalDateTime.of(1, 1, 1, 0, 0, 0));
        cvrV2.setDelayEffectiveDays(0);
        cvrV2.setEffectiveDays(0);
        cvrV2.setDelayEffectiveTime(LocalTime.MIDNIGHT);
        cvrV2.setEffectiveTime(LocalTime.MIDNIGHT);
        cvrV2.setDateCycleType(DateCycleType.None.getCode());
        cvrV2.setDptList(new ArrayList<>());
    }
}