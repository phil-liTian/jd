package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.util.List;

@Data
@ApiModel(description = "角色权限信息")
public class RolePermissionInfoDTO {

    @ApiModelProperty(value = "权限ID列表")
    private List<Long> relatedPermissionIdList;

    @ApiModelProperty(value = "菜单ID列表")
    private List<String> menuIds;

    @ApiModelProperty(value = "应用ID列表")
    private List<String> appIds;
}
