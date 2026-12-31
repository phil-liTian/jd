package com.jd.mallcoo.crm.mp.domain;

/**
 * 更新项目业务池信息参数类
 *
 * @author YUANCHENGMAN
 * @date 2020-08-26
 */
public class ProjectPoolInfo {
    /**
     * 项目id
     */
    private Long id;

    /**
     * 会员池id
     */
    private Long memberPoolId;

    /**
     * 积分池id
     */
    private Long bonusPoolId;

    public ProjectPoolInfo(Long id, Long memberPoolId, Long bonusPoolId) {
        this.id = id;
        this.memberPoolId = memberPoolId;
        this.bonusPoolId = bonusPoolId;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }
}
