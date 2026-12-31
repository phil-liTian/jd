package com.jd.paas.custom.api.core.client.yueyun.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 17:08
 * @Desc TODO
 */
@Data
public class UpdateMemberNameRequest {
    /**
     * VIP会员姓名
     */
    @JsonProperty("strSurname")
    private String surname;

    /**
     * VIP会员卡号
     */
    @JsonProperty("strVipCode")
    private String vipCode;

    public UpdateMemberNameRequest() {
    }

    public UpdateMemberNameRequest(String surname, String vipCode) {
        this.surname = surname;
        this.vipCode = vipCode;
    }
}
