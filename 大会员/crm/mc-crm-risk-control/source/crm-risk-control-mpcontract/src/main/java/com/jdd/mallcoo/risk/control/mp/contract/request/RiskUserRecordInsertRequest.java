package com.jdd.mallcoo.risk.control.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.framework.validators.annotation.IsMobile;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-08
 */
@ApiModel
public class RiskUserRecordInsertRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 项目id
     */
    @Min(0)
    @ApiModelProperty(value = "项目id", required = false)
    private Long projectId;
    /**
     * 用户id
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "用户id", required = true)
    private Long userId;
    /**
     * 手机号
     */
    @NotNull
//    @IsMobile
    @Length(max = 20)
    @ApiModelProperty(value = "手机号", required = true)
    private String mobile;
    /**
     * 操作类型，1：移入黑名单，2：移入白名单
     */
    @NotNull
    @InList(value = {1, 2})
    @ApiModelProperty(value = "操作类型，1：移入黑名单，2：移入白名单", required = true)
    private int operateType;
    /**
     * 操作备注
     */
    @Length(max = 150)
    @ApiModelProperty(value = "操作备注", required = true)
    private String remark;

    /**
     * 开始时间
     */

    @ApiModelProperty(value = "开始时间")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @ApiModelProperty(value = "结束时间")
    private LocalDateTime endTime;

    /**
     * 黑名单规则Id集合
     */
    @ApiModelProperty(value = "黑名单规则Id集合")
    private List<Long> ruleIds;

    public List<Long> getRuleIds() {
        return ruleIds;
    }

    public void setRuleIds(List<Long> ruleIds) {
        this.ruleIds = ruleIds;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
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

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public int getOperateType() {
        return operateType;
    }

    public void setOperateType(int operateType) {
        this.operateType = operateType;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
