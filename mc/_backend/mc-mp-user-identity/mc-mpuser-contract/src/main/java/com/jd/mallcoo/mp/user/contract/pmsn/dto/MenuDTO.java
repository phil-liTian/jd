package com.jd.mallcoo.mp.user.contract.pmsn.dto;


import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * 菜单
 *
 * @auth xyy
 * @date 2020-09-12
 */
@Data
public class MenuDTO {
    /**
     * 菜单ID，自定义，用于排序
     */
    @JsonProperty("ID")
    private int id;
    /**
     * 菜单名称
     */
    @JsonProperty("Title")
    private String title;
    /**
     * 菜单图标
     */
    @JsonProperty("Icon")
    private String icon = "";
    /**
     * 菜单权限
     */
    @JsonProperty("PermissionName")
    private String permissionName;
    /**
     * 菜单跳转地址
     */
    @JsonProperty("Url")
    private String url;
    /**
     * 菜单高亮关联页面列表，按menu2规则从SysMenu.ChildUrl拆分。
     */
    @JsonProperty("NetChildUrlList")
    private List<String> netChildUrlList;
    /**
     * 站点ID
     */
    @JsonProperty("SiteID")
    private String siteId;
    /**
     * 是否显示
     */
    @JsonProperty("IsDisPlay")
    private Boolean display;
    /**
     * 何处打开页面  _self：当前页打开 | _blank：新开页面打开
     */
    @JsonProperty("Target")
    private String target;
    /**
     * 分组ID,兼容旧站点规则
     */
    @JsonProperty("GroupID")
    private String groupId;
    /**
     * 子菜单
     */
    @JsonProperty("ChildMenuList")
    private List<MenuDTO> childMenuList;

}
