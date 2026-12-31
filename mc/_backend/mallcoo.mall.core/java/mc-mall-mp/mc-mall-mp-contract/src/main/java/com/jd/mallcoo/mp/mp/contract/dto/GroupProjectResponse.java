package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团项目响应
 */
@Data
@Schema(description = "集团项目响应")
public class GroupProjectResponse {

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

    @JsonProperty("MemberPoolName")
    @Schema(description = "会员池名称")
    private String memberPoolName;

    @JsonProperty("BonusPoolName")
    @Schema(description = "奖励池名称")
    private String bonusPoolName;
}
