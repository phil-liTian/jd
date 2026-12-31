package com.jd.mallcoo.custom.contract.dto.yidigang;

import io.swagger.annotations.ApiModelProperty;

public class GetActivityOrderInfoResponse {

    @ApiModelProperty(value = "活动类型：1：售票活动；2：报名活动")
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    /**
     * 购票活动订单ID
     */
    @ApiModelProperty(value = "购票活动订单ID")
    private String ticketOrderID;

    /**
     * 报名活动订单ID
     */
    @ApiModelProperty(value = "报名活动订单ID")
    private String signOrderID;

    /**
     * 活动ID == 售票活动ID
     */
    @ApiModelProperty(value = "售票活动ID")
    private long promotionID;

    /**
     * 活动ID == 报名活动ID
     */
    @ApiModelProperty(value = "报名活动ID")
    private long signPromotionID;

    @ApiModelProperty(value = "报名活动场次")
    private String signID;

    public String getTicketOrderID() {
        return ticketOrderID;
    }

    public void setTicketOrderID(String ticketOrderID) {
        this.ticketOrderID = ticketOrderID;
    }

    public String getSignOrderID() {
        return signOrderID;
    }

    public void setSignOrderID(String signOrderID) {
        this.signOrderID = signOrderID;
    }

    public long getPromotionID() {
        return promotionID;
    }

    public void setPromotionID(long promotionID) {
        this.promotionID = promotionID;
    }

    public String getSignID() {
        return signID;
    }

    public void setSignID(String signID) {
        this.signID = signID;
    }

    public long getSignPromotionID() {
        return signPromotionID;
    }

    public void setSignPromotionID(long signPromotionID) {
        this.signPromotionID = signPromotionID;
    }
}
