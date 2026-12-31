package com.jd.mallcoo.invitelease.api.core.client.enterprise.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.List;

/**
 * 根据猫酷用户ID和二维码配置ID取企微用户信息
 * 对应 C# CheckMcUserIsFollowerResponse
 */
public class CheckMcUserIsFollowerResponse extends BusinessConfigBaseResponse {
    
    /**
     * 企微客户信息
     */
    @JsonProperty("data")
    private CorpCustomerSimpleModel data;

    public CorpCustomerSimpleModel getData() {
        return data;
    }

    public void setData(CorpCustomerSimpleModel data) {
        this.data = data;
    }
}