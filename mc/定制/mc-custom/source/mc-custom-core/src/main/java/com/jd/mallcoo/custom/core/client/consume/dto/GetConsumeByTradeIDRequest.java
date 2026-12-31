package com.jd.mallcoo.custom.core.client.consume.dto;

import io.swagger.annotations.ApiModelProperty;

public class GetConsumeByTradeIDRequest {
    public GetConsumeByTradeIDRequest(long mallID, String tradeID) {
        MallID = mallID;
        TradeID = tradeID;
    }

    public  GetConsumeByTradeIDRequest(){

    }
    //
    // 摘要:
    //     商场ID
    @ApiModelProperty(value = "商场ID", name = "MallID")
    public long MallID;

    //
    // 摘要:
    //     交易ID
    @ApiModelProperty(value = "交易ID", name = "TradeID")
    public String TradeID;
}