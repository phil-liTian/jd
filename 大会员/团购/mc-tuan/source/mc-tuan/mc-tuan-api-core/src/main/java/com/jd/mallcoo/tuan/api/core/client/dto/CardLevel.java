package com.jd.mallcoo.tuan.api.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "付费会员卡级信息")
public class CardLevel {
    @Schema(description = "ID")
    @JsonProperty("ID")
    private long id;

    @Schema(description = "卡级名称")
    @JsonProperty("CardLevelName")
    private String cardLevelName;
}
