package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 审核状态
 */
public enum CheckState implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 微信待审核
     */
    Pending(1, "微信待审核"),

    /**
     * 审核成功
     */
    Success(2, "审核成功."),

    /**
     * 审核失败
     */
    Failure(3, "审核失败."),

    /**
     * 待投放
     */
    DaiTouFang(4, "待投放."),

    /**
     * 已投放
     */
    YiTouFang(5, "已投放."),

    /**
     * 违规下架
     */
    WeiGuiXiaJia(6, "违规下架."),

    /**
     * 审核中
     */
    ShenHeZhong(7, "审核中."),

    /**
     * 微信新增失败
     */
    AddWXFailure(8, "微信新增失败."),

    /**
     * 微信修改失败
     */
    UpdateWXFailure(9, "微信修改失败."),

    /**
     * 微信库存同步失败
     */
    InventoryWXSyncFailure(10, "微信库存同步失败.");

    private final int code;
    private final String desc;

    CheckState(int code, String desc) {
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
