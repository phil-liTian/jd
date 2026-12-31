package com.jd.mallcoo.crm.mp.domain;

import java.util.List;

/**
 * 升降级规则通用条件
 *
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
public class GradeChangeAvailableCondition {
    /**
     * 条件名称
     */
    private String name;

    /**
     * 条件值
     */
    private Integer value;

    /**
     * 子条件
     */
    private List<GradeChangeAvailableCondition> children;

    public GradeChangeAvailableCondition() {
    }

    public GradeChangeAvailableCondition(String name, Integer value, List<GradeChangeAvailableCondition> children) {
        this.name = name;
        this.value = value;
        this.children = children;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getValue() {
        return value;
    }

    public void setValue(Integer value) {
        this.value = value;
    }

    public List<GradeChangeAvailableCondition> getChildren() {
        return children;
    }

    public void setChildren(List<GradeChangeAvailableCondition> children) {
        this.children = children;
    }
}
