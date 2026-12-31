package com.jd.mallcoo.crm.mp.domain;

import java.util.List;

/**
 * 积分池基础DTO对象
 *
 * @author gelian
 * @date 2020/9/2 17:43
 */
public class BonusPoolSimple {
    /**
     * 业务池id
     */
    private Long id;

    /**
     * 业务池名称
     */
    private String name;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:删除
     */
    private Integer bizStatus;

    /**
     * 包含项目
     */
    private List<ProjectBase> projects;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public List<ProjectBase> getProjects() {
        return projects;
    }

    public void setProjects(List<ProjectBase> projects) {
        this.projects = projects;
    }
}
