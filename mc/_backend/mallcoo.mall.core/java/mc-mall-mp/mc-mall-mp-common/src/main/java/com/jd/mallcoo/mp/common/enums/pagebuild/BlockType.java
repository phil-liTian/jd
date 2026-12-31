package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * BlockType
 */
public enum BlockType implements CommonEnum {
    Normal(1, "常用静态结构"),
    Title(2, "标题结构"),
    ScrollHorz(11, "水平滑动结构"),
    ScrollVert(12, "上下滚动结构"),
    ScrollVert_Title(13, "上下滚动的左标题");
    
    private final int code;
    private final String desc;
    
    BlockType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public static BlockType fromcode(Integer code) {
        if (code == null) {
            return null;
        }
        for (BlockType type : values()) {
            if (type.getCode() == code) {
                return type;
            }
        }
        return null; // 没找到返回null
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
