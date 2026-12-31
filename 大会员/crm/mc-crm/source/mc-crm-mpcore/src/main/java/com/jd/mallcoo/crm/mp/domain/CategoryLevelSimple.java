package com.jd.mallcoo.crm.mp.domain;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-28
 */
public class CategoryLevelSimple {
    /**
     * 业态Id
     */
    private Long id;

    /**
     * 业态编码
     */
    private Integer code;

    /**
     * 业态名
     */
    private String name;

    /**
     * 子业态列表
     */
    private List<CategoryLevelSimple> children;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<CategoryLevelSimple> getChildren() {
        return children;
    }

    public void setChildren(List<CategoryLevelSimple> children) {
        this.children = children;
    }
}
