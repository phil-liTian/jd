package com.jd.mallcoo.invitelease.service.core.client.paycenter.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class GetOrderInfoRequest {

    @ApiModelProperty(value = "支付单或退款单ID", name = "OrderId")
    @JsonProperty("OrderId")
    private String orderId;

//    @ApiModelProperty(value = "数据来源", name = "DataSource")
//    @JsonProperty("DataSource")
//    private int dataSource;
//
//    @ApiModelProperty(value = "用户ID", name = "UserId")
//    @JsonProperty("UserId")
//    private long userId;

//    @ApiModelProperty(value = "APP是否支持支付宝新版移动支付", name = "SupportAliOpenPay")
//    @JsonProperty("SupportAliOpenPay")
//    private boolean supportAliOpenPay;

    @ApiModelProperty(value = "商场Id", name = "MallId")
    @JsonProperty("MallId")
    private long mallId;

    // getters and setters


    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

//    public int getDataSource() {
//        return dataSource;
//    }
//
//    public void setDataSource(int dataSource) {
//        this.dataSource = dataSource;
//    }
//
//    public long getUserId() {
//        return userId;
//    }
//
//    public void setUserId(long userId) {
//        this.userId = userId;
//    }

//    public boolean isSupportAliOpenPay() {
//        return supportAliOpenPay;
//    }
//
//    public void setSupportAliOpenPay(boolean supportAliOpenPay) {
//        this.supportAliOpenPay = supportAliOpenPay;
//    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
