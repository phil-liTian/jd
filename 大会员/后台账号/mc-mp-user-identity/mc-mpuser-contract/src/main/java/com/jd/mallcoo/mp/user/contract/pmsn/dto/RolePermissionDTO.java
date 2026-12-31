package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/11/4 15:21
 */
@Data
public class RolePermissionDTO {
    /**
     * 权限列表
     */
    private List<Long> permissionIds;

    /**
     * 站点列表
     */
    private Integer siteId;
}
