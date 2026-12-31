package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class RevenueListResponse {
    public RevenueListResponse(String day, Long count, List<Revenue> revenueList) {
        this.day = day;
        this.count = count;
        this.revenueList = revenueList;
    }

    private  String day;
    private Long count;
    private List<Revenue> revenueList;

    public String getDay() {
        return day;
    }

    public void setDay(String day) {
        this.day = day;
    }

    public Long getCount() {
        return count;
    }

    public void setCount(Long count) {
        this.count = count;
    }

    public List<Revenue> getRevenueList() {
        return revenueList;
    }

    public void setRevenueList(List<Revenue> revenueList) {
        this.revenueList = revenueList;
    }

    public  static  class  Revenue{
        public Revenue(Integer taskNameType, String taskName, LocalDateTime taskFinishTime) {
            this.taskNameType = taskNameType;
            this.taskName = taskName;
            this.taskFinishTime = taskFinishTime;
        }

        /**
         * 任务类型id
         */
        @ApiModelProperty(value = "任务类型id")
        private Integer taskNameType;
        /**
         * 任务名称
         */
        @ApiModelProperty(value = "任务名称")
        private String taskName;
        /**
         * 任务名称
         */
        @ApiModelProperty(value = "任务完成时间")
        private LocalDateTime taskFinishTime;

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
        @JsonFormat(pattern = "HH:mm",timezone = "GMT+8")
        public LocalDateTime getTaskFinishTime() {
            return taskFinishTime;
        }

        public void setTaskFinishTime(LocalDateTime taskFinishTime) {
            this.taskFinishTime = taskFinishTime;
        }
    }
}
