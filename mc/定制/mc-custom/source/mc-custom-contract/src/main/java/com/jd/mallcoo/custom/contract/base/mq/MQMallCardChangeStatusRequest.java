package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-04-14
 * 会员冻结/解冻消息发布订阅
 */
public  class MQMallCardChangeStatusRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId ;
    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    private long userId;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;
    /**
     * 第三方会员ID
     */
    @JsonProperty("RefID")
    private String refId ;
    /**
     * 状态（冻结/解冻状态）
     */
    @JsonProperty("UpdateStatus")
    private Integer updateStatus ;
    /**
     * 备注
     */
    @JsonProperty("Remark")
    private String remark;
    /**
     * 冻结/解冻时间
     */
    @JsonProperty("CreateTime")
    private String createTime;
    /**
     * 操作人ID
     */
    @JsonProperty("UpdatorID")
    private long updatorId;
    /**
     * 操作人
     */
    @JsonProperty("Updator")
    private String updator;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public Integer getUpdateStatus() {
        return updateStatus;
    }

    public void setUpdateStatus(Integer updateStatus) {
        this.updateStatus = updateStatus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getCreateTime() {
        return createTime;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }
}
