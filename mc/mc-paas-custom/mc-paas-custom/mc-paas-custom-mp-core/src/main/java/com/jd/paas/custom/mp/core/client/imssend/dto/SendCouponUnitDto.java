package com.jd.paas.custom.mp.core.client.imssend.dto;

/**
 * @author : penghaiqing3
 * @date : 2024/6/12 14:36
 * @desc : 文件描述
 */
public class SendCouponUnitDto {
    /**
     * 券ID
     */
    private long CouponId;

    /**
     * 券规则编号
     */
    private String RuleNo;

    /**
     * 券规则名称
     */
    private  String Name;

    /**
     * 批次id
     */
    private String BatchID;

    /**
     * 发券数量
     */
    private int SuccessCount;

    public long getCouponId() {
        return CouponId;
    }

    public void setCouponId(long couponId) {
        CouponId = couponId;
    }

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String ruleNo) {
        RuleNo = ruleNo;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getBatchID() {
        return BatchID;
    }

    public void setBatchID(String batchID) {
        BatchID = batchID;
    }

    public int getSuccessCount() {
        return SuccessCount;
    }

    public void setSuccessCount(int successCount) {
        SuccessCount = successCount;
    }
}
