package com.jd.mallcoo.mp.common.enums.pqrtcode;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum PQRTGenerateType implements CommonEnum {
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),
    NotStart(1, "未开始"),
    GenerationIn(1, "生成中"),
    complete(2, "完成");
    
    private final int code;
    private final String desc;
    
    PQRTGenerateType(int code, String desc) {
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
