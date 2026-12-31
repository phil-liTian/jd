package com.jd.mallcoo.custom.pojo.mongo.custom.jibao;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "JBNewEnergyConsumption")
public class JBNewEnergyConsumption extends JBTaskCompletion {
    /**
     * 车场订单编号
     */
    @Field("ParkOrderNo")
    private String parkOrderNo;
    /**
     * 车场消费金额
     */
    @Field("ParkAmount")
    private Double parkAmount;
    /**
     * 车场订单产生时间
     */
    @Field("ParkOrderTime")
    private LocalDateTime parkOrderTime;
    /**
     * 车牌号
     */
    @Field("CarNo")
    private String carNo;


    /**
     * 消费订单编号
     */
    @Field("ConsumerNo")
    private String consumerNo;
    /**
     * 消费金额
     */
    @Field("ConsumerAmount")
    private Double consumerAmount;
    /**
     * 消费产生积分值
     */
    @Field("ConsumerBouns")
    private Double consumerBouns;
    /**
     * 消费时间
     */
    @Field("ConsumerTime")
    private LocalDateTime consumerTime;

    public Boolean IsCompleted(){
        return this.getConsumerAmount() != null  && this.getParkAmount() != null ;
    }

    public String getCarNo() {
        return carNo;
    }

    public void setCarNo(String carNo) {
        this.carNo = carNo;
    }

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
