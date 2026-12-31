package com.jd.mallcoo.custom.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @Author penghaiqing3
 * @Date 2025/1/17 19:45
 * @Desc TODO
 */
public class GetConsumeBonusRequest {
    /**
     * 商场id
     */
    @JsonProperty("MallID")
    private long mallId;

    /**
     * 交易流水号
     */
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;


    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }
}
