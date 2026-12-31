package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 券创建类别
 */
public enum CreateLevelType implements CommonEnum {
    
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, ""),
    
    /**
     * 自建
     */
    OneSelf(1, "自建"),
    
    /**
     * 分配
     */
    Distribution(2, "分配");
    
    private final int code;
    private final String desc;
    
    CreateLevelType(int code, String desc) {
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
