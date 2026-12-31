package com.jd.mallcoo.mp.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 跳转内容DTO
 * 对应C#: JumpContent（Type/OneID/TowID）
 *
 * @author mallcoo
 * @since 2026-09-29
 */
@Data
@Schema(description = "跳转内容")
public class JumpContentDTO {

    @Schema(description = "打开类型 1：列表 2：详情")
    @JsonProperty("Type")
    private Integer type;

    @Schema(description = "一级分类ID")
    @JsonProperty("OneID")
    private Integer oneID;

    @Schema(description = "二级分类ID")
    @JsonProperty("TowID")
    private Integer towID;
}
