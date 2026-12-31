package com.jd.mallcoo.crm.mp.domain;

import java.util.List;

/**
 * 项目列表分页查询参数类
 *
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
public class ProjectSimplePageParam extends PageParam {
    /**
     * 关键字，包含项目id、项目名称、项目英文名称
     */
    private String keyword;
    /**
     * 项目类型
     */
    private Integer projectType;
    /**
     * 是否是测试
     */
    private Integer isTest;
    /**
     * 状态
     */
    private Integer bizStatus;

    /**
     * 当前用户可用的项目id列表
     */
    private List<Long> availableProjectIds;

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public Integer getProjectType() {
        return projectType;
    }

    public void setProjectType(Integer projectType) {
        this.projectType = projectType;
    }

    public Integer getIsTest() {
        return isTest;
    }

    public void setIsTest(Integer isTest) {
        this.isTest = isTest;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public List<Long> getAvailableProjectIds() {
        return availableProjectIds;
    }

    public void setAvailableProjectIds(List<Long> availableProjectIds) {
        this.availableProjectIds = availableProjectIds;
    }
}
