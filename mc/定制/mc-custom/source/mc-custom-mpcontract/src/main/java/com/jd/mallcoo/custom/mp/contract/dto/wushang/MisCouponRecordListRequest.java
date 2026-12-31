package com.jd.mallcoo.custom.mp.contract.dto.wushang;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class MisCouponRecordListRequest extends BasePageRequestV2 {
    private String ruleNo;
    private String mobile;
    private Integer status;

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
