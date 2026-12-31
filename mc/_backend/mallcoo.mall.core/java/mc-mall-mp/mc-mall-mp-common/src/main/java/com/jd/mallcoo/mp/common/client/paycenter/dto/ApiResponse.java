package com.jd.mallcoo.mp.common.client.paycenter.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class ApiResponse<T> {

    @JsonProperty("Code")
    private Integer code;
    @JsonProperty("Data")
    private T data;
}
