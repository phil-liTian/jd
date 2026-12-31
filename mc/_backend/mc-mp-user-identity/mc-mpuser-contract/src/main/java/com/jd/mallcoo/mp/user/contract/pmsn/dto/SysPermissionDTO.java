package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 系统权限返回实体
 *
 * @author xingyuyang
 * @date 2022-04-21
 */
public class SysPermissionDTO {

    /**
     * 主键
     */
    private long id;

    /**
     * 权限配置ID
     */
    private long permissionConfigId;

    /**
     * 所属系统层ID
     */
    private Long appId;
    /**
     * 所属菜单ID
     */
    private Long menuId;
    /**
     * 权限名称
     */
    private String name;
    /**
     * 备注
     */
    private String desc;
    /**
     * 元权限集合（ID）
     */
    private List<Long> permissionIdList;
    /**
     * 元权限所属站点集合
     */
    private List<Long> siteIdList;
    /**
     * 元权限名称
     */
    private String permissionNames;
    /**
     * 元权限集合
     */
    private List<PermissionDTO> permissions;
    /**
     * 权限类型  1：标准；2:定制
     */
    private Integer permissionType;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getPermissionConfigId() {
        return permissionConfigId;
    }

    public void setPermissionConfigId(long permissionConfigId) {
        this.permissionConfigId = permissionConfigId;
    }

    public Long getAppId() {
        return appId;
    }

    public void setAppId(Long appId) {
        this.appId = appId;
    }

    public Long getMenuId() {
        return menuId;
    }

    public void setMenuId(Long menuId) {
        this.menuId = menuId;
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

    public List<Long> getPermissionIdList() {
        return permissionIdList;
    }

    public void setPermissionIdList(List<Long> permissionIdList) {
        this.permissionIdList = permissionIdList;
    }

    public List<Long> getSiteIdList() {
        return siteIdList;
    }

    public void setSiteIdList(List<Long> siteIdList) {
        this.siteIdList = siteIdList;
    }

    public String getPermissionNames() {
        return permissionNames;
    }

    public void setPermissionNames(String permissionNames) {
        this.permissionNames = permissionNames;
    }

    public List<PermissionDTO> getPermissions() {
        return permissions;
    }

    public void setPermissions(List<PermissionDTO> permissions) {
        this.permissions = permissions;
    }

    public Integer getPermissionType() {
        return permissionType;
    }

    public void setPermissionType(Integer permissionType) {
        this.permissionType = permissionType;
    }
}
