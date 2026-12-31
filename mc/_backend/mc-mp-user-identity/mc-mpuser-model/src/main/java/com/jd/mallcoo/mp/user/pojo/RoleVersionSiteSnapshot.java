package com.jd.mallcoo.mp.user.pojo;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 角色版本中的站点快照
 *
 * @Date: 2026/10/08
 */
@Data
public class RoleVersionSiteSnapshot {

    /**
     * 站点ID
     */
    @Field("ID")
    private int id;

    /**
     * 站点名称
     */
    @Field("Name")
    private String name;
}
