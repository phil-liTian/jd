package com.jd.mallcoo.custom.common.enums.th.NationalCoupon;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2025-08-05
 */
public enum ActivityStatusEnum  implements CommonEnum {

    /**
     * 冻结
     */
    FREEZE(0,"冻结"),
    /**
     * 正常
     */
    NORMAL(1,"上线"),
    /**
     * 删除
     */
    DELETE(-1,"删除");
    private final int code;
    private final String desc;

    ActivityStatusEnum(int code, String desc) {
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
