package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团项目编辑响应
 */
@Data
@Schema(description = "集团项目编辑响应")
public class GroupProjectEditResponse {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    @JsonProperty("PrivateCRMMallID")
    @Schema(description = "私有CRM商场ID")
    private Long privateCRMMallID;

    @JsonProperty("MainID")
    @Schema(description = "主ID")
    private String mainID;

    @JsonProperty("MemberBonusPoolID")
    @Schema(description = "会员奖励池ID")
    private Long memberBonusPoolID;

    @JsonProperty("MemberPoolID")
    @Schema(description = "会员池ID")
    private Long memberPoolID;

    @JsonProperty("BonusPoolID")
    @Schema(description = "奖励池ID")
    private Long bonusPoolID;
}
