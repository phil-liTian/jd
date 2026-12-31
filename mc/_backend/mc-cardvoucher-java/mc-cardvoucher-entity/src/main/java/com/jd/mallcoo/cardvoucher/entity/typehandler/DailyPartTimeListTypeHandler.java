package com.jd.mallcoo.cardvoucher.entity.typehandler;

import com.jd.mallcoo.cardvoucher.entity.rule.DailyPartTime;

/**
 * DailyPartTime 列表类型处理器
 * 适用于: CardVoucherRule.dptList, CouponAffiliate.dptList
 */
public class DailyPartTimeListTypeHandler extends JsonObjectListTypeHandler<DailyPartTime> {

    public DailyPartTimeListTypeHandler() {
        super(DailyPartTime.class);
    }
}
