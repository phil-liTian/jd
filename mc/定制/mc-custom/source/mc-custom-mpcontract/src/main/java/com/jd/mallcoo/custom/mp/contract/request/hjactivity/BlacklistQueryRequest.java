package com.jd.mallcoo.custom.mp.contract.request.hjactivity;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;

/**
 * 黑名单查询请求类
 */
@ApiModel("黑名单查询请求")
public class BlacklistQueryRequest extends BasePageRequest {

    @ApiModelProperty("用户手机号")
    private String mobile;

    @ApiModelProperty("用户昵称")
    private String nickName;

    @ApiModelProperty("违规类型 1-过号违规 2-一般违规 3-严重违规 4-禁止排号")
    private Integer violationType;

    @ApiModelProperty("限制状态 1-限制中 2-已解除_手动 3-已解除_自动")
    private Integer restrictionStatus;

    /**
     * 黑名单加入方式
     * BlacklistAddType
     */
    @ApiModelProperty(value = "AddType")
    private Integer addType;


    @ApiModelProperty(value = "时间 开始")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime timeStart;

    @ApiModelProperty(value = "时间 结束")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime timeEnd;


    public Integer getAddType() {
        return addType;
    }

    public void setAddType(Integer addType) {
        this.addType = addType;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public Integer getViolationType() {
        return violationType;
    }

    public void setViolationType(Integer violationType) {
        this.violationType = violationType;
    }

    public Integer getRestrictionStatus() {
        return restrictionStatus;
    }

    public void setRestrictionStatus(Integer restrictionStatus) {
        this.restrictionStatus = restrictionStatus;
    }

    public LocalDateTime getTimeStart() {
        return timeStart;
    }

    public void setTimeStart(LocalDateTime timeStart) {
        this.timeStart = timeStart;
    }

    public LocalDateTime getTimeEnd() {
        return timeEnd;
    }

    public void setTimeEnd(LocalDateTime timeEnd) {
        this.timeEnd = timeEnd;
    }
}