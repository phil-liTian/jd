package com.jd.mallcoo.crm.mp.domain;

import com.baomidou.mybatisplus.annotation.TableField;

import java.time.LocalDateTime;

public class MemberGradingMessageSettingParam {

    /**
     * 集团ID from group id
     */
    private Long groupId;

    /**
     * 会员池ID
     */
    private Long memberPoolId;

    /**
     * 升降类型
     */
    private Integer gradeType;

    /**
     * 发消息开关 0:否|1:是
     */
    private Integer messageSwitch;

    /**
     * 发送时间（时间部分）
     */
    private LocalDateTime times;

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

    public Integer getGradeType() {
        return gradeType;
    }

    public void setGradeType(Integer gradeType) {
        this.gradeType = gradeType;
    }

    public Integer getMessageSwitch() {
        return messageSwitch;
    }

    public void setMessageSwitch(Integer messageSwitch) {
        this.messageSwitch = messageSwitch;
    }

    public LocalDateTime getTimes() {
        return times;
    }

    public void setTimes(LocalDateTime times) {
        this.times = times;
    }

}
