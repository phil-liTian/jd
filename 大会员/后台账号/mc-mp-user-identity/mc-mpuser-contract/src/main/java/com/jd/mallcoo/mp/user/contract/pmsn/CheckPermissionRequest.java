package com.jd.mallcoo.mp.user.contract.pmsn;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import javax.validation.constraints.NotBlank;

/**
 * 批量开户请求参数
 *
 * @auth xyy
 * @date 2020-09-11
 */
@Data
public class CheckPermissionRequest {

    /**
     * 权限点名称
     */
    @NotBlank(message = "请传入权限点名称")
    @JsonProperty("Permission")
    private String permission;

    /**
     * 站点ID
     */
    @JsonProperty("SiteID")
    private int siteId;
}
