package com.jd.mallcoo.custom.common.enums.xjzx;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 新嘉中心 - 扫码升级会员等级 升级状态枚举
 */
public enum XJZXUpgradeStatusEnum implements CommonEnum {

    /**
     * 待升级：用户尚未开卡，已占用二维码，待开卡后续处理
     */
    PENDING(1, "待升级"),

    /**
     * 已升级：调用 clientuser.updateMallCard 成功
     */
    UPGRADED(2, "已升级"),

    /**
     * 无需升级：用户当前卡等级已 ≥ 活动目标卡等级
     */
    NO_NEED(3, "无需升级"),

    /**
     * 升级失败：调用 clientuser.updateMallCard 返回非成功
     */
    FAILED(4, "升级失败");

    private final int code;
    private final String desc;

    XJZXUpgradeStatusEnum(int code, String desc) {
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

    /**
     * 根据 code 反查枚举；找不到返回 null
     */
    public static XJZXUpgradeStatusEnum fromCode(Integer code) {
        if (code == null) {
            return null;
        }
        for (XJZXUpgradeStatusEnum e : values()) {
            if (e.code == code) {
                return e;
            }
        }
        return null;
    }
}