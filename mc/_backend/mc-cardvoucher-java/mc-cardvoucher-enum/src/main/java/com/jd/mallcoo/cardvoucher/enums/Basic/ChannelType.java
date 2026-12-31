package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 投放渠道类型
 */
public enum ChannelType implements CommonEnum {
    
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, ""),
    
    /**
     * 标准（标准业务）
     */
    Standard(1, "标准"),
    
    /**
     * 定制（定制业务）
     */
    Custom(2, "定制");
    
    private final int code;
    private final String desc;
    
    ChannelType(int code, String desc) {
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
