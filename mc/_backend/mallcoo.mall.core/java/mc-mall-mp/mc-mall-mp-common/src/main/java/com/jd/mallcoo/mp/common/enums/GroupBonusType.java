package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 集团会员积分模式
 */
public enum GroupBonusType implements CommonEnum {
    
    UnKnown(0, "未知"),
    AllGroupBonus(1, "全集团会员积分通"),
    PartGroupBonus(2, "集团下部分项目会员积分通"),
    SingleGroupBonus(3, "每个项目单独会员积分体系");
    
    private final int code;
    private final String desc;
    
    GroupBonusType(int code, String desc) {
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
