package com.jd.mallcoo.custom.contract.response.xingheCZK;

import com.jd.mallcoo.custom.contract.dto.jinguanghua.TopImageModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class PurchaseCardResponse {

    @ApiModelProperty(value = "购卡状态")
    private Integer status;

    @ApiModelProperty(value = "订单ID")
    private long orderID;

    @ApiModelProperty(value = "订单编号")
    private String orderNo;

    @ApiModelProperty(value = "广告位")
    private List<TopImageModel> successAdImageList;


    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public long getOrderID() {
        return orderID;
    }

    public void setOrderID(long orderID) {
        this.orderID = orderID;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public List<TopImageModel> getSuccessAdImageList() {
        return successAdImageList;
    }

    public void setSuccessAdImageList(List<TopImageModel> successAdImageList) {
        this.successAdImageList = successAdImageList;
    }
}
