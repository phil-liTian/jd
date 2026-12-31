package com.jd.paas.custom.api.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/28 14:25
 * @Desc TODO
 */

@Data
public class MallResponseModel<T> {
    @JsonProperty("m")
    private Integer code;
    @JsonProperty("d")
    private T data;
    @JsonProperty("e")
    private String message;
}
