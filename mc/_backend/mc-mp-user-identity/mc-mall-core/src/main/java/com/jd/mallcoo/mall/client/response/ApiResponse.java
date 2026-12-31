package com.jd.mallcoo.mall.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class ApiResponse<T> {

    @JsonProperty("Code")
    private Integer code;
    @JsonProperty("Data")
    private T data;
}
