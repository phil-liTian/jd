package com.jd.mallcoo.mp.user.contract.pmsn;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 惨淡信息请求参数
 *
 * @auth xyy
 * @date 2020-09-11
 */
@Data
public class GetMenuRequest {
    /**
     * 菜单AppID
     */
    @JsonProperty("AppID")
    private int appId;
    /**
     * 菜单站点ID
     */
    @JsonProperty("SiteID")
    private int siteId;
    /**
     * 菜单版本号
     */
    @JsonProperty("Version")
    private String version;
    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    private long groupId;
    /**
     * 子集团ID
     */
    @JsonProperty("SubGroupID")
    private long subGroupId;
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    private long shopId;
    /**
     * 企业品牌ID
     */
    @JsonProperty("CbId")
    private long cbId;
}
