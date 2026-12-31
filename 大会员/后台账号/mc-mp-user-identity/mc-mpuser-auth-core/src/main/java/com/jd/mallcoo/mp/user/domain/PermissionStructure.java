package com.jd.mallcoo.mp.user.domain;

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
     * 权限id
     */
    private long id;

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
    private List<PermissionStructure> childrens;

    public PermissionStructure() {
    }

    public PermissionStructure(long id, String name, String desc, List<PermissionStructure> childrens) {
        this.id = id;
        this.name = name;
        this.desc = desc;
        this.childrens = childrens;
    }
}
