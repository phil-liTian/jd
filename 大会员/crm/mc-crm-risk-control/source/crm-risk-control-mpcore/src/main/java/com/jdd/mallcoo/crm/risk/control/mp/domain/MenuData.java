package com.jdd.mallcoo.crm.risk.control.mp.domain;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-22
 */
public class MenuData {
    /**
     * 集团id
     */
    private Long groupId;

    /**
     * 站点id
     */
    private Integer siteId;

    /**
     * 菜单名称
     */
    private String title;

    /**
     * 菜单地址
     */
    private String url;

    /**
     * 权限名称
     */
    private String permissionName;

    /**
     * 菜单打开方式
     */
    private String target;

    /**
     * 是否显示该菜单，0：不显示，1：显示
     */
    private boolean display;

    /**
     * 子菜单列表
     */
    private List<MenuData> childs;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Integer getSiteId() {
        return siteId;
    }

    public void setSiteId(Integer siteId) {
        this.siteId = siteId;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getPermissionName() {
        return permissionName;
    }

    public void setPermissionName(String permissionName) {
        this.permissionName = permissionName;
    }

    public String getTarget() {
        return target;
    }

    public void setTarget(String target) {
        this.target = target;
    }

    public boolean isDisplay() {
        return display;
    }

    public void setDisplay(boolean display) {
        this.display = display;
    }

    public List<MenuData> getChilds() {
        return childs;
    }

    public void setChilds(List<MenuData> childs) {
        this.childs = childs;
    }
}
