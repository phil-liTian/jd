package com.jd.mallcoo.mp.user.contract.pmsn.dto;

/**
 *
 */

import lombok.Data;

@Data
public class RoleCheckDto {
    /**
     * 角色id
     */
    private long id;

    /**
     * 角色名称
     */
    private String name;

    /**
     * 角色描述
     */
    private String desc;
    /**
     * 角色类型枚举
     */
    private int roleType;

    /**
     * 所属商场
     */
    private Long mallId;

    /**
     * 商场名称
     */
    private String mallName;

    /**
     * 所属集团
     */
    private Long groupId;

    /**
     * 集团名称
     */
    private String groupName;
    /**
     * 是否选中
     */
    private boolean check;
    /**
     * 是否可操作
     */
    private  boolean enable;
}