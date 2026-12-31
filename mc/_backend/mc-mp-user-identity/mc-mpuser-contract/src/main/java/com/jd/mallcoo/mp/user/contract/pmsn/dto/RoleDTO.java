package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

import java.util.List;

/**
 * 角色返回类
 *
 * @author damon
 * @date 2020-08-19
 */
@Data
public class RoleDTO {

    /**
     * 角色id
     */
    private long id;

    /**
     * 角色名称
     */
    private String name;

    /**
     * 描述
     */
    private String desc;

    /**
     * 角色类型枚举
     */
    private int roleType;

    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 商场名称
     */
    private String mallName;

    /**
     * 集团id
     */
    private Long groupId;

    /**
     * 集团名称
     */
    private String groupName;

    /**
     * 自定义角色的用户id
     */
    private Long cmsUserId;

    /**
     * 自定义角色的用户名称
     */
    private String cmsUserName;

    /**
     * 角色当前版本号，还原角色版本时作为 expectedVersion 传入
     */
    private int version;

    /**
     * 权限列表
     */
    private List<RolePermissionDTO> permissions;

}
