package com.jd.mallcoo.cardvoucher.entity.typehandler;

import com.jd.mallcoo.cardvoucher.entity.rule.Entrance;

/**
 * Entrance 列表类型处理器
 * 适用于: CardVoucherRule.entranceList
 */
public class EntranceListTypeHandler extends JsonObjectListTypeHandler<Entrance> {

    public EntranceListTypeHandler() {
        super(Entrance.class);
    }
}
