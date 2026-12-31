package com.jd.mallcoo.tuan.task.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 根据事务ID集合获取对应的卡券集合 入参
 */
public class GetCouponListByBusinessIDsParam {

    @Schema(description = "商场ID【必填】")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "用户ID【有则必填（填则查询此用户下的，不填则不分用户）】")
    @JsonProperty("UID")
    private long uId;

    @Schema(description = "需要查询的事务ID集合【必填】")
    @JsonProperty("BusinessIDList")
    private List<String> businessIdList;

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

    public List<String> getBusinessIdList() {
        return businessIdList;
    }

    public void setBusinessIdList(List<String> businessIdList) {
        this.businessIdList = businessIdList;
    }
}