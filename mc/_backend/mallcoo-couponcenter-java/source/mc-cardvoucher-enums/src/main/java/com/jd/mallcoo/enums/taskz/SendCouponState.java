package com.jd.mallcoo.enums.taskz;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * 异步发券任务发放状态
 */
public enum SendCouponState implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 待发放
     */
    Waiting_For_Send(1, "待发放"),

    /**
     * 发放中
     */
    Sending(2, "发放中"),

    /**
     * 发放结束
     */
    SendFinish(3, "发放结束"),

    /**
     * 发放失败
     */
    SendFail(4, "发放失败");

    private final int code;
    private final String desc;

    SendCouponState(int code, String desc) {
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
