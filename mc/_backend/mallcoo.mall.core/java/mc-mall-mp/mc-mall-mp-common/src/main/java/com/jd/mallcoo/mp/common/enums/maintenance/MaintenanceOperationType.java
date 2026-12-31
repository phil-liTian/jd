package com.jd.mallcoo.mp.common.enums.maintenance;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 维保操作类型
 */
public enum MaintenanceOperationType implements CommonEnum {
    ;
    
    private final int code;
    private final String desc;
    
    MaintenanceOperationType(int code, String desc) {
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
