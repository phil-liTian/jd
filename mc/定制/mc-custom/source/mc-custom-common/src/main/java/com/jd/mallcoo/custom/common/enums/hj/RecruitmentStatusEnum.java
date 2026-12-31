package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 */
public enum RecruitmentStatusEnum implements CommonEnum {
    /**
     * 无意义数据
     */
    None(0,"无意义数据"),
    DESTROYED(-2,"已销毁"),
    HANDED_OVER(-1,"已移交"),
    UNCLAIMED(1,"未领取"),
    RECEIVED(2,"已领取");
    private final int code;
    private final String desc;

    RecruitmentStatusEnum(int code, String desc) {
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
