package com.jd.mallcoo.mp.host.mp.contract.request.project;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.CRMType;
import com.jd.mallcoo.mp.common.enums.GroupBonusType;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "更新项目配置商场分组请求")
public class UpdateProjectConfigMallGroupRequest {

    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupId;

    @JsonProperty("GroupName")
    @Schema(description = "集团名称")
    private String groupName;

    @JsonProperty("CRMType")
    @Schema(description = "CRM类型")
    private Integer crmType;

    @JsonProperty("ProjectType")
    @Schema(description = "项目类型")
    private Integer projectType;

    @JsonProperty("PrivateCRMGroupID")
    @Schema(description = "私有化CRM集团ID")
    private Long privateCRMGroupId;

    @JsonProperty("GroupBonusType")
    @Schema(description = "集团积分类型")
    private Integer groupBonusType;

    @JsonProperty("Desc")
    @Schema(description = "描述")
    private String desc;

}
