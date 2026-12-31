package com.jd.mallcoo.tuan.common.enums;

public enum ExportEnum implements CommonEnum {
    /**
     * 未知
     */
    None(0, "未知"),
    /**
     * 团购订单
     */
    Order(1, "团购订单"),
    /**
     * 团购退单
     */
    RefundOrder(2, "团购退单"),
    /**
     * 拼单
     */
    GroupOrder(3, "拼单"),
    /**
     * 企微配置
     */
    EnterpriseConfig(4, "企微配置"),
    /**
     * 分账明细
     */
    TuanShareDetail(5, "分账明细"),
    /**
     * 团购列表
     */
    TuanList(6, "团购列表"),
    /**
     * 团购子订单列表
     */
    OrderItem(7, "团购子订单列表");

    private final int code;
    private final String desc;

    ExportEnum(int code, String desc) {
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
    public static ExportEnum getEnum(int code) {
        for (ExportEnum e : ExportEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }
        return None;
    }
}
