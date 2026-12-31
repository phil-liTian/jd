package com.jd.mallcoo.mp.host.mp.contract.response.mallgroup;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取集团JsTree响应DTO
 * 对应 .NET MallGroupController.GetGroupJsTree 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取集团树形结构响应")
public class GetGroupJsTreeResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "集团名称")
    private String groupName;

    @Schema(description = "树形数据")
    private Object data;

    public static GetGroupJsTreeResponse success() {
        GetGroupJsTreeResponse response = new GetGroupJsTreeResponse();
        response.setSuccess(true);
        response.setGroupName("");
        response.setData(null);
        return response;
    }

    public static GetGroupJsTreeResponse fail() {
        GetGroupJsTreeResponse response = new GetGroupJsTreeResponse();
        response.setSuccess(false);
        response.setGroupName("");
        response.setData(null);
        return response;
    }
}
