package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.mp.contract.request.MemberDeRemindRuleRequestResponse;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 会员升降级预提醒设置返回信息
 *
 * @author YUANCHENGMAN
 * @date 2020-09-09
 */
@ApiModel("会员升降级预提醒设置返回信息")
public class MemberUpdeRemindSettingDTO {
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
    private Long memberPoolId;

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
    /**
     * 降级预提醒设置
     * */
    @ApiModelProperty(value = "降级预提醒设置")
    private MemberGradingMessageSettingDTO memberDeMessageSettingDTO;

    /**
     * 保级预提醒设置
     * */
    @ApiModelProperty(value = "保级预提醒设置")
    private MemberGradingMessageSettingDTO memberGradingMessageSettingDTO;

    public MemberGradingMessageSettingDTO getMemberDeMessageSettingDTO() {
        return memberDeMessageSettingDTO;
    }

    public void setMemberDeMessageSettingDTO(MemberGradingMessageSettingDTO memberDeMessageSettingDTO) {
        this.memberDeMessageSettingDTO = memberDeMessageSettingDTO;
    }

    public MemberGradingMessageSettingDTO getMemberGradingMessageSettingDTO() {
        return memberGradingMessageSettingDTO;
    }

    public void setMemberGradingMessageSettingDTO(MemberGradingMessageSettingDTO memberGradingMessageSettingDTO) {
        this.memberGradingMessageSettingDTO = memberGradingMessageSettingDTO;
    }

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
