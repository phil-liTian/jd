package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.MemberPoolConfig;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
public class MemberPoolConfigWrapper extends MemberPoolConfig {
    /**
     * 会员池名称
     */
    private String memberPoolName;

    /**
     * 会员池包含的项目列表
     */
    private List<ProjectBase> projects;

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }

    public List<ProjectBase> getProjects() {
        return projects;
    }

    public void setProjects(List<ProjectBase> projects) {
        this.projects = projects;
    }
}
