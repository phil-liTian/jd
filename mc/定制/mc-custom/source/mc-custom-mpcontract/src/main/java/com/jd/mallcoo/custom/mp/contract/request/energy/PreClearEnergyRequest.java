package com.jd.mallcoo.custom.mp.contract.request.energy;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 绿能预清零请求
 * 
 * @author JoyCode
 * @date 2024-11-27
 */
@ApiModel("绿能预清零请求")
public class PreClearEnergyRequest extends BaseMallIDRequest {

    @ApiModelProperty("清零年度")
    private Integer clearYear;

    @ApiModelProperty("任务类型：1-预清零任务，2-数据导出")
    private Integer taskType;

    @ApiModelProperty("批处理大小")
    private Integer batchSize;

    /**
     * 2024-11-11
     */
    @ApiModelProperty("能量统计截止日期")
    private String energyEndDate;

    @ApiModelProperty("消费统计截止日期")
    private String consumeEndDate;

    public Integer getClearYear() {
        return clearYear;
    }

    public void setClearYear(Integer clearYear) {
        this.clearYear = clearYear;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }

    public Integer getBatchSize() {
        return batchSize;
    }

    public void setBatchSize(Integer batchSize) {
        this.batchSize = batchSize;
    }

    public String getEnergyEndDate() {
        return energyEndDate;
    }

    public void setEnergyEndDate(String energyEndDate) {
        this.energyEndDate = energyEndDate;
    }

    public String getConsumeEndDate() {
        return consumeEndDate;
    }

    public void setConsumeEndDate(String consumeEndDate) {
        this.consumeEndDate = consumeEndDate;
    }
}