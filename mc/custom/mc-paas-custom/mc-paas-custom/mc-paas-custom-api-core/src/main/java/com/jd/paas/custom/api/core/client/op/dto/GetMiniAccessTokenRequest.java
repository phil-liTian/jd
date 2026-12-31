package com.jd.paas.custom.api.core.client.op.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 11:40
 * @Desc TODO
 */
@Data
public class GetMiniAccessTokenRequest {
    /**
     * mallId
     */
    @JsonProperty("mallId")
    private long mallId;

    /**
     * appid
     */
    @JsonProperty("appID")
    private String appID;

    public GetMiniAccessTokenRequest(){}
    public GetMiniAccessTokenRequest(long mallId,String appId){
        this.mallId = mallId;
        this.appID = appId;
    }
}
