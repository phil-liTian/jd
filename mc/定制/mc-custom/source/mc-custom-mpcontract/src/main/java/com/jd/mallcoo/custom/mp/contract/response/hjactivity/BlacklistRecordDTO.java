package com.jd.mallcoo.custom.mp.contract.response.hjactivity;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.format.DateTimeFormat;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 黑名单记录DTO
 */
@ApiModel("黑名单记录")
public class BlacklistRecordDTO extends BaseDto {

    @ApiModelProperty("黑名单记录编号")
    @ExcelProperty("黑名单记录编号")
    private String recordNo;

    @ApiModelProperty("黑名单用户手机号")
    @ExcelProperty("黑名单用户手机号")
    private String mobile;

    @ApiModelProperty("用户UID")
    @ExcelIgnore
    private long userId;

    @ApiModelProperty("黑名单用户昵称")
    @ExcelProperty("黑名单用户昵称")
    private String nickName;

    @ExcelProperty("加入黑名单时间")
    private String createTimeStr;

    @ApiModelProperty("黑名单解除时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime releaseTime;
    @ExcelProperty("黑名单解除时间")
    private String releaseTimeStr;

    @ApiModelProperty("黑名单违规类型 1-过号违规 2-一般违规 3-严重违规 4-禁止排号")
    @ExcelIgnore
    private Integer violationType;
    
    @ApiModelProperty("违规类型描述")
    @ExcelProperty("违规类型描述")
    private String violationTypeDesc;

    @ApiModelProperty("黑名单加入方式 1-自动加入 2-手动加入")
    @ExcelIgnore
    private Integer addType;
    
    @ApiModelProperty("加入方式描述")
    @ExcelProperty("加入方式描述")
    private String addTypeDesc;

    @ApiModelProperty("违规排号限制周期（月）")
    @ExcelProperty("违规排号限制周期（月）")
    private Integer restrictionPeriod;

    @ApiModelProperty("限制状态 1-限制中 2-已解除_手动 3-已解除_自动")
    @ExcelIgnore
    private Integer restrictionStatus;
    
    @ApiModelProperty("限制状态描述")
    @ExcelProperty("限制状态描述")
    private String restrictionStatusDesc;

    @ApiModelProperty("备注信息")
    @ExcelProperty("备注信息")
    private String remarks;

    @ApiModelProperty("日志")
    @ExcelIgnore
    private List<OperateLogDto> logs;


    @Override
    public void setCreateTime(LocalDateTime createTime){
        this.createTimeStr = DateTimeUtil.getLocalDateTimeToStr(createTime,"");
        super.setCreateTime(createTime);
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    public String getReleaseTimeStr() {
        return releaseTimeStr;
    }

    public void setReleaseTimeStr(String releaseTimeStr) {
        this.releaseTimeStr = releaseTimeStr;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public LocalDateTime getReleaseTime() {
        return releaseTime;
    }

    public void setReleaseTime(LocalDateTime releaseTime) {
        if(releaseTime != null){
            this.releaseTimeStr = DateTimeUtil.getLocalDateTimeToStr(releaseTime,"");
        }
        this.releaseTime = releaseTime;
    }

    public Integer getViolationType() {
        return violationType;
    }

    public void setViolationType(Integer violationType) {
        this.violationType = violationType;
    }

    public String getViolationTypeDesc() {
        return violationTypeDesc;
    }

    public void setViolationTypeDesc(String violationTypeDesc) {
        this.violationTypeDesc = violationTypeDesc;
    }

    public Integer getAddType() {
        return addType;
    }

    public void setAddType(Integer addType) {
        this.addType = addType;
    }

    public String getAddTypeDesc() {
        return addTypeDesc;
    }

    public void setAddTypeDesc(String addTypeDesc) {
        this.addTypeDesc = addTypeDesc;
    }

    public Integer getRestrictionPeriod() {
        return restrictionPeriod;
    }

    public void setRestrictionPeriod(Integer restrictionPeriod) {
        this.restrictionPeriod = restrictionPeriod;
    }

    public Integer getRestrictionStatus() {
        return restrictionStatus;
    }

    public void setRestrictionStatus(Integer restrictionStatus) {
        this.restrictionStatus = restrictionStatus;
    }

    public String getRestrictionStatusDesc() {
        return restrictionStatusDesc;
    }

    public void setRestrictionStatusDesc(String restrictionStatusDesc) {
        this.restrictionStatusDesc = restrictionStatusDesc;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public List<OperateLogDto> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLogDto> logs) {
        this.logs = logs;
    }
}