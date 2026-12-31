package com.jd.mallcoo.custom.core.client.coupon.dto;

/**
 * @Author penghaiqing3
 * @Date 2025/8/28 14:09
 * @Desc TODO
 */
public class GetCouponListByRuleParam {
    /**
     * 商场ID
     */
    private long mallID;

    /**
     * 券模板编号【与 RuleID 二选一】
     */
    private String ruleNo;

    /**
     * 券模板ID【与 RuleNo 二选一】
     */
    private long ruleID;

    /**
     * 券使用状态
     */
    private Integer useState;

    /**
     * 上一批次的分页ID（用于分页，第一次调用传0，后续调用使用上一次调用返回的PageID即可）
     */
    private long pageID;

    /**
     * 每页大小（强制限定：小于等于 300）
     */
    private int pageSize;

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public Integer getUseState() {
        return useState;
    }

    public void setUseState(Integer useState) {
        this.useState = useState;
    }

    public long getPageID() {
        return pageID;
    }

    public void setPageID(long pageID) {
        this.pageID = pageID;
    }

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }
}
