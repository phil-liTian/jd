package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.Member;

import java.math.BigDecimal;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
public class MemberWrapper extends Member {
    /**
     * 黑名单或白名单
     */
    private Integer blackOrWhite;

    /**
     * 会员池名称
     */
    private String memberPoolName;

    /**
     * 项目名称
     */
    private String projectName;

    /**
     * 可用积分
     */
    private BigDecimal bonus;


    public Integer getBlackOrWhite() {
        return blackOrWhite;
    }

    public void setBlackOrWhite(Integer blackOrWhite) {
        this.blackOrWhite = blackOrWhite;
    }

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
