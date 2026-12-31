package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.mall.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappBaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 获取商场信息请求参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetMallRequest extends LappBaseParam {

    @JsonProperty("ID")
    @Schema(description = "商场ID")
    private Long id;
}
