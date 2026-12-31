
package com.jd.mallcoo.invitelease.service.contract.model;

/**
 * 邀请奖励规则模型
 */
public class InviteRewardRuleModelDTO {
    private String inviteRewardRuleNo;
    private Integer invitingCount;
    private Integer rewardUpperLimit;

    // Getters and Setters
    public String getInviteRewardRuleNo() { return inviteRewardRuleNo; }
    public void setInviteRewardRuleNo(String inviteRewardRuleNo) { this.inviteRewardRuleNo = inviteRewardRuleNo; }
    
    public Integer getInvitingCount() { return invitingCount; }
    public void setInvitingCount(Integer invitingCount) { this.invitingCount = invitingCount; }
    
    public Integer getRewardUpperLimit() { return rewardUpperLimit; }
    public void setRewardUpperLimit(Integer rewardUpperLimit) { this.rewardUpperLimit = rewardUpperLimit; }
}