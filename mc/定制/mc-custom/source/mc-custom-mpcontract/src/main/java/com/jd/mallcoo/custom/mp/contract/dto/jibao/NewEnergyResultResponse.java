package com.jd.mallcoo.custom.mp.contract.dto.jibao;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

public class NewEnergyResultResponse extends JBTaskCompletion {
    /**
     * 车场订单编号
     */
    private String parkOrderNo;
    /**
     * 车场消费金额
     */
    private Double parkAmount;
    /**
     * 车场订单产生时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime parkOrderTime;
    /**
     * 车牌号
     */
    private String carNo;


    /**
     * 消费订单编号
     */
    private String consumerNo;
    /**
     * 消费金额
     */
    private Double consumerAmount;
    /**
     * 消费产生积分值
     */
    private Double consumerBouns;
    /**
     * 消费时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime consumerTime;

    public String getParkOrderNo() {
        return parkOrderNo;
    }

    public void setParkOrderNo(String parkOrderNo) {
        this.parkOrderNo = parkOrderNo;
    }

    public Double getParkAmount() {
        return parkAmount;
    }

    public void setParkAmount(Double parkAmount) {
        this.parkAmount = parkAmount;
    }

    public LocalDateTime getParkOrderTime() {
        return parkOrderTime;
    }

    public void setParkOrderTime(LocalDateTime parkOrderTime) {
        this.parkOrderTime = parkOrderTime;
    }

    public String getCarNo() {
        return carNo;
    }

    public void setCarNo(String carNo) {
        this.carNo = carNo;
    }

    public String getConsumerNo() {
        return consumerNo;
    }

    public void setConsumerNo(String consumerNo) {
        this.consumerNo = consumerNo;
    }

    public Double getConsumerAmount() {
        return consumerAmount;
    }

    public void setConsumerAmount(Double consumerAmount) {
        this.consumerAmount = consumerAmount;
    }

    public Double getConsumerBouns() {
        return consumerBouns;
    }

    public void setConsumerBouns(Double consumerBouns) {
        this.consumerBouns = consumerBouns;
    }

    public LocalDateTime getConsumerTime() {
        return consumerTime;
    }

    public void setConsumerTime(LocalDateTime consumerTime) {
        this.consumerTime = consumerTime;
    }
}
