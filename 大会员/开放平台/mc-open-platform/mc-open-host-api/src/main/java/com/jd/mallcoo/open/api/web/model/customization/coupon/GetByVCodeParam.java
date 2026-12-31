package com.jd.mallcoo.open.api.web.model.customization.coupon;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 通过券码获取券信息参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetByVCodeParam {

    /**
     * 券码
     */
    @JsonProperty("VCode")
    private String vCode;
}
