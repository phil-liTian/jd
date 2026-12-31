package com.jdd.mallcoo.risk.control.mp.contract.response.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author yuanchengman
 */
@ApiModel
public class MenuDataDTO {
    /**
     * 集团id
     */
    @ApiModelProperty(value = "集团id")
    @JsonProperty("GroupID")
    private Long groupId;

    /**
     * 站点id
     */
    @ApiModelProperty(value = "站点id")
    @JsonProperty("SiteID")
    private Integer siteId;

    /**
     * 菜单名称
     */
    @ApiModelProperty(value = "菜单名称")
    @JsonProperty("Title")
    private String title;

    /**
     * 菜单地址
     */
    @ApiModelProperty(value = "菜单地址")
    @JsonProperty("Url")
    private String url;

    /**
     * 权限名称
     */
    @ApiModelProperty(value = "权限名称")
    @JsonProperty("PermissionName")
    private String permissionName;

    /**
     * 菜单打开方式
     */
    @ApiModelProperty(value = "菜单打开方式")
    @JsonProperty("Target")
    private String target;

    /**
     * 是否显示该菜单，0：不显示，1：显示
     */
    @ApiModelProperty(value = "是否显示该菜单，0：不显示，1：显示")
    @JsonProperty("IsDisPlay")
    private Boolean display;

    /**
     * 子菜单列表
     */
    @ApiModelProperty(value = "子菜单列表")
    @JsonProperty("ChildMenuList")
    private List<MenuDataDTO> childs;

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

    public Boolean getDisplay() {
        return display;
    }

    public void setDisplay(Boolean display) {
        this.display = display;
    }

    public List<MenuDataDTO> getChilds() {
        return childs;
    }

    public void setChilds(List<MenuDataDTO> childs) {
        this.childs = childs;
    }
}
