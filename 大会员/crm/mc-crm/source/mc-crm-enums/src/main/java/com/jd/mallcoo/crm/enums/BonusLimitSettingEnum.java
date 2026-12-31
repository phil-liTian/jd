package com.jd.mallcoo.crm.enums;

/**
 * @author gelian
 * @date 2020/10/14 11:34
 */
public enum BonusLimitSettingEnum {

    /**
     * 消费积分积0分，其他积分直接驳回|1
     */
    CONSUME_ZERO_OTHER_REJECT(1),

    /**
     * 进超上限积分审核列表|2
     */
    ENTER_INTO_LIMIT_AUDIT(2),

    ;


    private int code;

    BonusLimitSettingEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return this.code;
    }

    private static final BonusRuleLevelEnum[] VALUES = BonusRuleLevelEnum.values();
}
