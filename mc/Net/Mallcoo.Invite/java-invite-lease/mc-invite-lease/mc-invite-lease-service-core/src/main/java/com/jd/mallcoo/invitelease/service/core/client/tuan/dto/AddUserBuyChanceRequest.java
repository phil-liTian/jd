package com.jd.mallcoo.invitelease.service.core.client.tuan.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 添加用户购买机会请求
 *
 * @author liupeng335
 * @date 2026-01-16
 */
public class AddUserBuyChanceRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;

    /**
     * 营销活动ID
     */
    @JsonProperty("ActivityId")
    private long activityId;

    /**
     * 用户ID
     */
    @JsonProperty("UserId")
    private long userId;

    /**
     * 业务订单号，用于判重，同一笔交易只能增加一次机会
     */
    @JsonProperty("BusinessOrderId")
    private String businessOrderId;

    /**
     * 业务类型，
     *  //
     *  // 摘要:
     *  //     空
     *  [Description("空")]
     *  None = 0,
     *  //
     *  // 摘要:
     *  //     IMS
     *  [Description("IMS")]
     *  IMS = 1,
     *  //
     *  // 摘要:
     *  //     京东白得
     *  [Description("京东白得")]
     *  JDFree = 2,
     *  //
     *  // 摘要:
     *  //     勋章
     *  [Description("勋章")]
     *  Medal = 3,
     *  //
     *  // 摘要:
     *  //     开放平台
     *  [Description("开放平台")]
     *  OpenPlatform = 4,
     *  //
     *  // 摘要:
     *  //     邀请有礼
     *  [Description("邀请有礼")]
     *  Invite = 5,
     *  //
     *  // 摘要:
     *  //     其他
     *  [Description("其他")]
     *  Other = 50
     *
     */
    @JsonProperty("BusinessType")
    private Integer businessType;

    /**
     * 本次增加机会
     */
    @JsonProperty("Count")
    private int count;

    /**
     * 业务号，用于业务方区别触发条件(例如:IMS营销计划ID)
     */
    @JsonProperty("BusinessCode")
    private String businessCode;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getBusinessOrderId() {
        return businessOrderId;
    }

    public void setBusinessOrderId(String businessOrderId) {
        this.businessOrderId = businessOrderId;
    }

    public Integer getBusinessType() {
        return businessType;
    }

    public void setBusinessType(Integer businessType) {
        this.businessType = businessType;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }

    public String getBusinessCode() {
        return businessCode;
    }

    public void setBusinessCode(String businessCode) {
        this.businessCode = businessCode;
    }
}