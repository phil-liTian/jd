package com.jd.mallcoo.mp.user.pojo;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 角色版本中的权限点快照
 *
 * @Date: 2026/10/08
 */
@Data
public class RoleVersionPermissionSnapshot {

    /**
     * 权限点ID
     */
    @Field("ID")
    private long id;

    /**
     * 所属站点ID
     */
    @Field("SiteID")
    private int siteId;

    /**
     * 父权限点ID
     */
    @Field("ParentID")
    private Long parentId;

    /**
     * 权限点名称
     */
    @Field("Name")
    private String name;

    /**
     * 权限点描述
     */
    @Field("Desc")
    private String desc;
}
