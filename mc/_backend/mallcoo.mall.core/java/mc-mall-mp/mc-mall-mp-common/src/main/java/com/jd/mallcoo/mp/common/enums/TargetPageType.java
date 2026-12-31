package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum TargetPageType implements CommonEnum {
    List(1, "列表"),
    Detail(2, "详情"),
    WebView(3, "webview"),
    Link(4, "Link");
    
    private final int code;
    private final String desc;
    
    TargetPageType(int code, String desc) {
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
     * 根据 code 获取枚举
     * @param code 枚举值
     * @return TargetPageType 枚举，找不到返回 null
     */
    public static TargetPageType fromCode(Integer code) {
        if (code == null) {
            return null;
        }
        for (TargetPageType type : values()) {
            if (type.getCode() == code) {
                return type;
            }
        }
        return null;
    }
}
