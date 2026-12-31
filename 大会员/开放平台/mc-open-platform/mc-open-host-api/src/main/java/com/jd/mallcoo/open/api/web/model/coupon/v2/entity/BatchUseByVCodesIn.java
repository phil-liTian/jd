package com.jd.mallcoo.open.api.web.model.coupon.v2.entity;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 批量核销卡券 入参
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class BatchUseByVCodesIn {

    /**
     * 券码
     */
    @JsonProperty("VCode")
    private String vCode;
}
