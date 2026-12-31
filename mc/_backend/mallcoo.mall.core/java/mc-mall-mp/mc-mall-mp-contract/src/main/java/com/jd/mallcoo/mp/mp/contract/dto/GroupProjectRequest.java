package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团项目请求
 */
@Data
@Schema(description = "集团项目请求")
public class GroupProjectRequest {

    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupId;

    @JsonProperty("ProjectID")
    @Schema(description = "项目ID")
    private Long projectId;

    @JsonProperty("PrivateCRMMallID")
    @Schema(description = "私有CRM商场ID")
    private Long privateCRMMallId;

    @JsonProperty("MainID")
    @Schema(description = "主ID")
    private String mainId;

    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    @JsonProperty("MemberBonusPoolID")
    @Schema(description = "会员奖励池ID")
    private Long memberBonusPoolId;

    @JsonProperty("MemberPoolID")
    @Schema(description = "会员池ID")
    private Long memberPoolId;

    @JsonProperty("BonusPoolID")
    @Schema(description = "奖励池ID")
    private Long bonusPoolId;
}
