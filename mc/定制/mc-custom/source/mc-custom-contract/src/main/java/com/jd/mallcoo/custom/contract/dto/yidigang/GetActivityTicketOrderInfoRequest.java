package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetActivityTicketOrderInfoRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "订单ID")
    private String orderID;

    /**
     * 活动ID == 售票活动ID
     */
    @ApiModelProperty(value = "活动ID")
    private long promotionID;

    public String getOrderID() {
        return orderID;
    }

    public void setOrderID(String orderID) {
        this.orderID = orderID;
    }

    public long getPromotionID() {
        return promotionID;
    }

    public void setPromotionID(long promotionID) {
        this.promotionID = promotionID;
    }
}
