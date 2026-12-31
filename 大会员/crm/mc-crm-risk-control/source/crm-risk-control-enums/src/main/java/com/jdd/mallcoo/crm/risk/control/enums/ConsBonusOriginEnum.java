package com.jdd.mallcoo.crm.risk.control.enums;

/**
 * 积分渠道
 */
public enum ConsBonusOriginEnum implements CommonEnum {
    NONE(0, "未配置"),

    POS_BOX(1, "POSBOX"),

    BIG_POS(2, "扫码积分"),

    CRM_RECORD(3, "客服台积分"),

    PHOTO_BONUS(4, "拍照积分"),

    POS(5, "POS机"),

    CRM(6, "线下CRM"),

    ALI_PAY(7, "口碑"),

    PA_PAY(8, "平安付"),

    MEI_TUAN(9, "点评"),

    TMALL_CLOUD_MALL(10, "天猫云MALL"),

    WEI_XIN_MALL(11, "微信商圈"),

    BONUS_MALL(12, "积分商城"),

    PAY_BILL(13, "买单");

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    ConsBonusOriginEnum(int code, String desc) {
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
