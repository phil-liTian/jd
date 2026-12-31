package com.jd.mallcoo.crm.mp.domain;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
public class OrganizeSimplePageParam extends PageParam {
    /**
     * 查询关键字
     */
    private String keyword;
    /**
     * 包含的项目id
     */
    private Long projectId;
    /**
     * 状态
     */
    private Integer bizStatus;
    /**
     * 是否是空集团，0：否，1：是，2：全部。
     */
    @NotNull
    private Integer isEmpty;

    /**
     * 当前用户可用的集团id列表
     */
    private List<Long> availableGroupIds;

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getIsEmpty() {
        return isEmpty;
    }

    public void setIsEmpty(Integer isEmpty) {
        this.isEmpty = isEmpty;
    }

    public List<Long> getAvailableGroupIds() {
        return availableGroupIds;
    }

    public void setAvailableGroupIds(List<Long> availableGroupIds) {
        this.availableGroupIds = availableGroupIds;
    }
}
