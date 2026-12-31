package com.jd.mallcoo.custom.contract.dto.tianhuan;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.HashMap;

public class Preferential {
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

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime startTime;
    /**
     * 结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime endTime;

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
}
