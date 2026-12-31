package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.crm.mp.contract.GradeConditionRequest;
import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 更新会员升降级规则参数
 *
 * @author YUANCHENGMAN
 * @date 2020-08-31
 */
@ApiModel(value = "更新会员升降级规则参数")
public class GradeChangeRuleUpdateRequest {
    /**
     * 会员升降级规则id
     */
    @Min(0)
    @ApiModelProperty(value = "会员升降级规则id")
    private Long id;

    /**
     * 集团ID from group id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团ID", required = true)
    private Long groupId;

    /**
     * 会员池ID from businesspool id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "会员池ID", required = true)
    private Long memberPoolId;

    /**
     * 升降级类型
     */
    @NotNull
    @InList(value = {0, 1})
    @ApiModelProperty(value = "升降级类型，1-升级,2-降级", allowableValues = "1,2", required = true)
    private Integer gradeType;

    /**
     * 当前卡等级
     */
    @NotNull
    @Min(-1)
    @ApiModelProperty(value = "当前卡等级id，不限时传-1", required = true)
    private Long currentMccId;

    /**
     * 目标卡等级
     */
    @NotNull
    @Min(-1)
    @ApiModelProperty(value = "目标卡等级id，不限时传-1", required = true)
    private Long positionMccId;

    /**
     * 条件列表
     */
    @ApiModelProperty(value = "条件列表")
    private List<GradeConditionRequest> conditions;

    /**
     * 条件类型，1代表“或”，2代表“且”
     */
    @InList(value = {1, 2})
    @ApiModelProperty("条件类型，1代表“或”，2代表“且”")
    private Integer conditionType;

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

    public List<GradeConditionRequest> getConditions() {
        return conditions;
    }

    public void setConditions(List<GradeConditionRequest> conditions) {
        this.conditions = conditions;
    }

    public Integer getConditionType() {
        return conditionType;
    }

    public void setConditionType(Integer conditionType) {
        this.conditionType = conditionType;
    }
}
