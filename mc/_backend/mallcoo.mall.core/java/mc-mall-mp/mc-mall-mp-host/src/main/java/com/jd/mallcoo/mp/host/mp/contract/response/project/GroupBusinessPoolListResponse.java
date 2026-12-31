package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团业务池列表响应
 * 对应 .NET ProjectConfigController.GroupBusinessPoolList 返回数据
 */
@Data
@Schema(description = "集团业务池列表响应")
public class GroupBusinessPoolListResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "集团ID")
    private Long groupID;

    public static GroupBusinessPoolListResponse success(Long groupID) {
        GroupBusinessPoolListResponse response = new GroupBusinessPoolListResponse();
        response.setViewName("GroupBusinessPoolList");
        response.setGroupID(groupID);
        return response;
    }
}
