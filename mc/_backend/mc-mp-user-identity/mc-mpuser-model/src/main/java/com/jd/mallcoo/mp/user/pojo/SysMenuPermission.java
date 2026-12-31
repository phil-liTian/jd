package com.jd.mallcoo.mp.user.pojo;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 菜单权限关联实体
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "SysMenuPermission")
public class SysMenuPermission extends EntityBase {

    @Field("MenuID")
    private Long menuId;

    @Field("RelatedPermissionID")
    private Long relatedPermissionId;

    @Field("PermissionName")
    private String permissionName;

    @Field("IsGroup")
    private Integer isGroup;

    @Field("ParentID")
    private Long parentId;

    @Field("SiteID")
    private Integer siteId;
}
