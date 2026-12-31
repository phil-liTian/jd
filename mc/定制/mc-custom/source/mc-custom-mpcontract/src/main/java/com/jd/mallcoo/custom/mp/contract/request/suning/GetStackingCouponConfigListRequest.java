package com.jd.mallcoo.custom.mp.contract.request.suning;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

/**
 * @author : penghaiqing3
 * @date : 2024/6/11 10:44
 * @desc : 文件描述
 */
public class GetStackingCouponConfigListRequest extends BasePageRequestV2 {

    /**
     * 券编号
     */
    private String ruleId;

    /**
     * 券编号
     */
    private String ruleNo;

    /**
     * 券名称
     */
    private String couponName;

    /**
     * 状态
     */
    private Integer status;


    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getRuleId() {
        return ruleId;
    }

    public void setRuleId(String ruleId) {
        this.ruleId = ruleId;
    }
}
