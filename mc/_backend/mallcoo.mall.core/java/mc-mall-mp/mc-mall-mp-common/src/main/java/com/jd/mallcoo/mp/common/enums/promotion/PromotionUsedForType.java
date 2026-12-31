package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 活动用途
 * 对应 .NET: Mc.Mall.Enum.PromotionUsedForType
 *
 * @author mallcoo
 */
public enum PromotionUsedForType implements CommonEnum {
    Activity(1, "活动"),
    Promotion(2, "优惠"),
    ActivityCopy(3, "活动拷贝 作废了");

    private final int code;
    private final String desc;

    PromotionUsedForType(int code, String desc) {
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
     * 根据code获取枚举
     *
     * @param code 代码
     * @return 枚举
     */
    public static PromotionUsedForType fromCode(Integer code) {
        if (code == null) {
            return null;
        }
        for (PromotionUsedForType type : PromotionUsedForType.values()) {
            if (type.getCode() == code) {
                return type;
            }
        }
        return null;
    }
}