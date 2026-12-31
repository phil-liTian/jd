package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.ArrayList;
import java.util.List;

/**
 * @author zzc
 * 会员升降级规则
 */
@ApiModel(value="会员升降级规则")
public class GradeChangeRuleDTO {

    @ApiModelProperty(value = "项目Id")
    private Long projectId;

    @ApiModelProperty(value = "升降级类型")
    private Integer gradeType;

    @ApiModelProperty(value = "当前卡类型")
    private Long currentMemberCardConfigId;

    @ApiModelProperty(value = "当前卡类型title")
    private String currentMemberCardConfigTitle;

    @ApiModelProperty(value = "目标卡类型")
    private Long positionMemberCardConfigId;

    @ApiModelProperty(value = "目标卡类型title")
    private String positionMemberCardConfigTitle;

    @ApiModelProperty(value = "目标会员卡等级 [0~10 数字越大等级越高]")
    private Integer positionCardLevel;

    @ApiModelProperty(value = "升降级规则条件集合")
    private List<GradeConditionDTO> gradeConditionList;

    /**
     * 条件类型，1代表“或”，2代表“且”
     */
    @ApiModelProperty(value = "条件类型，1代表“或”，2代表“且”")
    private Integer conditionType;

    public GradeChangeRuleDTO() {
        this.gradeConditionList = new ArrayList<>();
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Integer getGradeType() {
        return gradeType;
    }

    public void setGradeType(Integer gradeType) {
        this.gradeType = gradeType;
    }

    public Long getCurrentMemberCardConfigId() {
        return currentMemberCardConfigId;
    }

    public void setCurrentMemberCardConfigId(Long currentMemberCardConfigId) {
        this.currentMemberCardConfigId = currentMemberCardConfigId;
    }

    public String getCurrentMemberCardConfigTitle() {
        return currentMemberCardConfigTitle;
    }

    public void setCurrentMemberCardConfigTitle(String currentMemberCardConfigTitle) {
        this.currentMemberCardConfigTitle = currentMemberCardConfigTitle;
    }

    public Long getPositionMemberCardConfigId() {
        return positionMemberCardConfigId;
    }

    public void setPositionMemberCardConfigId(Long positionMemberCardConfigId) {
        this.positionMemberCardConfigId = positionMemberCardConfigId;
    }

    public String getPositionMemberCardConfigTitle() {
        return positionMemberCardConfigTitle;
    }

    public void setPositionMemberCardConfigTitle(String positionMemberCardConfigTitle) {
        this.positionMemberCardConfigTitle = positionMemberCardConfigTitle;
    }

    public Integer getPositionCardLevel() {
        return positionCardLevel;
    }

    public void setPositionCardLevel(Integer positionCardLevel) {
        this.positionCardLevel = positionCardLevel;
    }

    public List<GradeConditionDTO> getGradeConditionList() {
        return gradeConditionList;
    }

    public void setGradeConditionList(List<GradeConditionDTO> gradeConditionList) {
        this.gradeConditionList = gradeConditionList;
    }

    public Integer getConditionType() {
        return conditionType;
    }

    public void setConditionType(Integer conditionType) {
        this.conditionType = conditionType;
    }
}
