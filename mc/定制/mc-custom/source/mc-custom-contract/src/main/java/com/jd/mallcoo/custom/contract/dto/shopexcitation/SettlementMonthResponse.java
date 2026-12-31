package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class SettlementMonthResponse {
    public SettlementMonthResponse(String month, Double totalgold, List<SettlementTask> taskList) {
        this.month = month;
        this.totalgold = totalgold;
        this.taskList = taskList;
    }

    /**
     * 月份
     */
    @ApiModelProperty(value = "月份")
    private  String month;
    /**
     * 总金币
     */
    @ApiModelProperty(value = "总金币")
    private Double totalgold;
    /**
     * 已审核完成的任务
     */
    @ApiModelProperty(value = "已审核完成的任务")
    private List<SettlementTask> taskList=new ArrayList<>();

    public String getMonth() {
        return month;
    }

    public void setMonth(String month) {
        this.month = month;
    }

    public Double getTotalgold() {
        return totalgold;
    }

    public void setTotalgold(Double totalgold) {
        this.totalgold = totalgold;
    }

    public List<SettlementTask> getTaskList() {
        return taskList;
    }

    public void setTaskList(List<SettlementTask> taskList) {
        this.taskList = taskList;
    }

    public static class SettlementTask{
        public SettlementTask(Long taskId, Integer taskNameType, String taskName, LocalDateTime taskImplementStartTime, LocalDateTime taskImplementEndTime, String taskImplement, Long finishCount, Double rewardAmount, Long rewardGoldCoins, Integer settlementStatus, LocalDateTime settlementTime) {
            this.taskId = taskId;
            this.taskNameType = taskNameType;
            this.taskName = taskName;
            this.taskImplementStartTime = taskImplementStartTime;
            this.taskImplementEndTime = taskImplementEndTime;
            this.taskImplement = taskImplement;
            this.finishCount = finishCount;
            this.rewardAmount = rewardAmount;
            this.rewardGoldCoins = rewardGoldCoins;
            this.settlementStatus = settlementStatus;
            this.settlementTime = settlementTime;
        }

        /**
         * 任务id
         */
        @ApiModelProperty(value = "任务id")
        private Long taskId;
        /**
         * 任务名称类型
         */
        @ApiModelProperty(value = "任务名称类型")
        private Integer taskNameType;
        /**
         * 任务名称
         */
        @ApiModelProperty(value = "任务名称")
        private String taskName;
        /**
         * 任务执行开始时间（根据每月审核日分）
         */
        @ApiModelProperty(value = "任务执行开始时间（根据每月审核日分）")
        private LocalDateTime taskImplementStartTime;
        /**
         * 任务执行结束时间（根据每月审核日分）
         */
        @ApiModelProperty(value = "任务执行结束时间（根据每月审核日分）")
        private LocalDateTime taskImplementEndTime;
        /**
         * 账期
         */
        @ApiModelProperty(value = "账期")
        private String taskImplement;
        /**
         * 任务完成数
         */
        @ApiModelProperty(value = "任务完成数")
        private Long finishCount;

        /**
         * 奖励金额（元）
         */
        @ApiModelProperty(value = "奖励金额（元）")
        private Double rewardAmount;
        /**
         * 奖励金额（金币）
         */
        @ApiModelProperty(value = "奖励金额（金币）")
        private Long rewardGoldCoins;

        /**
         * 结算状态
         */
        @ApiModelProperty(value = "结算状态")
        private Integer settlementStatus;
        /**
         * 结算时间
         */
        @ApiModelProperty(value = "结算时间")
        private LocalDateTime settlementTime;

        public Long getTaskId() {
            return taskId;
        }

        public void setTaskId(Long taskId) {
            this.taskId = taskId;
        }

        public Integer getTaskNameType() {
            return taskNameType;
        }

        public void setTaskNameType(Integer taskNameType) {
            this.taskNameType = taskNameType;
        }

        public String getTaskName() {
            return taskName;
        }

        public void setTaskName(String taskName) {
            this.taskName = taskName;
        }

        public LocalDateTime getTaskImplementStartTime() {
            return taskImplementStartTime;
        }

        public void setTaskImplementStartTime(LocalDateTime taskImplementStartTime) {
            this.taskImplementStartTime = taskImplementStartTime;
        }

        public LocalDateTime getTaskImplementEndTime() {
            return taskImplementEndTime;
        }

        public void setTaskImplementEndTime(LocalDateTime taskImplementEndTime) {
            this.taskImplementEndTime = taskImplementEndTime;
        }

        public String getTaskImplement() {
            return taskImplement;
        }

        public void setTaskImplement(String taskImplement) {
            this.taskImplement = taskImplement;
        }

        public Long getFinishCount() {
            return finishCount;
        }

        public void setFinishCount(Long finishCount) {
            this.finishCount = finishCount;
        }

        public Double getRewardAmount() {
            return rewardAmount;
        }

        public void setRewardAmount(Double rewardAmount) {
            this.rewardAmount = rewardAmount;
        }

        public Long getRewardGoldCoins() {
            return rewardGoldCoins;
        }

        public void setRewardGoldCoins(Long rewardGoldCoins) {
            this.rewardGoldCoins = rewardGoldCoins;
        }

        public Integer getSettlementStatus() {
            return settlementStatus;
        }

        public void setSettlementStatus(Integer settlementStatus) {
            this.settlementStatus = settlementStatus;
        }

        public LocalDateTime getSettlementTime() {
            return settlementTime;
        }

        public void setSettlementTime(LocalDateTime settlementTime) {
            this.settlementTime = settlementTime;
        }
    }
}
