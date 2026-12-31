package com.jd.mallcoo.mp.user.contract.pmsn;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import javax.validation.constraints.Min;

/**
 * 商场基础信息请求参数
 *
 * @auth xyy
 * @date 2020-09-11
 */
@Data
public class GetMallBasicRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallId;
}
