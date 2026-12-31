package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 项目商场分组请求
 */
@Data
@Schema(description = "项目商场分组请求")
public class ProjectMallGroupRequest {

    @JsonProperty("GroupID")
    @Schema(description = "分组ID")
    private Long groupID;

    @JsonProperty("GroupName")
    @Schema(description = "分组名称")
    private String groupName;

    /**
     * <p>枚举类型: CRMType</p>
     */
    @JsonProperty("CRMType")
    @Schema(description = "CRM类型")
    private Integer crmType;

    @JsonProperty("ProjectType")
    @Schema(description = "项目类型")
    private int projectType;

    @JsonProperty("PrivateCRMGroupID")
    @Schema(description = "私有CRM分组ID")
    private Long privateCRMGroupID;

    /**
     * <p>枚举类型: GroupBonusType</p>
     */
    @JsonProperty("GroupBonusType")
    @Schema(description = "分组奖励类型")
    private Integer groupBonusType;

    @JsonProperty("Desc")
    @Schema(description = "描述")
    private String desc;
}
