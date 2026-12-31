package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import javax.validation.constraints.NotNull;
import java.util.List;

@Data
@ApiModel(description = "角色权限保存请求")
public class RolePermissionSaveRequest {

    @NotNull(message = "角色ID不能为空")
    @ApiModelProperty(value = "角色ID", required = true)
    private Long roleId;

    @NotNull(message = "权限ID列表不能为空")
    @ApiModelProperty(value = "权限ID列表", required = true)
    private List<Long> relatedPermissionIdList;

    @NotNull(message = "菜单ID列表不能为空")
    @ApiModelProperty(value = "菜单ID列表（带前缀m_）", required = true)
    private List<String> menuIds;

    @NotNull(message = "应用ID列表不能为空")
    @ApiModelProperty(value = "应用ID列表（带前缀app_）", required = true)
    private List<String> appIds;
}
