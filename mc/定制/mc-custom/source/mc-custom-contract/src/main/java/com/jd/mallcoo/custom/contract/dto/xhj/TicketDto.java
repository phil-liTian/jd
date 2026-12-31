package com.jd.mallcoo.custom.contract.dto.xhj;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-06-17
 */
public class TicketDto {
    /**
     * partnerId
     */
    @JsonProperty("PartnerId")
    private String partnerId;
    /**
     * additionalInfo
     */
    @JsonProperty("AdditionalInfo")
    private  String additionalInfo;

    /**
     * additionalInfo
     */
    @JsonProperty("SignToken")
    private  String signToken;

    public String getPartnerId() {
        return partnerId;
    }

    public void setPartnerId(String partnerId) {
        this.partnerId = partnerId;
    }

    public String getAdditionalInfo() {
        return additionalInfo;
    }

    public void setAdditionalInfo(String additionalInfo) {
        this.additionalInfo = additionalInfo;
    }

    public String getSignToken() {
        return signToken;
    }

    public void setSignToken(String signToken) {
        this.signToken = signToken;
    }
}
