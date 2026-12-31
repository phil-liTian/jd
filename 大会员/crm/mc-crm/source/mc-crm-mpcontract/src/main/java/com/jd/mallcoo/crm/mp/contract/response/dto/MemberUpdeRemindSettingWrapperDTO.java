package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.mp.contract.request.MemberDeRemindRuleRequestResponse;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-15
 */
public class MemberUpdeRemindSettingWrapperDTO {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;

    /**
     * 集团ID from group id
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 会员池ID from businesspool id
     */
    @ApiModelProperty(value = "会员池ID")
    private Long businessPoolId;

    /**
     * 升级提醒开关 0:否|1:是
     */
    @ApiModelProperty(value = "升级提醒开关 0:否|1:是")
    private Integer upRemindSwitch;

    /**
     * 降级提醒开关 0:否|1:是
     */
    @ApiModelProperty(value = "降级提醒开关 0:否|1:是")
    private Integer deRemindSwitch;

    /**
     * 升级预提醒规则设置集合
     */
    @ApiModelProperty(value = "升级预提醒规则设置集合")
    private List<MemberUpRemindRuleDTO> upRemindRuleList;

    /**
     * 降级预提醒规则设置集合
     */
    @ApiModelProperty(value = "降级预提醒规则设置集合")
    private List<MemberDeRemindRuleRequestResponse> deRemindRuleList;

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

    public Long getBusinessPoolId() {
        return businessPoolId;
    }

    public void setBusinessPoolId(Long businessPoolId) {
        this.businessPoolId = businessPoolId;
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

    public List<MemberUpRemindRuleDTO> getUpRemindRuleList() {
        return upRemindRuleList;
    }

    public void setUpRemindRuleList(List<MemberUpRemindRuleDTO> upRemindRuleList) {
        this.upRemindRuleList = upRemindRuleList;
    }

    public List<MemberDeRemindRuleRequestResponse> getDeRemindRuleList() {
        return deRemindRuleList;
    }

    public void setDeRemindRuleList(List<MemberDeRemindRuleRequestResponse> deRemindRuleList) {
        this.deRemindRuleList = deRemindRuleList;
    }
}
