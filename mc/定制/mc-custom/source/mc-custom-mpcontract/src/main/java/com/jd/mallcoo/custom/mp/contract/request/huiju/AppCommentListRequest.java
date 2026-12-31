package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-07-27
 */
public class AppCommentListRequest extends BasePageRequest {

    /**
     * 星极
     */
    @ApiModelProperty(value = "星极",name = "StarLevel")
    @JsonProperty("StarLevel")
    private Integer  starLevel;
    /**
     * 标签ID
     */
    @ApiModelProperty(value = "标签名称",name = "LabelName")
    @JsonProperty("LabelName")
    private String labelName;

    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "起始操作时间",name ="TimeStart" )
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("TimeStart")
    private LocalDateTime timeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "截止操作时间",name ="TimeEnd" )
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("TimeEnd")
    private LocalDateTime timeEnd;

    public Integer getStarLevel() {
        return starLevel;
    }

    public void setStarLevel(Integer starLevel) {
        this.starLevel = starLevel;
    }

    public String getLabelName() {
        return labelName;
    }

    public void setLabelName(String labelName) {
        this.labelName = labelName;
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
