package com.jd.mallcoo.mp.user.contract.auth.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 16:26
 */
@Data
public class AuthorityDTO {
    /**
     * 权限ID
     */
    @JsonProperty("ID")
    private long id;

    /**
     * 站点ID
     */
    @JsonProperty("SiteID")
    private long siteId;

    /**
     * 权限名称
     */
    @JsonProperty("Name")
    private String name;
}
