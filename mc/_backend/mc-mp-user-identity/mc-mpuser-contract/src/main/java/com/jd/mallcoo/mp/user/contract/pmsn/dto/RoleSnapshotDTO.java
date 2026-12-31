package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

import java.util.List;

/**
 * 角色版本中的角色基本信息
 *
 * @Date: 2026/10/08
 */
@Data
public class RoleSnapshotDTO {

    /**
     * 角色名称
     */
    private String name;

    /**
     * 角色描述
     */
    private String desc;

    /**
     * 角色类型
     */
    private int roleType;

    /**
     * 集团id
     */
    private Long groupId;

    /**
     * 集团名称
     */
    private String groupName;

    /**
     * 商场id
     */
    private Long mallId;

    /**
     * 商场名称
     */
    private String mallName;

    /**
     * 站点id集合
     */
    private List<Integer> siteIds;
}
