package com.jd.mallcoo.custom;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 角色条目
 */
@Data
public class RoleItem {

    /**
     * 角色ID
     */
    @Field("RoleID")
    private long roleID;

    /**
     * 角色名称
     */
    @Field("RoleName")
    private String roleName;

    /**
     * 角色类型
     *
     * <p>枚举类型: RoleType</p>
     * <p>枚举值: 1-集团角色, 2-商场角色</p>
     */
    @Field("RoleType")
    private Integer roleType;
}
