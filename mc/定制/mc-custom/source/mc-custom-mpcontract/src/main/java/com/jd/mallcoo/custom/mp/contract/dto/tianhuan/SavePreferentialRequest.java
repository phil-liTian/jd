package com.jd.mallcoo.custom.mp.contract.dto.tianhuan;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.time.LocalDateTime;
import java.util.HashMap;

public class SavePreferentialRequest extends BaseMallIDRequest {

    private long id;
    /**
     * 优惠id
     */
    private Long preferentialId;

    /**
     * 优惠名称
     */
    private String preferentialName;
    /**
     * 优惠副标题
     */
    private String preferentialSubTitle;
    /**
     * 开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime startTime;
    /**
     * 结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss" , timezone = "GMT+8")
    private LocalDateTime endTime;

    /**
     *
     */
    private HashMap<Long,Integer> cardWeight;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Long getPreferentialId() {
        return preferentialId;
    }

    public void setPreferentialId(Long preferentialId) {
        this.preferentialId = preferentialId;
    }

    public String getPreferentialName() {
        return preferentialName;
    }

    public void setPreferentialName(String preferentialName) {
        this.preferentialName = preferentialName;
    }

    public String getPreferentialSubTitle() {
        return preferentialSubTitle;
    }

    public void setPreferentialSubTitle(String preferentialSubTitle) {
        this.preferentialSubTitle = preferentialSubTitle;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public HashMap<Long, Integer> getCardWeight() {
        return cardWeight;
    }

    public void setCardWeight(HashMap<Long, Integer> cardWeight) {
        this.cardWeight = cardWeight;
    }
}
