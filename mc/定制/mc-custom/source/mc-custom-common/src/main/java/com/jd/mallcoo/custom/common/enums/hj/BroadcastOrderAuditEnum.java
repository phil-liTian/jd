package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2022-08-16
 */
public enum BroadcastOrderAuditEnum implements CommonEnum {
    REJECT(-1,"审核驳回"),
    NONE(0,"--"),
    TO_BE_REVIEWED(1,"待审核"),
    APPROVED(1,"审核通过");
    private final int code;
    private final String desc;
    BroadcastOrderAuditEnum(int code, String desc) {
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