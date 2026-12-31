package com.jdd.mallcoo.risk.control.mp.contract.response.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;


/**
 * @author yuanchengman
 * @date 2020-12-22
 */
@ApiModel
public class MenuDTO {
    /**
     * 应用id
     */
    @ApiModelProperty(value = "AppID")
    @JsonProperty("AppID")
    private Integer appId;

    /**
     * 站点id
     */
    @ApiModelProperty(value = "SiteID")
    @JsonProperty("SiteID")
    private Integer siteId;

    /**
     * 菜单层级名称
     */
    @ApiModelProperty(value = "PlatFromName")
    @JsonProperty("PlatFromName")
    private String platformName;

    /**
     * 菜单列表
     */
    @ApiModelProperty(value = "MenuList")
    @JsonProperty("MenuList")
    private List<MenuDataDTO> menuList;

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

    public List<MenuDataDTO> getMenuList() {
        return menuList;
    }

    public void setMenuList(List<MenuDataDTO> menuList) {
        this.menuList = menuList;
    }
}
