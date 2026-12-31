package com.jd.mallcoo.crm.mp.domain;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 积分池列表分页Domain
 * @author gelian
 * @date 2020/9/7 15:55
 */
public class BonusPoolPageParam extends PageParam {

    /**
     * 集团id
     */
    private Long groupId;

    /**
     * 积分池ID集合
     */
    private List<Long> ids;

    /**
     * 积分池名称
     */
    private String name;

    /**
     * 项目ID
     */
    private Integer projectId;



    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getProjectId() {
        return projectId;
    }

    public void setProjectId(Integer projectId) {
        this.projectId = projectId;
    }

    public List<Long> getIds() {
        return this.ids;
    }

    public void setIds(List<Long> ids) {
        this.ids = ids;
    }
}
