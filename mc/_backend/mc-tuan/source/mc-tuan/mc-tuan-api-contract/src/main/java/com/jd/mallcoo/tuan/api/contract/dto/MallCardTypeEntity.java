package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class MallCardTypeEntity {
    @Schema(description = "会员等级Id")
    @JsonProperty("Id")
    private long id;

    @Schema(description = "会员等级名称")
    @JsonProperty("Name")
    private String name;
}
