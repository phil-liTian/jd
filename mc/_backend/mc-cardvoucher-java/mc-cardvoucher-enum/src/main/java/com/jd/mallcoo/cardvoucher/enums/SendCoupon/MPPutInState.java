package com.jd.mallcoo.cardvoucher.enums.SendCoupon;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 后台券投放状态
 */
public enum MPPutInState implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 全部成功
     */
    Success(1, "全部成功"),

    /**
     * 部分成功
     */
    PartSuccess(2, "部分成功"),

    /**
     * 全部失败
     */
    AllFail(3, "全部失败"),

    /**
     * 排队中
     */
    Queue(4, "排队中"),

    /**
     * 待投放
     */
    Ready(5, "待投放"),

    /**
     * 投放中
     */
    HaveInHand(6, "投放中"),

    /**
     * 锁定（券模板投放失败则变更为此状态）
     */
    Lock(7, "锁定"),

    /**
     * 处理失败
     */
    ThirdMPFail(8, "处理失败"),

    /**
     * 处理中
     */
    ThirdMPLoading(9, "处理中"),

    /**
     * 待处理
     */
    ThirdMPWaitLoad(10, "待处理");

    private final int code;
    private final String desc;

    MPPutInState(int code, String desc) {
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
