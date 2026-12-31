package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.time.LocalTime;

@ApiModel("降保级预提醒设置")
public class MemberGradingMessageSettingDTO {

    /**
     * 主键
     */
    @ApiModelProperty("主键")
    private Long id;

    /**
     * 集团ID from group id
     */
    @ApiModelProperty("集团ID")
    private Long groupId;

    /**
     * 会员池ID
     */
    @ApiModelProperty("会员池ID")
    private Long memberPoolId;

    /**
     * 发消息开关 0:否|1:是
     */
    @ApiModelProperty("发消息开关 0:否|1:是")
    private Integer messageSwitch;

    /**
     * 发送时间（时间部分）
     */
    @ApiModelProperty("发送时间（时间部分）")
    private LocalTime times;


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
