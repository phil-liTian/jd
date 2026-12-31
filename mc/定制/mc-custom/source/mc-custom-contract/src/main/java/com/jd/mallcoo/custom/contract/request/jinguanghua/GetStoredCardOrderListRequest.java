package com.jd.mallcoo.custom.contract.request.jinguanghua;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetStoredCardOrderListRequest extends BasePageRequest {


    @ApiModelProperty(value = "用户id",name = "userId")
    private long userId;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    /**
     * 订单状态  【支付状态  0,待支付 ； 1,超时取消 ； 2,缴费失败 ； 3,缴费成功 ；4,支付成功，制卡失败；5，退款成功】
     * 0：全部
     * 1：已完成
     * 2：待支付
     * 3：已取消
     */
    @ApiModelProperty(value = "订单状态（0：全部 ；1：已完成 ；2：待支付 ;3：已取消）",name = "orderStatus")
    private Integer orderStatus;

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

}
