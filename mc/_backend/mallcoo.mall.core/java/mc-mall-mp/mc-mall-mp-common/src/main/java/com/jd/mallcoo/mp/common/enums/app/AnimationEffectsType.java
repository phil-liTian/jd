package com.jd.mallcoo.mp.common.enums.app;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * AnimationEffectsType
 */
public enum AnimationEffectsType implements CommonEnum {
    AutomaticSkip(1, "自动跳过");
    
    private final int code;
    private final String desc;
    
    AnimationEffectsType(int code, String desc) {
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
