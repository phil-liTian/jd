package com.jd.mallcoo.mp.user.pojo;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 系统权限
 * @author xingyuyang
 * @date 2020-04-20
 */
@Document(collection = "SysPermission")
public class SysPermission extends EntityBase {

    /**
     * 所属系统层ID
     */
    @Field("APPID")
    private Integer appId;
    /**
     * 所属菜单ID
     */
    @Field("MenuID")
    private Integer menuId;
    /**
     * 权限配置ID
     */
    @Field("PermissionConfigID")
    private Integer permissionConfigId;
    /**
     * 权限名称
     */
    @Field("Name")
    private String name;
    /**
     * 备注
     */
    @Field("Desc")
    private String desc;
    /**
     * 元权限集合
     */
    @Field("PermissionIDList")
    private List<Long> permissionIdList;
    /**
     * 元权限所属站点集合
     */
    @Field("SiteIDList")
    private List<Long> siteIdList;
    /**
     * 权限类型  1：标准；2:定制
     */
    @Field("PermissionType")
    private Integer permissionType;

    public Integer getAppId() {
        return appId;
    }

    public void setAppId(Integer appId) {
        this.appId = appId;
    }

    public Integer getMenuId() {
        return menuId;
    }

    public void setMenuId(Integer menuId) {
        this.menuId = menuId;
    }

    public Integer getPermissionConfigId() {
        return permissionConfigId;
    }

    public void setPermissionConfigId(Integer permissionConfigId) {
        this.permissionConfigId = permissionConfigId;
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

    public Integer getPermissionType() {
        return permissionType;
    }

    public void setPermissionType(Integer permissionType) {
        this.permissionType = permissionType;
    }
}
