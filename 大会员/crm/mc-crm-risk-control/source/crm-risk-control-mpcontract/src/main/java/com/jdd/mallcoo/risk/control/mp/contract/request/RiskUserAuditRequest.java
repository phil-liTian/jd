package com.jdd.mallcoo.risk.control.mp.contract.request;

/**
 * @author yuanchengman
 * @date 2020-12-08
 */

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;

@ApiModel
public class RiskUserAuditRequest {
    /**
     * id
     */
    @NotNull
    @ApiModelProperty(value = "id", required = true)
    private Long id;
    /**
     * 处理结果 0：未设置，1：暂不处置，2：标记为白名单，3：标记为黑名单
     */
    @NotNull
    @InList(value = {1, 2, 3})
    @ApiModelProperty(value = "处理结果 1：暂不处置，2：标记为白名单，3：标记为黑名单", required = true)
    private Integer processResult;

    /**
     * 处理备注
     */
    @Length(max = 500)
    @ApiModelProperty(value = "处理备注", required = true)
    private String processRemark;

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

    /**
     * 审核类型：1：仅处理当前记录，2：批量处理/批量处理本项目
     */
    @ApiModelProperty(value = "审核类型：1：仅处理当前记录，2：批量处理(全部)，3：批量处理本项目")
    private  Integer auditType;

    public Integer getAuditType() {
        return auditType;
    }

    public void setAuditType(Integer auditType) {
        this.auditType = auditType;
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

    public List<Long> getRuleIds() {
        return ruleIds;
    }

    public void setRuleIds(List<Long> ruleIds) {
        this.ruleIds = ruleIds;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getProcessResult() {
        return processResult;
    }

    public void setProcessResult(Integer processResult) {
        this.processResult = processResult;
    }

    public String getProcessRemark() {
        return processRemark;
    }

    public void setProcessRemark(String processRemark) {
        this.processRemark = processRemark;
    }
}
