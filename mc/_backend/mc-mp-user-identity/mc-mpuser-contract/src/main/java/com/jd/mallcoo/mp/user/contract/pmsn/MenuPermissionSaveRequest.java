package com.jd.mallcoo.mp.user.contract.pmsn;

import lombok.Data;

import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import java.util.List;

@Data
public class MenuPermissionSaveRequest {

    @NotNull(message = "菜单ID不能为空")
    private Long menuId;

    @NotEmpty(message = "权限ID列表不能为空")
    private List<Long> permissionIds;
}
