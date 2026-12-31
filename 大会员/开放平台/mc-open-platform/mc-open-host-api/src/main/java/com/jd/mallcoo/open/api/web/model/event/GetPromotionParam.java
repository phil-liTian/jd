package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import javax.validation.constraints.NotNull;

/**
 * 获取优惠参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetPromotionParam {
    /**
     * 优惠ID
     */
    @NotNull(message = "优惠ID不能为空")
    @JsonProperty("PromotionID")
    private Long promotionID;
}
