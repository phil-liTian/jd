package com.jd.mallcoo.mp.user.contract.pmsn;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MenuDTO;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * 商场基础信息请求参数
 *
 * @auth xyy
 * @date 2020-09-12
 */
@Data
public class GetMenuResponse {
    /**
     * 平台AppID
     */
    @JsonProperty("AppID")
    private int appId;
    /**
     * 站点ID
     */
    @JsonProperty("SiteID")
    private int siteId;
    /**
     * 平台名称
     */
    @JsonProperty("PlatFromName")
    private String platformName;
    /**
     * 菜单列表
     */
    @JsonProperty("MenuList")
    private List<MenuDTO> menuList;

    public GetMenuResponse() {
        menuList = new ArrayList<>();
    }
}
