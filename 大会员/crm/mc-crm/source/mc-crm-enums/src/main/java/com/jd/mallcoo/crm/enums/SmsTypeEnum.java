package com.jd.mallcoo.crm.enums;

/**
 * 短信验证码类型枚举
 *
 * @author YUANCHENGMAN
 * @date 2020-09-22
 */
public enum SmsTypeEnum {

    /**
     * 未设置
     */
    NONE(0),
    /**
     * 注册
     */
    REGISTER(1),
    /**
     * 登录
     */
    LOGIN(2),
    /**
     * 忘记密码
     */
    GOGET_PWD(3),
    /**
     * 修改密码
     */
    CHANGE_PWD(4),
    /**
     * 绑定手机
     */
    BIND_MOBILE(5),
    /**
     * 积分兑换
     */
    BONUS_EXCHANGE(6),
    /**
     * 更换手机号
     */
    CHANGE_MOBILE(7);

    /**
     * 枚举值
     */
    private final int code;

    private static final SmsTypeEnum[] VALUES = SmsTypeEnum.values();

    SmsTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }

    public static SmsTypeEnum getEnum(int code) {
        for (SmsTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
