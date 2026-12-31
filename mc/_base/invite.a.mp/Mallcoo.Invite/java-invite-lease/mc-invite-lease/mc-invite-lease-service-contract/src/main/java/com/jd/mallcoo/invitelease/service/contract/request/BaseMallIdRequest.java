package com.jd.mallcoo.invitelease.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 含有商场id的请求基类
 */
@Data
public class BaseMallIdRequest {

    /**
     * 商场ID
     */
    @JsonProperty("Mallid")
    private Long Mallid;
}
