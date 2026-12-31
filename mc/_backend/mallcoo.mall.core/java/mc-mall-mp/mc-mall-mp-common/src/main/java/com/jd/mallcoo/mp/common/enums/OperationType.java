package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 操作类别
 */
public enum OperationType implements CommonEnum {
    
    SystemOperation(1, "系统功能"),
    CustomLink(2, "自定义链接"),
    ScanQR(3, "扫码"),
    AreaSelect(4, "地区选择");
    
    private final int code;
    private final String desc;
    
    OperationType(int code, String desc) {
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
