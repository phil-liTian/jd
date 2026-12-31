package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

import java.util.List;

/**
 * 角色版本详情，用于变更记录详情页只读展示
 *
 * @Date: 2026/10/08
 */
@Data
public class RoleVersionDetailDTO {

    /**
     * 版本信息
     */
    private RoleVersionDTO meta;

    /**
     * 角色基本信息
     */
    private RoleSnapshotDTO role;

    /**
     * 站点信息
     */
    private List<SiteSnapshotDTO> sites;

    /**
     * 权限树，结构与 /permission/permissions/structure 返回一致
     */
    private List<PermissionSiteDTO> permissionTree;

    /**
     * 该版本选中的权限点
     */
    private List<PermissionSnapshotDTO> permissions;
}
