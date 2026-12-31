package com.jd.mallcoo.invitelease.mp.contract.response.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

 /**
  * 会员卡配置模型
  * 对应 C# MemberCardConfig
  */
@Data
@Schema(description = "会员卡配置模型，对应 C# MemberCardConfig")
public class MemberCardConfigModel {

    /**
     * 主键
     */
    @JsonProperty("ID")
    @Schema(description = "主键")
    private Long ID;

    /**
     * 会员卡名称
     */
    @JsonProperty("Title")
    @Schema(description = "会员卡名称")
    private String title;

    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    @JsonProperty("CardLevel")
    @Schema(description = "会员卡等级 [0~10 数字越大等级越高]")
    private Integer cardLevel;

    /**
     * 第三方卡关联代码
     */
    @JsonProperty("Code")
    @Schema(description = "第三方卡关联代码")
    private String code;

    /**
     * 照片
     */
    @JsonProperty("Photo")
    @Schema(description = "照片")
    private String photo;

    /**
     * 设为新会员等级
     */
    @JsonProperty("IsDefault")
    @Schema(description = "设为新会员等级")
    private boolean isDefault;
}