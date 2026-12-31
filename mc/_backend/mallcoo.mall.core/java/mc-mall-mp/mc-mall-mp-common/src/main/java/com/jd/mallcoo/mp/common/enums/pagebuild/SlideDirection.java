package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * SlideDirection
 */
public enum SlideDirection implements CommonEnum {
    Horz(1, "水平左右滑动"),
    Vert(2, "垂直上下滑动");
    
    private final int code;
    private final String desc;
    
    SlideDirection(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
    
    public static SlideDirection fromcode(Integer code) {
        if (code == null) {
            return null;
        }
        for (SlideDirection type : values()) {
            if (type.getCode() == code) {
                return type;
            }
        }
        return null;
    }

    public static SlideDirection fromCode(Integer code) {
        return fromcode(code);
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
