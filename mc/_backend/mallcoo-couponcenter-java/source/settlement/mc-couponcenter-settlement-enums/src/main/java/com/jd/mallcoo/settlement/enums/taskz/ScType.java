package com.jd.mallcoo.settlement.enums.taskz;

/**
 * 结算完成任务的数据类型
 */
import com.jd.mallcoo.enums.CommonEnum;

public enum ScType implements CommonEnum {
    /**
     * 无意义
     */
    None(0, "无意义"),

    /**
     * 券为已使用状态，且已过券有效期结束时间
     */
    Use_Expire(1, "券为已使用状态，且已过券有效期结束时间"),

    /**
     * 发生撤销核销且立即过期的券
     */
    CancelUse_Expire(2, "发生撤销核销且立即过期的券");

    private final int code;
    private final String desc;

    ScType(int code, String desc) {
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
