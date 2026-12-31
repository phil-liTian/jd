package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.core.client.dto.CardLevel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
@Schema(description = "获取指定商场的付费会员相关配置信息DTO 出参")
public class GetConfigByMallIDModel {
    @Schema(description = "商场是否可使用付费会员应用（true：可使用，false：不能使用）")
    @JsonProperty("IsGranted")
    private boolean isGranted;

    @Schema(description = "商场配置的付费会员名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "购买协议显示名称")
    @JsonProperty("AgreementName")
    private String agreementName;

    @Schema(description = "付费会员简称")
    @JsonProperty("ShortName")
    private String shortName;

    @Schema(description = "付费会员标签图片URL")
    @JsonProperty("LableUrl")
    private String lableUrl;

    @Schema(description = "付费会员卡级信息List")
    @JsonProperty("CardLevelList")
    private List<CardLevel> cardLevelList;
}
