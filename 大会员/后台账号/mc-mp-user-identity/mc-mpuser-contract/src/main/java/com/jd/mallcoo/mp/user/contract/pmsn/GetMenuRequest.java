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
}
