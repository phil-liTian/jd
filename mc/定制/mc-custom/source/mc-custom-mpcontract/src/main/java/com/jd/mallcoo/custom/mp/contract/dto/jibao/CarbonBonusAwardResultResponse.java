package com.jd.mallcoo.custom.mp.contract.dto.jibao;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDateTime;

public class CarbonBonusAwardResultResponse extends BaseDto {
    /**
     * 用户id
     */
    @ExcelAttribute(order = 1, headerName = "用户id")
    
    private Long userId;
    /**
     * 会员卡号
     */

    @ExcelAttribute(order = 2, headerName = "会员卡号")
    private String cardNo;
    /**
     * 手机号
     */
    
    private String mobile;

    /**
     * 会员等级
     */
    
    private Integer level;
    /**
     * 会员等级名称
     */
    @ExcelAttribute(order = 3, headerName = "会员等级名称")
    
    private String txtLevel;

    /**
     * 领取日期
     */
    @ExcelAttribute(order = 0, headerName = "日期")
    private String date;
    /**
     * 奖励积分值
     */
    @ExcelAttribute(order = 5, headerName = "积分值")
    
    private Double bouns;

    /**
     * 任务类型
     */
    
    private Integer taskType;
    /**
     * 任务名称
     */
    @ExcelAttribute(order = 4, headerName = "任务名称")
    
    private String taskName;
    /**
     * 积分说明
     */
    @ExcelAttribute(order = 6, headerName = "积分值")

    private String description;

    @ExcelAttribute(order = 7, headerName = "领取时间")
    private String txtcreateTime;
    @ExcelAttribute(order = -1, headerName = "ID")
    private Long txtId;
    @Override
    public void setCreateTime(LocalDateTime createTime){
        txtcreateTime= DateTimeUtil.getLocalDateTimeToStr(createTime,"");
        super.setCreateTime(createTime);
    }

    @Override
    public void setId(Long id) {
        txtId = id;
        super.setId(id);
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getLevel() {
        return level;
    }

    public void setLevel(Integer level) {
        this.level = level;
    }

    public String getTxtLevel() {
        return txtLevel;
    }

    public void setTxtLevel(String txtLevel) {
        this.txtLevel = txtLevel;
    }

    public String getDate() {
        return date;
    }

    public void setDate(String date) {
        this.date = date;
    }

    public Double getBouns() {
        return bouns;
    }

    public void setBouns(Double bouns) {
        this.bouns = bouns;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }
}
