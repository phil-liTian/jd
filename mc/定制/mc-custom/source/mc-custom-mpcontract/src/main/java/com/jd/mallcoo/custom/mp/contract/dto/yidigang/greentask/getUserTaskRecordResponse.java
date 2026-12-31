package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDateTime;

public class getUserTaskRecordResponse extends BaseDto {
    /**
     * 用户id
     */
    @ExcelProperty("用户id")
    private Long userId;
    @ExcelProperty("手机号")
    private String mobile;
    @ExcelProperty("会员卡号")
    private String cardNo;
    /**
     * 任务id
     */

    @ExcelProperty("任务id")
    private Long taskId;

    @ExcelProperty("任务名称")
    private String taskName;
    /**
     * 1:写字楼认证
     * 2:助力分享
     * 3:绿色步数
     * 4:绿色消费
     * 5:打卡任务
     * 6:报名活动
     */
    @ExcelIgnore
    private Integer taskType;
    @ExcelProperty("绿意值类型")
    private String txtTaskType;
    /**
     * 状态值
     * 0：未开始
     * 1：进行中
     * 2：已完成
     */

    @ExcelIgnore
    private Integer status;
    @ExcelProperty("完成状态")
    private String txtStatus;
    /**
     * 完成时间
     */

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @ExcelIgnore
    private LocalDateTime completionTime;
    @ExcelProperty("完成时间")
    private String txtCompletionTime;

    public String getTxtTaskType() {
        return txtTaskType;
    }

    public String getTxtStatus() {
        return txtStatus;
    }

    public String getTxtCompletionTime() {
        return txtCompletionTime;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        switch (taskType) {
            case 1:
                txtTaskType = "写字楼认证";
                break;
            case 2:
                txtTaskType = "助力分享";
                break;
            case 3:
                txtTaskType = "绿色步数";
                break;
            case 4:
                txtTaskType = "绿色消费";
                break;
            case 5:
                txtTaskType = "打卡任务";
                break;
            case 6:
                txtTaskType = "报名活动";
                break;
        }
        this.taskType = taskType;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        switch (status) {
            case 0:
                txtStatus = "未开始";
                break;
            case 1:
                txtStatus = "进行中";
                break;
            case 2:
                txtStatus = "已完成";
                break;
        }
        this.status = status;
    }

    public LocalDateTime getCompletionTime() {
        return completionTime;
    }

    public void setCompletionTime(LocalDateTime completionTime) {
        if (completionTime != null) {
            txtCompletionTime = DateTimeUtil.getLocalDateTimeToStr(completionTime, null);
        }
        this.completionTime = completionTime;
    }
}
