package com.jd.mallcoo.tuan.mp.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 券领取撤销检查 入参
 */
public class CheckCancelByBusinessIDParam {

    @Schema(description = "商场ID【必填】")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "用户ID【选填（填则查询此用户下的，不填则不分用户）】")
    @JsonProperty("UID")
    private long uId;

    @Schema(description = "事务ID【必填】")
    @JsonProperty("BussinessID")
    private String bussinessId;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUId() {
        return uId;
    }

    public void setUId(long uId) {
        this.uId = uId;
    }

    public String getBussinessId() {
        return bussinessId;
    }

    public void setBussinessId(String bussinessId) {
        this.bussinessId = bussinessId;
    }
}