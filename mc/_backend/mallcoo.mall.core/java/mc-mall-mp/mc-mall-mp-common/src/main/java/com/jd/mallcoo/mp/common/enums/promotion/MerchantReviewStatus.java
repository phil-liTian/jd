package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 商户审核状态
 */
public enum MerchantReviewStatus implements CommonEnum {
    None(0, "初始化"),
    Staging(1, "暂存"),
    UnAudited(2, "待审核"),
    AuditReject(5, "审核驳回"),
    OnLine(10, "已上线"),
    OffLine(15, "已下线");
    
    private final int code;
    private final String desc;
    
    MerchantReviewStatus(int code, String desc) {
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
