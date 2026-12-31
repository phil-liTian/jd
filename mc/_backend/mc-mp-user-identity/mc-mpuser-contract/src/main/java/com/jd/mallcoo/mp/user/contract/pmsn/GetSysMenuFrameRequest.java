package com.jd.mallcoo.mp.user.contract.pmsn;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 基于SysMenu获取旧站点兼容菜单的请求参数。
 */
@Data
public class GetSysMenuFrameRequest {

    /**
     * 平台AppID，对应SysMenu和SysApp的APPID。
     */
    @JsonProperty("AppID")
    private Integer appId = 0;

    /**
     * 调用站点ID，不替代菜单节点的SiteIDList。
     */
    @JsonProperty("SiteID")
    private Integer siteId = 0;

    /**
     * 菜单版本号；指定商场时优先使用商场CRM配置。
     */
    @JsonProperty("Version")
    private String version;

    /**
     * 业务集团ID，用于替换URL中的{mgroupID}。
     * 与响应中用于菜单高亮的GroupID无关。
     */
    @JsonProperty("GroupID")
    private Long groupId = 0L;

    /**
     * 子集团ID，用于替换URL中的{subgroupID}。
     */
    @JsonProperty("SubGroupID")
    private Long subGroupId = 0L;

    /**
     * 商场ID，用于菜单筛选及替换URL中的{mallID}。
     */
    @JsonProperty("MallID")
    private Long mallId = 0L;

    /**
     * 商户ID，用于替换URL中的{shopID}。
     */
    @JsonProperty("ShopID")
    private Long shopId = 0L;
}
