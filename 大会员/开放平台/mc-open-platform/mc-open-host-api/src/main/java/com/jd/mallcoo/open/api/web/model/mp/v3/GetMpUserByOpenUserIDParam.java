package com.jd.mallcoo.open.api.web.model.mp.v3;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 通过用户ID获取用户信息接口参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetMpUserByOpenUserIDParam {

    /**
     * 用户在当前应用下的唯一标识(相当于用户ID)
     */
    @JsonProperty("OpenUserID")
    private String openUserID;

    /**
     * 开放平台用户Token
     */
    @JsonProperty("UserToken")
    private String userToken;

    /**
     * 权限点
     */
    @JsonProperty("PermissionName")
    private String permissionName;

    /**
     * 查询的站点
     */
    @JsonProperty("SiteID")
    private Integer siteID;
}
