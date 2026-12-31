package com.jd.mallcoo.mp.common.enums.pqrtcode;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 扫码状态
 */
public enum ScanCodeState implements CommonEnum {
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),
    Scan(1, "已扫描"),
    NotScan(2, "未扫描"),
    Expire(3, "已过期");
    
    private final int code;
    private final String desc;
    
    ScanCodeState(int code, String desc) {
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
