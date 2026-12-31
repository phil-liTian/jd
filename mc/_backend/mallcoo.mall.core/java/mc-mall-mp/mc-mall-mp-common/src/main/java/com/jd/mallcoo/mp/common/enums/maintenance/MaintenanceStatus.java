package com.jd.mallcoo.mp.common.enums.maintenance;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum MaintenanceStatus implements CommonEnum {
    None(0, "空缺"),
    NORMAL(1, "正常"),
    DUE_SOON(2, "即将到期"),
    DELAYED(3, "已延期"),
    EXPIRED(4, "已过期"),
    DEACTIVATED(5, "已停用"),
    WAIT_AUDIT(6, "待审核"),
    RENEWAL_AUDIT(7, "续保审核中"),
    DELAY_AUDIT(8, "延期审核中"),
    FORCED_DISUSE(9, "强制停用");
    
    private final int code;
    private final String desc;
    
    MaintenanceStatus(int code, String desc) {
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
