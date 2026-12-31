package com.jd.mallcoo.custom.mp.contract.request.shangjia;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class ParkPlateNoListReq extends BasePageRequest {

    @ApiModelProperty(value = "记录编号")
    private String recordNo;

    @ApiModelProperty(value = "手机号")
    private String mobile;

    @ApiModelProperty(value = "会员卡号")
    private String cardNo;

    @ApiModelProperty(value = "会员卡级")
    private Integer cardLevel;

    @ApiModelProperty(value = "绑定状态: 1:正常 2:已解绑")
    private Integer bindingStatus;

    @ApiModelProperty(value = "车牌号")
    private String plateNo;

    @ApiModelProperty(value = "车牌类型: 1:普通车牌 2:至尊车牌")
    private Integer type;

    @ApiModelProperty(value = "绑定开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime bindTimeStart;

    @ApiModelProperty(value = "绑定结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime bindTimeEnd;

    @ApiModelProperty(value = "解绑开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime unbindTimeStart;

    @ApiModelProperty(value = "解绑结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime unbindTimeEnd;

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

    public Integer getBindingStatus() {
        return bindingStatus;
    }

    public void setBindingStatus(Integer bindingStatus) {
        this.bindingStatus = bindingStatus;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public LocalDateTime getBindTimeStart() {
        return bindTimeStart;
    }

    public void setBindTimeStart(LocalDateTime bindTimeStart) {
        this.bindTimeStart = bindTimeStart;
    }

    public LocalDateTime getBindTimeEnd() {
        return bindTimeEnd;
    }

    public void setBindTimeEnd(LocalDateTime bindTimeEnd) {
        this.bindTimeEnd = bindTimeEnd;
    }

    public LocalDateTime getUnbindTimeStart() {
        return unbindTimeStart;
    }

    public void setUnbindTimeStart(LocalDateTime unbindTimeStart) {
        this.unbindTimeStart = unbindTimeStart;
    }

    public LocalDateTime getUnbindTimeEnd() {
        return unbindTimeEnd;
    }

    public void setUnbindTimeEnd(LocalDateTime unbindTimeEnd) {
        this.unbindTimeEnd = unbindTimeEnd;
    }
}


