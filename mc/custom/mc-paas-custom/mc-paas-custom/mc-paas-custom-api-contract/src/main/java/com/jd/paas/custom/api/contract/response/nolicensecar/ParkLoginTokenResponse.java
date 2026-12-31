package com.jd.paas.custom.api.contract.response.nolicensecar;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/18 17:35
 * @Desc TODO
 */
@Data
public class ParkLoginTokenResponse {

    /** 响应状态码 */
    @JsonProperty("m")
    private int code;

    /** 响应消息 */
    @JsonProperty("e")
    private String message;

    @JsonProperty("d")
    private ParkLoginTokenDTO data;

    @Data
    public  static class ParkLoginTokenDTO{
        @JsonProperty("Token")
        private String token;
    }

}
