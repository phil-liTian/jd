package com.jd.mallcoo.custom.mp.contract.response.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 全局配置响应
 */
@ApiModel(value = "全局配置响应")
public class GlobalConfigResponse extends BaseDto {

    @ApiModelProperty(value = "统计类型（时间维度）：1-每日，2-每周，3-每月，4-每季度，5-每年")
    private Integer statisticsType;

    @ApiModelProperty(value = "限制次数")
    private Integer limitCount;

    public Integer getStatisticsType() {
        return statisticsType;
    }

    public void setStatisticsType(Integer statisticsType) {
        this.statisticsType = statisticsType;
    }

    public Integer getLimitCount() {
        return limitCount;
    }

    public void setLimitCount(Integer limitCount) {
        this.limitCount = limitCount;
    }
}