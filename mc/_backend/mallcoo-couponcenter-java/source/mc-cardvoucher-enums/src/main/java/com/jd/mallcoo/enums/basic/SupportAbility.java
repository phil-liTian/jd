package com.jd.mallcoo.enums.basic;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * 券支持能力
 */
public enum SupportAbility implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 发券支持全部成功|1
     */
    SendAllSuccess(1, "发券支持全部成功"),

    /**
     * 支持调用接口核销|2
     */
    UseInterface(2, "支持调用接口核销"),

    /**
     * 支持核销前检查|3
     */
    UseCheck(3, "支持核销前检查"),

    /**
     * 核销支持批量|4
     */
    UseBatch(4, "核销支持批量"),

    /**
     * 核销支持全部成功|5
     */
    UseAllSuccess(5, "核销支持全部成功"),

    /**
     * 支持券合并|6
     */
    Merge(6, "支持券合并"),

    /**
     * 支持券冻结|7
     */
    Freeze(7, "支持券冻结"),

    /**
     * 券冻结时支持全部成功|8
     */
    FreezeAllSuccess(8, "券冻结时支持全部成功"),

    /**
     * 支持券解冻|9
     */
    Thaw(9, "支持券解冻"),

    /**
     * 券解冻时支持全部成功|10
     */
    ThawAllSuccess(10, "券解冻时支持全部成功"),

    /**
     * 支持撤销核销|11
     */
    RevocationUse(11, "支持撤销核销"),

    /**
     * 支持查询此时此刻肯定可用券列表|12
     */
    QueryUsableCoupon(12, "支持查询此时此刻肯定可用券列表"),

    /**
     * 支持用户手动再领取一次|13
     */
    Receive(13, "支持用户手动再领取一次"),

    /**
     * 券作废|14
     */
    ReceiveCancel(14, "券作废"),

    /**
     * 券作废支持全部成功|15
     */
    ReceiveCancelAllSuccess(15, "券作废支持全部成功");

    private final int code;
    private final String desc;

    SupportAbility(int code, String desc) {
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
