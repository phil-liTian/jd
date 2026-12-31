package com.jd.mallcoo.crm.mp.domain;


/**
 * @author yuanchengman
 * @date 2023-02-15
 */
public class GetGradeCommentConfigListParam extends PageParam {

    /**
     * groupId
     */
    private Long groupId;
    /**
     * 会员池Id
     */
    private Long memberPoolId;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }
}
