package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.Member;

import java.math.BigDecimal;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-11
 */
public class MemberDetail extends Member {
    /**
     * 会员池名称
     */
    private String memberPoolName;
    /**
     * 开卡来源项目名称
     */
    private String projectName;

    /**
     * 可用积分
     */
    private BigDecimal bonus;

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }
}
