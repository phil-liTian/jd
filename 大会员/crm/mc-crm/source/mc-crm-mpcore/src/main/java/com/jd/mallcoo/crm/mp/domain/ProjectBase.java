package com.jd.mallcoo.crm.mp.domain;

/**
 * 项目简单类
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
public class ProjectBase {
    /**
     * 项目id
     */
    private Long id;

    /**
     * 项目名称
     */
    private String name;

    /**
     * 积分池ID
     */
    private Long bonusPoolId;

    /**
     * 会员池id
     */
    private Long memberPoolId;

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

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }
}
