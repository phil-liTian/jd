package com.jd.mallcoo.tuan.service.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class GetShopGrouponIDListRequest {

    @JsonProperty("MallID")
    private long mallID;

    @JsonProperty("ShopID")
    private long shopID;

    public GetShopGrouponIDListRequest(long mallID, long shopID) {
        this.mallID = mallID;
        this.shopID = shopID;
    }
}
