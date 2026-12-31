package com.jd.paas.custom.mp.contract.request.point;

import com.jd.paas.custom.mp.contract.request.xadyc.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class UpdateOrderByImageUrlRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "订单ID")
    private Long orderID;

    public Long getOrderID() {
        return orderID;
    }

    public void setOrderID(Long orderID) {
        this.orderID = orderID;
    }

    @ApiModelProperty(value = "订单编号")
    private String orderNo;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    @ApiModelProperty(value = "图片地址")
    private List<String> imageUrl;

    public List<String> getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(List<String> imageUrl) {
        this.imageUrl = imageUrl;
    }
}
