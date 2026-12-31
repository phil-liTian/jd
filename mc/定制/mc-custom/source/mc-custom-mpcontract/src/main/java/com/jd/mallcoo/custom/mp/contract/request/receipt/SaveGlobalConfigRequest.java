package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 保存全局配置请求
 */
@ApiModel(value = "保存全局配置请求")
public class SaveGlobalConfigRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "配置ID，新增时为空，编辑时必填")
    private Long id;

    @ApiModelProperty(value = "统计类型（时间维度）：1-每日，2-每周，3-每月，4-每季度，5-每年", required = true)
    @NotNull(message = "统计类型不能为空")
    private Integer statisticsType;

    @ApiModelProperty(value = "限制次数", required = true)
    @NotNull(message = "限制次数不能为空")
    private Integer limitCount;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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