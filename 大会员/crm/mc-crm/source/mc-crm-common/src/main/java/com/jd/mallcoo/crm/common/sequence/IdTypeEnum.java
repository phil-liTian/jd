package com.jd.mallcoo.crm.common.sequence;

public enum IdTypeEnum {

    /**
     * 集团
     */
    GROUP(1),
    /**
     * 项目
     */
    PROJECT(2),
    /**
     * 积分池
     */
    BONUS_POOL(4),
    /**
     * 会员池
     */
    MEMBER_POOL(8);
    /**
     * 消费表内部TradeId
     */
    //CONSUME_TRADE_ID(16),

    //RETURN_BONUS_HISTORY_ID(32);

    private int code;

    IdTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return this.code;
    }
}
