package com.jd.mallcoo.mp.user.contract.pmsn;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MenuDTO;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * 基于SysMenu生成的旧站点兼容菜单响应。
 */
@Data
public class GetSysMenuFrameResponse {

    /**
     * 平台AppID。
     */
    @JsonProperty("AppID")
    private Integer appId;

    /**
     * 调用站点ID。
     */
    @JsonProperty("SiteID")
    private Integer siteId;

    /**
     * 平台名称，来源于SysApp.APPName。
     * 保留旧接口的PlatFromName字段拼写。
     */
    @JsonProperty("PlatFromName")
    private String platformName;

    /**
     * 菜单列表，兼容旧接口的节点结构。
     */
    @JsonProperty("MenuList")
    private List<MenuDTO> menuList = new ArrayList<>();

    /**
     * 旧站点菜单布局层级：默认2，存在第三层及以上菜单时为3。
     */
    @JsonProperty("Level")
    private Integer level = 2;
}
