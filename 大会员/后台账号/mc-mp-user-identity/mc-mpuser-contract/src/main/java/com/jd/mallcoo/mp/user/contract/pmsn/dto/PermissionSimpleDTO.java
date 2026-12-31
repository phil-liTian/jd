package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 权限简单类，只包含必须字段，用于被角色嵌套，不包含创建时间等字段，减少不必要的数据传输
 *
 * @author damon
 * @date 2020-08-16
 */
@Data
public class PermissionSimpleDTO {

    /**
     * 权限id
     */
    @JsonProperty("ID")
    private long id;

    /**
     * 权限名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 权限所属的站点id
     */
    @JsonProperty("SiteID")
    private long siteId;
}
