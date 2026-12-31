package com.jd.mallcoo.mp.user.pojo;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 权限实体
 *
 * @author damon
 * @date 2020-08-12
 */

@Data
@Document(collection = "Permission")
public class Permission extends EntityBase {

    /**
     * 站点id
     */
    @Field("SiteID")
    private int siteId;

    /**
     * 父权限id
     */
    @Field("ParentID")
    private Long parentId;

    /**
     * 权限名称
     */
    @Field("Name")
    private String name;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;
}
