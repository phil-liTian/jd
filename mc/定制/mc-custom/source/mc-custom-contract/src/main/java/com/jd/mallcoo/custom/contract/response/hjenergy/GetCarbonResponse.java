package com.jd.mallcoo.custom.contract.response.hjenergy;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class GetCarbonResponse {

    @ApiModelProperty(value = "碳总值：单位 kg")
    private double totalCarbonValue;

    private List<CarbonDetailModel> carbonDetailModelList;

    public double getTotalCarbonValue() {
        return totalCarbonValue;
    }

    public void setTotalCarbonValue(double totalCarbonValue) {
        this.totalCarbonValue = totalCarbonValue;
    }

    public List<CarbonDetailModel> getCarbonDetailModelList() {
        return carbonDetailModelList;
    }

    public void setCarbonDetailModelList(List<CarbonDetailModel> carbonDetailModelList) {
        this.carbonDetailModelList = carbonDetailModelList;
    }

    public static class CarbonDetailModel {

        @ApiModelProperty(value = "当使用绿色能量换取碳值时，以发生动作记录为任务名称即记为“兑换树苗”")
        private String taskName;

        @ApiModelProperty(value = "任务图标")
        private String taskIcon;

        @ApiModelProperty(value = "单位 kg 克")
        private Double carbonValue;

        @ApiModelProperty(value = "记录创建时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime createTime;

        @ApiModelProperty(value = "获得碳时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime updateTime;

        /**
         * 兑换时间
         */
        @ApiModelProperty(value = "兑换时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime exchangeTime;

        public LocalDateTime getExchangeTime() {
            return exchangeTime;
        }

        public void setExchangeTime(LocalDateTime exchangeTime) {
            this.exchangeTime = exchangeTime;
        }

        public String getTaskName() {
            return taskName;
        }

        public void setTaskName(String taskName) {
            this.taskName = taskName;
        }

        public String getTaskIcon() {
            return taskIcon;
        }

        public void setTaskIcon(String taskIcon) {
            this.taskIcon = taskIcon;
        }

        public Double getCarbonValue() {
            return carbonValue;
        }

        public void setCarbonValue(Double carbonValue) {
            this.carbonValue = carbonValue;
        }

        public LocalDateTime getCreateTime() {
            return createTime;
        }

        public void setCreateTime(LocalDateTime createTime) {
            this.createTime = createTime;
        }

        public LocalDateTime getUpdateTime() {
            return updateTime;
        }

        public void setUpdateTime(LocalDateTime updateTime) {
            this.updateTime = updateTime;
        }
    }

}
