package com.jd.paas.custom.service.core.client.promotion.dto;

public class GetOrderByOrderNoRequest {
    public GetOrderByOrderNoRequest(){
        IsSearchSignInfo=false;
    }
    //
    // 摘要:
    //     订单编号
    public String OrderNo;

    public long OrderID;

    public long UserID;
    public Boolean IsSearchSignInfo;
}
