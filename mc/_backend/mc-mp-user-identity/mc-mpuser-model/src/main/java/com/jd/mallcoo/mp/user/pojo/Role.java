package com.jd.mallcoo.mp.user.pojo;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 角色实体
 *
 * @author damon
 * @date 2020-08-12
 */
@Data
@Document(collection = "Role")
public class Role extends EntityBase {

    /**
     * 角色名称
     */
    @Field("Name")
    private String name;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 角色类型枚举
     */
    @Field("RoleType")
    private int roleType;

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
     * 集团id
     */
    @Field("MallGroupID")
    private Long groupId;

    /**
     * 集团名称
     */
    @Field("MallGroupName")
    private String groupName;

    /**
     * 自定义角色的用户id
     */
    @Field("CmsUserID")
    private Long cmsUserId;

    /**
     * 自定义角色的用户名称
     */
    @Field("CmsUserName")
    private String cmsUserName;

    /**
     * 权限列表
     */
    @Field("PermissionIDList")
    private List<Long> permissionIdList;

    /**
     * 站点列表
     */
    @Field("SiteIDList")
    private List<Integer> siteIds;

    /**
     * 菜单ID列表（带前缀"m_"）
     */
    @Field("MenuIDList")
    private List<String> menuIdList;

    /**
     * 应用ID列表（带前缀"app_"）
     */
    @Field("AppIDList")
    private List<String> appIdList;

    /**
     * 当前版本号，与最新一条 RoleVersion 的 Version 保持一致；存量数据无该字段时按 0 处理
     */
    @Field("Version")
    private int version;
}
