package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum AuditStatus implements CommonEnum {
    
    NOT_AUDIT(1, "未审核"),
    AUDIT_YES(2, "审核通过"),
    AUDIT_NO(3, "审核不通过"),
    NO_NEED_AUDIT(4, "无需审核"),
    CANCELLED(5, "已取消");
    
    private final int code;
    private final String desc;
    
    AuditStatus(int code, String desc) {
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
