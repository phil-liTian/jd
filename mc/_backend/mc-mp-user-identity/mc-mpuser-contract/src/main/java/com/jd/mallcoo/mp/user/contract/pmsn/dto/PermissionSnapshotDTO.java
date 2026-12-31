package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

/**
 * 角色版本中的权限点信息
 *
 * @Date: 2026/10/08
 */
@Data
public class PermissionSnapshotDTO {

    /**
     * 权限id
     */
    private long id;

    /**
     * 权限所属站点id
     */
    private int siteId;

    /**
     * 父级权限id
     */
    private Long parentId;

    /**
     * 权限名称
     */
    private String name;

    /**
     * 权限描述
     */
    private String desc;
}
