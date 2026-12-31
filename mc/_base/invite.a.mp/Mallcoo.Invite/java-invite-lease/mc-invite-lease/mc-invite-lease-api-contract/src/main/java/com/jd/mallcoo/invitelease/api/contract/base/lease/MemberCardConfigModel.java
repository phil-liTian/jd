package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "会员卡配置")
public class MemberCardConfigModel {

    @JsonProperty("ID")
    @Schema(description = "主键")
    private Long id;

    @JsonProperty("Title")
    @Schema(description = "会员卡名称")
    private String title;

    @JsonProperty("CardLevel")
    @Schema(description = "会员卡等级 [0~10 数字越大等级越高]")
    private Integer cardLevel;

    @JsonProperty("Code")
    @Schema(description = "第三方卡关联代码")
    private String code;

    @JsonProperty("Photo")
    @Schema(description = "会员卡图片")
    private String photo;

    @JsonProperty("IsDefault")
    @Schema(description = "设为新会员等级")
    private boolean isDefault;
}