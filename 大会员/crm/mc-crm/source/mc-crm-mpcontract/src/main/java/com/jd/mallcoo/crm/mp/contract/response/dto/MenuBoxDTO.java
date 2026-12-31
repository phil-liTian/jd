package com.jd.mallcoo.crm.mp.contract.response.dto;


import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 菜单容器，包含不同层级的菜单结构
 *
 * @author YUANCHENGMAN
 * @date 2020-08-24
 */
@ApiModel(value = "菜单容器，包含不同层级的菜单结构")
public class MenuBoxDTO {
    /**
     * 系统层菜单
     */
    @ApiModelProperty(value = "系统层菜单")
    private List<MenuDTO> systemMenus;

    /**
     * 集团层菜单
     */
    @ApiModelProperty(value = "集团层菜单")
    private List<MenuDTO> groupMenus;

    /**
     * 项目层菜单
     */
    @ApiModelProperty(value = "项目层菜单")
    private List<MenuDTO> projectMenus;

    public List<MenuDTO> getSystemMenus() {
        return systemMenus;
    }

    public void setSystemMenus(List<MenuDTO> systemMenus) {
        this.systemMenus = systemMenus;
    }

    public List<MenuDTO> getGroupMenus() {
        return groupMenus;
    }

    public void setGroupMenus(List<MenuDTO> groupMenus) {
        this.groupMenus = groupMenus;
    }

    public List<MenuDTO> getProjectMenus() {
        return projectMenus;
    }

    public void setProjectMenus(List<MenuDTO> projectMenus) {
        this.projectMenus = projectMenus;
    }
}
