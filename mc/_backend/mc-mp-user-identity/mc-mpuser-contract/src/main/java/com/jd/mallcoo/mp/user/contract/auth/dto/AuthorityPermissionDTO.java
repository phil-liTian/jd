package com.jd.mallcoo.mp.user.contract.auth.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 16:22
 */
@Data
public class AuthorityPermissionDTO {

    /**
     * 站点ID
     */
    @JsonProperty("SiteID")
    private long siteId;

    /**
     * 权限点集合
     */
    @JsonProperty("PermissionNameList")
    private List<String> permissionNameList;
}
