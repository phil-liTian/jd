package com.jd.mallcoo.open.api.web.model.coupon.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 通过券码获取该券的详细信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetByVCodeParam {

    /**
     * 券码【必填】
     */
    @JsonProperty("VCode")
    private String vCode;
}
