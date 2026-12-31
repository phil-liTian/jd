package com.jdd.mallcoo.risk.control.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.framework.validators.annotation.IsMobile;
import com.jdd.mallcoo.risk.control.common.PageParam;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
@ApiModel
public class RiskUserAuditHistoryPageRequest extends PageParam {
    /**
     * 集团ID
     */
    @Min(1)
    @ApiModelProperty(value = "集团ID", required = false)
    private Long groupId;

    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID", required = false)
    private Long projectId;

    /**
     * 手机号
     */
//    @IsMobile
    @Length(max = 20)
    @ApiModelProperty(value = "手机号", required = false)
    private String mobile;

    /**
     * 处理状态 0：未设置，1：待处理，2：已处理
     */
    @InList(value = {1, 2})
    @ApiModelProperty(value = "处理状态 1：待处理，2：已处理", required = false)
    private Integer processStatus;

    /**
     * 标记时间start
     */
    @ApiModelProperty(value = "标记时间start", required = false)
    private LocalDateTime riskTimeStart;

    /**
     * 标记时间end
     */
    @ApiModelProperty(value = "标记时间end", required = false)
    private LocalDateTime riskTimeEnd;

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID")
    private Long userId;

    /**
     * 不包含项目ID
     */
    @ApiModelProperty(value = "不包含项目ID")
    private Long notProjectId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getNotProjectId() {
        return notProjectId;
    }

    public void setNotProjectId(Long notProjectId) {
        this.notProjectId = notProjectId;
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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getProcessStatus() {
        return processStatus;
    }

    public void setProcessStatus(Integer processStatus) {
        this.processStatus = processStatus;
    }

    public LocalDateTime getRiskTimeStart() {
        return riskTimeStart;
    }

    public void setRiskTimeStart(LocalDateTime riskTimeStart) {
        this.riskTimeStart = riskTimeStart;
    }

    public LocalDateTime getRiskTimeEnd() {
        return riskTimeEnd;
    }

    public void setRiskTimeEnd(LocalDateTime riskTimeEnd) {
        this.riskTimeEnd = riskTimeEnd;
    }
}
