package com.jd.mallcoo.mp.common.enums.pqrtcode;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum PQRTDownloadType implements CommonEnum {
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),
    All(1, "全部下载"),
    NotDownLoad(2, "未下载"),
    SelSection(3, "选择区间");
    
    private final int code;
    private final String desc;
    
    PQRTDownloadType(int code, String desc) {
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
