package com.jd.mallcoo.mall.domain;

import com.jd.mallcoo.mall.enums.ResourceLevelEnum;
import lombok.Data;

/**
 * @author damon
 * @date 2020-08-17
 */
@Data
public class GroupSubGroupMallLevel {
    /**
     * 层级对应的id
     */
    private Long id;

    /**
     * 层级
     */
    private ResourceLevelEnum Level;

    /**
     * 父级id
     */
    private Long parentId;

    /**
     * 层级对应的名称
     */
    private String name;

    public GroupSubGroupMallLevel(Long id, ResourceLevelEnum level, Long parentId, String name) {
        this.id = id;
        this.Level = level;
        this.parentId = parentId;
        this.name = name;
    }
}
