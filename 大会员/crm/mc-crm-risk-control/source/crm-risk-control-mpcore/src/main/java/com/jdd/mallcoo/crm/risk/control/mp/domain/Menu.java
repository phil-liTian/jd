package com.jdd.mallcoo.crm.risk.control.mp.domain;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-22
 */
public class Menu {
    /**
     * 应用id
     */
    private Integer appId;

    /**
     * 站点id
     */
    private Integer siteId;

    /**
     * 菜单层级名称
     */
    private String platformName;

    /**
     * 菜单列表
     */
    private List<MenuData> menuList;

    public Integer getAppId() {
        return appId;
    }

    public void setAppId(Integer appId) {
        this.appId = appId;
    }

    public Integer getSiteId() {
        return siteId;
    }

    public void setSiteId(Integer siteId) {
        this.siteId = siteId;
    }

    public String getPlatformName() {
        return platformName;
    }

    public void setPlatformName(String platformName) {
        this.platformName = platformName;
    }

    public List<MenuData> getMenuList() {
        return menuList;
    }

    public void setMenuList(List<MenuData> menuList) {
        this.menuList = menuList;
    }
}
