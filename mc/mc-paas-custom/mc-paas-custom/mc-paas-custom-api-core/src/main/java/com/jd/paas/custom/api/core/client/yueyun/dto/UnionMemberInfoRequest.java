package com.jd.paas.custom.api.core.client.yueyun.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 17:00
 * @Desc TODO
 */
@Data
public class UnionMemberInfoRequest {
    @JsonProperty("bindType")
    private String bindType = "0";

    /**
     * 卡号
     */
    @JsonProperty("cardNo")
    private String cardNo;

    @JsonProperty("mobile")
    private String mobile;

    public UnionMemberInfoRequest() {
    }

    public UnionMemberInfoRequest(String bindType, String mobile) {
        this.bindType = bindType;
        this.mobile = mobile;
    }
}
