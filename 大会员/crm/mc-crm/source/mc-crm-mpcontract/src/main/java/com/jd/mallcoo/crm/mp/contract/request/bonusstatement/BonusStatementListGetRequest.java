package com.jd.mallcoo.crm.mp.contract.request.bonusstatement;

import com.jd.mallcoo.crm.mp.contract.request.PageBaseRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * @author zhongjianxian
 * @date 2023-03-14
 */
@ApiModel("获取结算单列表请求参数类")
public class BonusStatementListGetRequest extends PageBaseRequest {
    /**
     * 集团ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团ID", required = true)
    private Long groupId;
    /**
     * 会员池ID
     */
    @ApiModelProperty(value = "积分池ID，不传则查全部积分池下的数据")
    private Long bonusPoolId;
    /**
     * 项目ID，注：传值时默认为项目层，否则为集团层
     */
    @ApiModelProperty(value = "项目ID，注：传值时默认为项目层，否则为集团层")
    private Long projectId;
    /**
     * 生成时间-结束
     */
    @ApiModelProperty(value = "生成时间-结束")
    private LocalDateTime statementEndTime;
    /**
     * 生成时间-起始
     */
    @ApiModelProperty(value = "生成时间-起始")
    private LocalDateTime statementStartTime;
    /**
     * 状态
     */
    @ApiModelProperty(value = "状态")
    private Integer statementStatus;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public LocalDateTime getStatementEndTime() {
        return statementEndTime;
    }

    public void setStatementEndTime(LocalDateTime statementEndTime) {
        this.statementEndTime = statementEndTime;
    }

    public LocalDateTime getStatementStartTime() {
        return statementStartTime;
    }

    public void setStatementStartTime(LocalDateTime statementStartTime) {
        this.statementStartTime = statementStartTime;
    }

    public Integer getStatementStatus() {
        return statementStatus;
    }

    public void setStatementStatus(Integer statementStatus) {
        this.statementStatus = statementStatus;
    }
}
