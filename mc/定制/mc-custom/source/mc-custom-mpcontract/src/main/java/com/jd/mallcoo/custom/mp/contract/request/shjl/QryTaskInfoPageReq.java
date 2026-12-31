package com.jd.mallcoo.custom.mp.contract.request.shjl;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @Autor： ygm
 * @date： 2022/2/25
 * @description：
 */
public class QryTaskInfoPageReq extends BasePageRequest {

    /**
     * 任务id
     */
    @ApiModelProperty(value = "任务id")
    private Long taskId;

    /**
     * 任务名称
     */
    @ApiModelProperty(value = "任务名称")
    private String taskName;
    
    /**
     * 审核状态
     */
    @ApiModelProperty(value = "审核状态")
    private Integer examineStatus;

    /**
     * 结算状态
     */
    @ApiModelProperty(value = "结算状态")
    private Integer settlementStatus;

    /**
     * 结算人员
     */
    @ApiModelProperty(value = "结算人员")
    private String settlementName;

    @ApiModelProperty(value = "账期")
    private String taskImplement;

    @Override
    public String validate() {
        if (getMallID() == null) {
            throw new BizException(-1, "商场ID不能为空");
        }
        return null;
    }

    public String getTaskImplement() {
        return taskImplement;
    }

    public void setTaskImplement(String taskImplement) {
        this.taskImplement = taskImplement;
    }

    public Integer getSettlementStatus() {
        return settlementStatus;
    }

    public void setSettlementStatus(Integer settlementStatus) {
        this.settlementStatus = settlementStatus;
    }

    public String getSettlementName() {
        return settlementName;
    }

    public void setSettlementName(String settlementName) {
        this.settlementName = settlementName;
    }

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public Integer getExamineStatus() {
        return examineStatus;
    }

    public void setExamineStatus(Integer examineStatus) {
        this.examineStatus = examineStatus;
    }
}
