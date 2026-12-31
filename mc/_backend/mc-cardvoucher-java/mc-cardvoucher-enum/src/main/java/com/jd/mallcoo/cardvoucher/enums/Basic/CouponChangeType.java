package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 券变更类型
 */
public enum CouponChangeType implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 领取
     */
    Receive(1, "领取"),

    /**
     * 核销
     */
    Use(2, "核销"),

    /**
     * 过期
     */
    Expire(3, "过期"),

    /**
     * 撤销核销
     */
    CancelVerification(4, "撤销核销"),

    /**
     * 退券（领取撤销）
     */
    ReturnCoupon(5, "退券（领取撤销）"),

    /**
     * 冻结
     */
    Freezed(6, "冻结"),

    /**
     * 删除
     */
    Deleted(7, "删除"),

    /**
     * 转赠
     */
    Donation(8, "转赠"),

    /**
     * 恢复
     */
    Restore(9, "恢复"),

    /**
     * 合并
     */
    Merge(10, "合并");

    private final int code;
    private final String desc;

    CouponChangeType(int code, String desc) {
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
