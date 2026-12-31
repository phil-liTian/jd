package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团项目列表响应
 * 对应 .NET ProjectConfigController.GroupProjectList 返回数据
 */
@Data
@Schema(description = "集团项目列表响应")
public class GroupProjectListResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "集团ID")
    private Long groupID;

    public static GroupProjectListResponse success(Long groupID) {
        GroupProjectListResponse response = new GroupProjectListResponse();
        response.setViewName("GroupProjectList");
        response.setGroupID(groupID);
        return response;
    }
}
