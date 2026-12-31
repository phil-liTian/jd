package com.jd.mallcoo.custom.mp.contract.dto.jibao;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

import java.time.LocalDateTime;

public class NewEnergyResultRequest extends BasePageRequestV2 {
    private Long userId;


    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime consumerBegin;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime consumerEnd;
    private String consumerNo;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime parkOrderTimeBegin;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime parkOrderTimeEnd;
    private String parkOrderNo;
    private String carNo;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public LocalDateTime getConsumerBegin() {
        return consumerBegin;
    }

    public void setConsumerBegin(LocalDateTime consumerBegin) {
        this.consumerBegin = consumerBegin;
    }

    public LocalDateTime getConsumerEnd() {
        return consumerEnd;
    }

    public void setConsumerEnd(LocalDateTime consumerEnd) {
        this.consumerEnd = consumerEnd;
    }

    public String getConsumerNo() {
        return consumerNo;
    }

    public void setConsumerNo(String consumerNo) {
        this.consumerNo = consumerNo;
    }

    public LocalDateTime getParkOrderTimeBegin() {
        return parkOrderTimeBegin;
    }

    public void setParkOrderTimeBegin(LocalDateTime parkOrderTimeBegin) {
        this.parkOrderTimeBegin = parkOrderTimeBegin;
    }

    public LocalDateTime getParkOrderTimeEnd() {
        return parkOrderTimeEnd;
    }

    public void setParkOrderTimeEnd(LocalDateTime parkOrderTimeEnd) {
        this.parkOrderTimeEnd = parkOrderTimeEnd;
    }

    public String getParkOrderNo() {
        return parkOrderNo;
    }

    public void setParkOrderNo(String parkOrderNo) {
        this.parkOrderNo = parkOrderNo;
    }

    public String getCarNo() {
        return carNo;
    }

    public void setCarNo(String carNo) {
        this.carNo = carNo;
    }
}
