package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalTime;

@ApiModel("降保级提醒设置参数")
public class MemberGradingMessageSettingRequest {
    /**
     * 集团ID from group id
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 会员池ID from businesspool id
     */
    @ApiModelProperty(value = "会员池ID")
    private Long memberPoolId;

    /**
     * 升级提醒开关 0:否|1:是
     */
    @InList(value = {0, 1})
    @ApiModelProperty(value = "开关 0:否|1:是")
    private Integer messageSwitch;
    /**
     * 降级时间
     */
    @ApiModelProperty(value = "发送时间（时间部分）")
    private LocalTime times;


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

    public Integer getMessageSwitch() {
        return messageSwitch;
    }

    public void setMessageSwitch(Integer messageSwitch) {
        this.messageSwitch = messageSwitch;
    }

    public LocalTime getTimes() {
        return times;
    }

    public void setTimes(LocalTime times) {
        this.times = times;
    }


}
