package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 大树奖励类型
 */
public enum TreeRewardTypeEnum implements CommonEnum {

    None(0, "无奖励"),
    Energy(1, "绿能奖励"),
    Sapling(2, "树苗奖励"),
    Coupon(3, "券奖励");

    private final int code;
    private final String desc;

    TreeRewardTypeEnum(int code, String desc) {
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

    public static String getDesc(int code) {
        TreeRewardTypeEnum[] prints = TreeRewardTypeEnum.values();
        for (TreeRewardTypeEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static TreeRewardTypeEnum getEnum(int code) {
        TreeRewardTypeEnum[] o = TreeRewardTypeEnum.values();
        for (TreeRewardTypeEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}
