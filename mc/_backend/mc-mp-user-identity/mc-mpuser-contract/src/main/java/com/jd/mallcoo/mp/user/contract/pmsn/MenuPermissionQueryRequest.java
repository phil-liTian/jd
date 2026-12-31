package com.jd.mallcoo.mp.user.contract.pmsn;

import lombok.Data;

import javax.validation.constraints.NotNull;

@Data
public class MenuPermissionQueryRequest {

    @NotNull(message = "菜单ID不能为空")
    private Long menuId;
}
