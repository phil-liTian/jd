package com.jd.mallcoo.mp.user.pmsn.core.domain;

import lombok.Data;

import java.util.List;

/**
 * 权限层级结构类，有子节点权限集合
 *
 * @author damon
 * @date 2020-08-19
 */
@Data
public class PermissionStructure {

    /**
     * 站点Id
     */
    private int siteId;
    /**
     * 权限id
     */
    private long id;

    /**
     * 父级权限id
     */
    private Long parentId;

    /**
     * 权限名称
     */
    private String name;

    /**
     * 描述
     */
    private String desc;

    /**
     * 当前权限的子权限集合
     */
    private List<PermissionStructure> children;

    public PermissionStructure() {
    }

    public PermissionStructure(int siteId, long id, Long parentId, String name, String desc, List<PermissionStructure> children) {
        this.siteId = siteId;
        this.id = id;
        this.parentId = parentId;
        this.name = name;
        this.desc = desc;
        this.children = children;
    }
}
