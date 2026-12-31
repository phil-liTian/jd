package com.jd.mallcoo.invitelease.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 包含ID的请求基类
 */
@Data
public class BaseIDRequest extends BaseMallIdRequest {

    /**
     * ID
     */
    @JsonProperty("ID")
    private Long ID;
}
