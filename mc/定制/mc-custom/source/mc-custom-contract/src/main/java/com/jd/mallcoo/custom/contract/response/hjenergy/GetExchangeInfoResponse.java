package com.jd.mallcoo.custom.contract.response.hjenergy;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

public class GetExchangeInfoResponse {

    @ApiModelProperty(value = "消耗能量值")
    private long totalEnergyValue;

    @ApiModelProperty(value = "兑换树苗数量")
    private long totalCount;

    @ApiModelProperty(value = "兑换积分")
    private double totalBonus;

    @ApiModelProperty(value = "兑换碳")
    private double totalCarbon;

    @ApiModelProperty(value = "兑换公益金")
    private double totalFund;

    @ApiModelProperty(value = "兑换列表")
    private List<ExchangeOrderModel> exchangeOrderModelList;

    public double getTotalCarbon() {
        return totalCarbon;
    }

    public void setTotalCarbon(double totalCarbon) {
        this.totalCarbon = totalCarbon;
    }

    public double getTotalBonus() {
        return totalBonus;
    }

    public void setTotalBonus(double totalBonus) {
        this.totalBonus = totalBonus;
    }

    public long getTotalEnergyValue() {
        return totalEnergyValue;
    }

    public void setTotalEnergyValue(long totalEnergyValue) {
        this.totalEnergyValue = totalEnergyValue;
    }

    public long getTotalCount() {
        return totalCount;
    }

    public void setTotalCount(long totalCount) {
        this.totalCount = totalCount;
    }

    public List<ExchangeOrderModel> getExchangeOrderModelList() {
        return exchangeOrderModelList;
    }

    public void setExchangeOrderModelList(List<ExchangeOrderModel> exchangeOrderModelList) {
        this.exchangeOrderModelList = exchangeOrderModelList;
    }

    public double getTotalFund() {
        return totalFund;
    }

    public void setTotalFund(double totalFund) {
        this.totalFund = totalFund;
    }

    public static class ExchangeOrderModel{

        @ApiModelProperty(value = "兑换编号")
        private String exchangeNo;

        @ApiModelProperty(value = "当发生扣减时，以发生动作记录为任务名称 兑换树苗、兑换积分、兑换碳、兑换礼品")
        private String taskName;

        @ApiModelProperty(value = "任务图标")
        private String taskIcon;

        @ApiModelProperty(value = "正值为增加能量；负值为扣减能量")
        private Integer energyValue;

        @ApiModelProperty(value = "记录创建时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime createTime;

        @ApiModelProperty(value = "兑换值")
        private Double exchangeValue;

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

        public Double getExchangeValue() {
            return exchangeValue;
        }

        public void setExchangeValue(Double exchangeValue) {
            this.exchangeValue = exchangeValue;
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

        public Integer getEnergyValue() {
            return energyValue;
        }

        public void setEnergyValue(Integer energyValue) {
            this.energyValue = energyValue;
        }

        public LocalDateTime getCreateTime() {
            return createTime;
        }

        public void setCreateTime(LocalDateTime createTime) {
            this.createTime = createTime;
        }

        public String getExchangeNo() {
            return exchangeNo;
        }

        public void setExchangeNo(String exchangeNo) {
            this.exchangeNo = exchangeNo;
        }
    }

}
