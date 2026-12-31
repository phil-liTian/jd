package com.jd.mallcoo.service.contract.dto.v1.taskz.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取一批待处理的用户导出任务接口入参
 */
@ApiModel("获取一批待处理的用户导出任务接口入参")
public class GetUserExportWaitListParam {

    @ApiModelProperty(value = "获取的数据条数", required = false)
    private int Limit;

    @ApiModelProperty(value = "获取的任务类别", required = false)
    private int ExportType; // Enum类型转换为int

    // Getters and Setters
    public int getLimit() {
        return Limit;
    }

    public void setLimit(int Limit) {
        this.Limit = Limit;
    }

    public int getExportType() {
        return ExportType;
    }

    public void setExportType(int ExportType) {
        this.ExportType = ExportType;
    }
}
