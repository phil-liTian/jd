package com.jd.mallcoo.custom.contract.request.hjLease;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetLeaseOrderListRequest extends BasePageRequest {

    @ApiModelProperty(value = "用户id")
    private long userId;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }


    @ApiModelProperty(value = "UUID")
    private String uuid;

    public String getUuid() {
        return uuid;
    }

    public void setUuid(String uuid) {
        this.uuid = uuid;
    }


    @ApiModelProperty(value = "订单状态：0-全部 , 1-交易完成 , 2-交易关闭 , 3-未完结")
    private Integer orderStatus;

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }
}
