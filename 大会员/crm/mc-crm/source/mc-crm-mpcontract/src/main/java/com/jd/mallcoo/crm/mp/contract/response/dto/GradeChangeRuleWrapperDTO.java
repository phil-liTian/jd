package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 会员升降级规则
 *
 * @author YUANCHENGMAN
 * @date 2020-08-31
 */
@ApiModel(value = "会员升降级规则")
public class GradeChangeRuleWrapperDTO extends DTOBase {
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
     * 升降级类型
     */
    @ApiModelProperty(value = "升降级类型")
    private Integer gradeType;

    /**
     * 当前卡等级
     */
    @ApiModelProperty(value = "当前卡等级")
    private Long currentMccId;

    /**
     * 目标卡等级
     */
    @ApiModelProperty(value = "目标卡等级")
    private Long positionMccId;

    /**
     * 升降级条件列表
     */
    @ApiModelProperty(value = "升降级条件列表")
    private List<GradeConditionSimpleDTO> gradeConditions;

    /**
     * 条件类型，1代表“或”，2代表“且”
     */
    @ApiModelProperty("条件类型，1代表“或”，2代表“且”")
    private Integer conditionType;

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

    public Long getCurrentMccId() {
        return currentMccId;
    }

    public void setCurrentMccId(Long currentMccId) {
        this.currentMccId = currentMccId;
    }

    public Long getPositionMccId() {
        return positionMccId;
    }

    public void setPositionMccId(Long positionMccId) {
        this.positionMccId = positionMccId;
    }

    public List<GradeConditionSimpleDTO> getGradeConditions() {
        return gradeConditions;
    }

    public void setGradeConditions(List<GradeConditionSimpleDTO> gradeConditions) {
        this.gradeConditions = gradeConditions;
    }

    public Integer getConditionType() {
        return conditionType;
    }

    public void setConditionType(Integer conditionType) {
        this.conditionType = conditionType;
    }
}
