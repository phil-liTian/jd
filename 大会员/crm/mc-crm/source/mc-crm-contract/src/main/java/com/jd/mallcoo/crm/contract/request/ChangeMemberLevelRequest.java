package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2021-03-19
 */
@ApiModel
public class ChangeMemberLevelRequest {
    /**
     * 集团Id
     */
    @ApiModelProperty(value = "集团Id", required = true)
    @NotNull
    private Long groupId;
    /**
     * 项目Id
     */
    @ApiModelProperty(value = "项目Id", required = true)
    @NotNull
    private Long projectId;
    /**
     * 会员Id
     */
    @ApiModelProperty(value = "会员Id", required = true)
    @NotNull
    private Long memberId;
    /**
     * 会员等级Id
     */
    @ApiModelProperty(value = "会员等级Id", required = true)
    @NotNull
    private Long memberCardConfigId;
    /**
     * 是否需要触发升级计算，默认为否。
     */
    @ApiModelProperty(value = "是否需要触发升级计算，默认为否", required = false)
    private boolean triggerUpDeTask;

    /**
     * 操作人Id
     */
    @ApiModelProperty(value = "操作人Id", required = true)
    @NotNull
    private Long operatorId;

    /**
     * 操作人名称
     */
    @ApiModelProperty(value = "操作人名称", required = true)
    @NotBlank
    private String operatorName;

    /**
     * 调整会员等级的备注
     */
    @ApiModelProperty(value = "调整会员等级的备注，限制150个字符", required = false)
    @Length(max = 150)
    private String remark;

    /**
     * 修改等级业务类型：1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他
     */
    @ApiModelProperty("修改等级业务类型：1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他")
    private Integer businessType;

    /**
     * 业务名称：自动升级：积分、消费、成长值，当为手动调整的时候则有：MP后台、CRM后台、开放平台，无法归类的为：其他，业务名称可自定义
     */
    @ApiModelProperty("业务名称：自动升级：积分、消费、成长值，当为手动调整的时候则有：MP后台、CRM后台、开放平台，无法归类的为：其他，业务名称可自定义")
    private String businessName;

    /**
     * 业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填
     */
    @ApiModelProperty("业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填")
    private String businessParameter;

    public Integer getBusinessType() {
        return businessType;
    }

    public void setBusinessType(Integer businessType) {
        this.businessType = businessType;
    }

    public String getBusinessName() {
        return businessName;
    }

    public void setBusinessName(String businessName) {
        this.businessName = businessName;
    }

    public String getBusinessParameter() {
        return businessParameter;
    }

    public void setBusinessParameter(String businessParameter) {
        this.businessParameter = businessParameter;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }

    public Long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }

    public boolean isTriggerUpDeTask() {
        return triggerUpDeTask;
    }

    public void setTriggerUpDeTask(boolean triggerUpDeTask) {
        this.triggerUpDeTask = triggerUpDeTask;
    }

    public Long getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(Long operatorId) {
        this.operatorId = operatorId;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
