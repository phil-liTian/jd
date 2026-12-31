package com.jd.mallcoo.custom.mp.contract.response.energy;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 重新计算预清零绿能响应
 * 
 * @author JoyCode
 * @date 2025-12-03
 */
@ApiModel("重新计算预清零绿能响应")
public class ReCalculatePreClearEnergyResponse {

    @ApiModelProperty("任务ID")
    private String taskId;

    @ApiModelProperty("重新计算的用户数量")
    private Integer reCalculateUserCount;

    @ApiModelProperty("成功清零的用户数量")
    private Integer clearSuccessCount;

    @ApiModelProperty("失败的用户数量")
    private Integer failCount;

    @ApiModelProperty("状态：1-处理中，2-完成，3-失败")
    private Integer status;

    public String getTaskId() {
        return taskId;
    }

    public void setTaskId(String taskId) {
        this.taskId = taskId;
    }

    public Integer getReCalculateUserCount() {
        return reCalculateUserCount;
    }

    public void setReCalculateUserCount(Integer reCalculateUserCount) {
        this.reCalculateUserCount = reCalculateUserCount;
    }

    public Integer getClearSuccessCount() {
        return clearSuccessCount;
    }

    public void setClearSuccessCount(Integer clearSuccessCount) {
        this.clearSuccessCount = clearSuccessCount;
    }

    public Integer getFailCount() {
        return failCount;
    }

    public void setFailCount(Integer failCount) {
        this.failCount = failCount;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}