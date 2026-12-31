package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 角色简单字段类，用于列表展示
 *
 * @author damon
 * @date 2020-08-16
 */
@Data
public class RoleSimpleDTO {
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
     * 记录创建者用户名
     */
    private String cmsUserName;

    /**
     * 记录创建时间
     */
    @JsonFormat(pattern="yyyy-MM-dd HH:mm:ss",timezone="GMT+8")
    private LocalDateTime createTime;
}
