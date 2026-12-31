package com.jd.mallcoo.crm.mp.domain;

import com.baomidou.mybatisplus.annotation.TableField;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-27
 */
public class CategoryInsertParam {
    /**
     * 集团ID
     */
    private Long groupId;

    /**
     * 项目ID
     */
    private Long projectId;
    /**
     * 父业态code
     */
    private Integer parentId;
    /**
     * 业态名称
     */
    private String name;
    /**
     * 外部系统业态ID
     */
    private String thirdCategoryId;


    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Integer getParentId() {
        return parentId;
    }

    public void setParentId(Integer parentId) {
        this.parentId = parentId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getThirdCategoryId() {
        return thirdCategoryId;
    }

    public void setThirdCategoryId(String thirdCategoryId) {
        this.thirdCategoryId = thirdCategoryId;
    }
}
