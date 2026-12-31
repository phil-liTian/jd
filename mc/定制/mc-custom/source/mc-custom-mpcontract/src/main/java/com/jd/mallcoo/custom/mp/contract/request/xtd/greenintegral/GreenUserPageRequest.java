package com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-08-23
 */
public class GreenUserPageRequest extends BasePageRequest {
    /**
     * 手机号
     */
    @JsonProperty(value = "Mobile")
    private  String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty(value = "CardNo")
    private  String cardNo;

    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "起始操作时间",name ="TimeStart" )
    @JsonProperty(value = "TimeStart")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime timeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "截止操作时间",name ="TimeEnd" )
    @JsonProperty(value = "TimeEnd")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime timeEnd;

    /**
     * 激活商场
     */
    @ApiModelProperty(value = "激活商场",name ="BindMallId" )
    @JsonProperty(value = "BindMallId")
    private Long bindMallId;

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

    public Long getBindMallId() {
        return bindMallId;
    }

    public void setBindMallId(Long bindMallId) {
        this.bindMallId = bindMallId;
    }
}
