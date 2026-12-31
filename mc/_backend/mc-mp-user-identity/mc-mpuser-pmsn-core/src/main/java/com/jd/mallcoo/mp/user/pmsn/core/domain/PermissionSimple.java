package com.jd.mallcoo.mp.user.pmsn.core.domain;

import lombok.Data;

/**
 * 权限简单类，只包含部分字段
 *
 * @author damon
 * @date 2020-08-19
 */
@Data
public class PermissionSimple {

    /**
     * 站点Id
     */
    private int siteId;
    /**
     * 权限id
     */
    private long id;

    /**
     * 父权限id
     */
    private Long parentId;

    /**
     * 权限名称
     */
    private String name;

    /**
     * 描述
     */
    private String desc;
}
