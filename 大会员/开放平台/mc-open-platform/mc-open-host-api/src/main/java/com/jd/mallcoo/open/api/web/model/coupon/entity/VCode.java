package com.jd.mallcoo.open.api.web.model.coupon.entity;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 第三方券码
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class VCode {

    @JsonProperty("Code")
    private String code;
}
