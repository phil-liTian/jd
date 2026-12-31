package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "验证营销活动限制模型")
public class CheckActivityLimitModel {

    @Schema(description = "是否可以购买")
    @JsonProperty("IsCanBuy")
    private Boolean isCanBuy;

}
