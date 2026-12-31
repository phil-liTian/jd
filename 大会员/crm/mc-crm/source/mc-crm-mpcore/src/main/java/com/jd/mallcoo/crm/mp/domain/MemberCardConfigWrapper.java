package com.jd.mallcoo.crm.mp.domain;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-11
 */
public class MemberCardConfigWrapper {
    /**
     * 会员池id
     */
    private Long memberPoolId;
    /**
     * 会员池名称
     */
    private String memberPoolName;
    /**
     * 会员等级配置列表
     */
    private List<MemberCardConfigSimple> memberCardConfigs;

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }

    public List<MemberCardConfigSimple> getMemberCardConfigs() {
        return memberCardConfigs;
    }

    public void setMemberCardConfigs(List<MemberCardConfigSimple> memberCardConfigs) {
        this.memberCardConfigs = memberCardConfigs;
    }
}
