package com.jd.mallcoo.mp.user.pojo;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 角色版本快照
 * <p>
 * 保存某一次变更完成后的角色全量状态，还原时以此为准。
 *
 * @Date: 2026/10/08
 */
@Data
public class RoleVersionSnapshot {

    /**
     * 角色类型
     */
    @Field("RoleType")
    private int roleType;

    /**
     * 角色名称
     */
    @Field("Name")
    private String name;

    /**
     * 角色描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 集团ID
     */
    @Field("GroupID")
    private Long groupId;

    /**
     * 集团名称
     */
    @Field("GroupName")
    private String groupName;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallId;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 站点ID集合
     */
    @Field("SiteIDs")
    private List<Integer> siteIds;

    /**
     * 站点快照
     */
    @Field("Sites")
    private List<RoleVersionSiteSnapshot> sites;

    /**
     * 权限点ID集合，还原时以此为准
     */
    @Field("PermissionIDs")
    private List<Long> permissionIds;

    /**
     * 权限点快照
     */
    @Field("Permissions")
    private List<RoleVersionPermissionSnapshot> permissions;
}
