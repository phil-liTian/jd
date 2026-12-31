package com.jd.paas.custom.api.core.client.yueyun.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 17:10
 * @Desc TODO
 */
public class UpdateMemberNameDto {
    @JsonProperty("ReturnCode")
    private int returnCode;

    @JsonProperty("Description")
    private String description;

    @JsonProperty("VipCardNo")
    private String vipCardNo;
}
