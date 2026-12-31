package com.jd.mallcoo.custom.common.enums.message;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 16:34
 * @desc : 文件描述
 */
public enum FieldArgEnum {
    /**
     * 提醒时间
     */
    NotifyTime(0, "notifyTime","提醒时间"),

    /**
     * 会员手机号（脱敏）
     */
    Mobile(1, "mobile","会员手机号（脱敏）"),

    /**
     * 会员姓名
     */
    UserName(2, "userName","会员姓名"),

    /**
     * 会员卡号
     */
    CardNo(3, "cardNo","会员卡号"),

    /**
     * 会员等级
     */
    CardGrade(4, "cardGrade","会员等级"),

    /**
     * 消费项目
     */
    ConsumePrj(5, "consumePrj","消费项目"),

    /**
     * 消费商户名称
     */
    ShopName(6, "shopName","消费商户名称"),

    /**
     * 消费金额
     */
    Amount(7, "amount","消费金额"),

    /**
     * 交易流水号
     */
    SerialNo(8, "serialNo","交易流水号");

    private final int index;
    private final String code;
    private final String name;

    FieldArgEnum(int index,String code, String name) {
        this.index = index;
        this.code = code;
        this.name = name;
    }

    public String getCode() {
        return code;
    }

    public String getName() {
        return name;
    }
}
