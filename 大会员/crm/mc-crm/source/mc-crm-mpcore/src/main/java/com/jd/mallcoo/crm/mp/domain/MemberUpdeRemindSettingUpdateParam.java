package com.jd.mallcoo.crm.mp.domain;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-09
 */
public class MemberUpdeRemindSettingUpdateParam {
    /**
     * 主键
     */
    private Long id;
    /**
     * 集团ID from group id
     */
    private Long groupId;

    /**
     * 会员池ID from businesspool id
     */
    private Long memberPoolId;

    /**
     * 升级提醒开关 0:否|1:是
     */
    private Integer upRemindSwitch;

    /**
     * 降级提醒开关 0:否|1:是
     */
    private Integer deRemindSwitch;

    /**
     * 升级预提醒规则设置集合
     */
    private List<MemberUpRemindRule> upRemindRuleList;

    /**
     * 降级预提醒规则设置集合
     */
    private List<MemberDeRemindRule> deRemindRuleList;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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

    public Integer getUpRemindSwitch() {
        return upRemindSwitch;
    }

    public void setUpRemindSwitch(Integer upRemindSwitch) {
        this.upRemindSwitch = upRemindSwitch;
    }

    public Integer getDeRemindSwitch() {
        return deRemindSwitch;
    }

    public void setDeRemindSwitch(Integer deRemindSwitch) {
        this.deRemindSwitch = deRemindSwitch;
    }

    public List<MemberUpRemindRule> getUpRemindRuleList() {
        return upRemindRuleList;
    }

    public void setUpRemindRuleList(List<MemberUpRemindRule> upRemindRuleList) {
        this.upRemindRuleList = upRemindRuleList;
    }

    public List<MemberDeRemindRule> getDeRemindRuleList() {
        return deRemindRuleList;
    }

    public void setDeRemindRuleList(List<MemberDeRemindRule> deRemindRuleList) {
        this.deRemindRuleList = deRemindRuleList;
    }
}
