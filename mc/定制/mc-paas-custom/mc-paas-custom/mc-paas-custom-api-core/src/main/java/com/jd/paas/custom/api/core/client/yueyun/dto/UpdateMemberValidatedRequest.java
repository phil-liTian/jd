package com.jd.paas.custom.api.core.client.yueyun.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 17:13
 * @Desc TODO
 */
@Data
public class UpdateMemberValidatedRequest {
    @JsonProperty("validated")
    private String validated;

    @JsonProperty("idCard")
    private String idCard;

    @JsonProperty("name")
    private String name;

    @JsonProperty("cardNo")
    private String cardNo;

    public UpdateMemberValidatedRequest() {
    }

    public UpdateMemberValidatedRequest(String validated, String idCard, String name, String cardNo) {
        this.validated = validated;
        this.idCard = idCard;
        this.name = name;
        this.cardNo = cardNo;
    }
}
