package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import java.util.List;

/**
 * 系统菜单&权限结合实体（结合菜单和权限的父子级信息）
 *
 * @author xingyuyang
 * @date 2022-04-22
 */
public class SysMenuPermissionDTO {

    /**
     * 主键
     */
    private long id;
    /**
     * 名称
     */
    private String name;
    /**
     * 备注
     */
    private String desc;
    /**
     * 父级菜单ID
     */
    private Long parentId;
    /**
     * 所属菜单ID
     */
    private Long menuId;
    /**
     * 系统层ID
     */
    private Long appId;
    /**
     * 子集（菜单或者权限）
     */
    private List<SysMenuPermissionDTO> children;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public Long getParentId() {
        return parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }

    public Long getMenuId() {
        return menuId;
    }

    public void setMenuId(Long menuId) {
        this.menuId = menuId;
    }

    public Long getAppId() {
        return appId;
    }

    public void setAppId(Long appId) {
        this.appId = appId;
    }

    public List<SysMenuPermissionDTO> getChildren() {
        return children;
    }

    public void setChildren(List<SysMenuPermissionDTO> children) {
        this.children = children;
    }
}
