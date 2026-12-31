package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 集团CRM类型
 */
public enum CRMType implements CommonEnum {
    
    UnKnown(0, "未知"),
    CloudSingleMall(1, "云单商场"),
    ThirdCRM(2, "第三方CRM"),
    CloudGroupCRM(3, "云集团版CRM"),
    PrivateGroupCRM2(4, "私有化集团版2.0"),
    PrivateGroupCRM3(5, "私有化集团版3.0"),
    CloudGroupCRM3(6, "云集团版3.0");
    
    private final int code;
    private final String desc;
    
    CRMType(int code, String desc) {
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
