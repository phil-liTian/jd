package com.jd.mallcoo.custom.common.enums.th.NationalCoupon;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2025/8/29
 */
public enum BonusStatusEnum implements CommonEnum {
    /**
     * 未处理
     */
    NONE(0,"未处理"),
    /**
     * 失败
     */
    FAIL(1,"失败"),
    /**
     * 成功
     */
    SUCCESS(2,"成功"),
    TimeOut(3,"超时"),

    ROLLBACK_FAIL(4,"回滚失败"),

    ROLLBACK_SUCCESS(5,"回滚成功"),
    ROLLBACK_TIMEOUT(6,"回滚超时");
    private final int code;
    private final String desc;
    BonusStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
