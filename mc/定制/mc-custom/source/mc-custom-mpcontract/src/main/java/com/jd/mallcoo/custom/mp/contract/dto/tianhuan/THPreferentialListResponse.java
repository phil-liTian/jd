package com.jd.mallcoo.custom.mp.contract.dto.tianhuan;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDateTime;
import java.util.HashMap;

public class THPreferentialListResponse extends BaseDto {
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
     *各等级权重
     */
    private HashMap<Integer,Integer> cardWeight;

    /**
     * 优惠图片
     */
    private String preferentialImg;
    /**
     * 优惠小图
     */
    private String preferentialSmallImg;

    /**
     * 开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime startTime;
    /**
     * 结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime endTime;

    /**
     * 状态
     */
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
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

    public HashMap<Integer, Integer> getCardWeight() {
        return cardWeight;
    }

    public void setCardWeight(HashMap<Integer, Integer> cardWeight) {
        this.cardWeight = cardWeight;
    }

    public String getPreferentialImg() {
        return preferentialImg;
    }

    public void setPreferentialImg(String preferentialImg) {
        this.preferentialImg = preferentialImg;
    }

    public String getPreferentialSmallImg() {
        return preferentialSmallImg;
    }

    public void setPreferentialSmallImg(String preferentialSmallImg) {
        this.preferentialSmallImg = preferentialSmallImg;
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
}
