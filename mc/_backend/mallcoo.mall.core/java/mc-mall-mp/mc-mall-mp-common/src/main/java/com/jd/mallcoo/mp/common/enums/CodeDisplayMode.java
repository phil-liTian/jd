package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 条形二维码显示方式
 */
public enum CodeDisplayMode implements CommonEnum {

    CardNo(1, "卡号"),
    DynamicMemberNo(2, "动态会员码"),
    Diy(3, "自定义");

    private final int code;
    private final String desc;

    CodeDisplayMode(int code, String desc) {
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