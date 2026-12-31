package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 拍照积分资料信息DTO
 */
@Data
@Schema(description = "拍照积分资料信息")
public class PosTicketBonusDataDTO {

    @JsonProperty("Name")
    @Schema(description = "字段名称")
    private String name;

    @JsonProperty("ShowName")
    @Schema(description = "前端显示名称")
    private String showName;

    @JsonProperty("IsRequired")
    @Schema(description = "是否必填")
    private Boolean isRequired;

    @JsonProperty("IsShow")
    @Schema(description = "是否显示")
    private Boolean isShow;
}