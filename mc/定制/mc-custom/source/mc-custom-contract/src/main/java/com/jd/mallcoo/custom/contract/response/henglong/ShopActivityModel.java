package com.jd.mallcoo.custom.contract.response.henglong;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class ShopActivityModel {

    @ApiModelProperty(value = "ID",name = "ID")
    @JsonProperty("ID")
    private long id;

    /**
     * 名称 / 说明
     */
    @ApiModelProperty(value = "名称 / 说明")
    private String name;

    /**
     * 图片
     */
    @ApiModelProperty(value = "图片")
    private String photo;

    //
    // 摘要:
    //     副标题
    @ApiModelProperty(value = "副标题")
    private String subTitle;

    //
    // 摘要:
    //     报名结束时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ApiModelProperty(value = "报名结束时间")
    private LocalDateTime signEndTime;
    //
    // 摘要:
    //     报名开始时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ApiModelProperty(value = "报名开始时间")
    private LocalDateTime signStartTime;

    //
    // 摘要:
    //     活动结束时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ApiModelProperty(value = "活动结束时间")
    private LocalDateTime endTime;
    //
    // 摘要:
    //     活动开始时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ApiModelProperty(value = "活动开始时间")
    private LocalDateTime startTime;

    //
    // 摘要:
    //     活动状态 1|进行中，2|即将开始，3|已结束
    @ApiModelProperty(value = "活动状态 1|进行中，2|即将开始，3|已结束")
    private int state;


    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public String getSubTitle() {
        return subTitle;
    }

    public void setSubTitle(String subTitle) {
        this.subTitle = subTitle;
    }

    public LocalDateTime getSignEndTime() {
        return signEndTime;
    }

    public void setSignEndTime(LocalDateTime signEndTime) {
        this.signEndTime = signEndTime;
    }

    public LocalDateTime getSignStartTime() {
        return signStartTime;
    }

    public void setSignStartTime(LocalDateTime signStartTime) {
        this.signStartTime = signStartTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }
}
