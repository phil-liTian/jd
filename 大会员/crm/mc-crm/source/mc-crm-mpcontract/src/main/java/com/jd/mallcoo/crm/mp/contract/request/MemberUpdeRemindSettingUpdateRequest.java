package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import java.util.List;

/**
 * 会员升降级预提醒规则设置参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-09
 */
@ApiModel("会员升降级预提醒规则设置参数")
public class MemberUpdeRemindSettingUpdateRequest {
    /**
     * 主键
     */
    @Min(0)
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
    @InList(value = {0, 1})
    @ApiModelProperty(value = "升级提醒开关 0:否|1:是")
    private Integer upRemindSwitch;

    /**
     * 降级提醒开关 0:否|1:是
     */
    @InList(value = {0, 1})
    @ApiModelProperty(value = "降级提醒开关 0:否|1:是")
    private Integer deRemindSwitch;

    /**
     * 升级预提醒规则设置集合
     */
    @ApiModelProperty(value = "升级预提醒规则设置集合")
    private List<MemberUpRemindRuleRequest> upRemindRuleList;

    /**
     * 降级预提醒规则设置集合
     */
    @ApiModelProperty(value = "降级预提醒规则设置集合")
    private List<MemberDeRemindRuleRequestResponse> deRemindRuleList;

    /**
     * 降保级提醒设置参数
     * */
    @ApiModelProperty(value = "降级提醒设置参数")
    private  MemberGradingMessageSettingRequest memberDeMessageSettingRequest;

    /**
     * 保级提醒设置参数
     * */
    @ApiModelProperty(value = "保级提醒设置参数")
    private  MemberGradingMessageSettingRequest memberGradingMessageSettingRequest;

    public MemberGradingMessageSettingRequest getMemberDeMessageSettingRequest() {
        return memberDeMessageSettingRequest;
    }

    public void setMemberDeMessageSettingRequest(MemberGradingMessageSettingRequest memberDeMessageSettingRequest) {
        this.memberDeMessageSettingRequest = memberDeMessageSettingRequest;
    }

    public MemberGradingMessageSettingRequest getMemberGradingMessageSettingRequest() {
        return memberGradingMessageSettingRequest;
    }

    public void setMemberGradingMessageSettingRequest(MemberGradingMessageSettingRequest memberGradingMessageSettingRequest) {
        this.memberGradingMessageSettingRequest = memberGradingMessageSettingRequest;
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

    public List<MemberUpRemindRuleRequest> getUpRemindRuleList() {
        return upRemindRuleList;
    }

    public void setUpRemindRuleList(List<MemberUpRemindRuleRequest> upRemindRuleList) {
        this.upRemindRuleList = upRemindRuleList;
    }

    public List<MemberDeRemindRuleRequestResponse> getDeRemindRuleList() {
        return deRemindRuleList;
    }

    public void setDeRemindRuleList(List<MemberDeRemindRuleRequestResponse> deRemindRuleList) {
        this.deRemindRuleList = deRemindRuleList;
    }
}
