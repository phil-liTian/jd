package com.jd.mallcoo.open.api.web.model.mp.v3;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 权限信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class PermissionModel {

    /**
     * ID
     */
    private Long id;

    /**
     * 站点ID
     */
    private Long siteID;

    /**
     * 父权限ID
     */
    private Long parentID;

    /**
     * 权限名称
     */
    private String name;

    /**
     * 描述
     */
    private String desc;

    /**
     * 更新日期(数据同步依赖字段)
     */
    private Date updateTime;

    /**
     * 状态
     */
    private Integer status;
}
