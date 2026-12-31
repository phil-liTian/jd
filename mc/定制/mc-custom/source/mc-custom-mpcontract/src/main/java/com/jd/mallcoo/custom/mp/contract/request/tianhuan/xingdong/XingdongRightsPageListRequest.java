package com.jd.mallcoo.custom.mp.contract.request.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import retrofit2.http.Field;

import java.time.LocalDateTime;

public class XingdongRightsPageListRequest extends BasePageRequest {
    /**
     * 权益名称
     */
    @JsonProperty("Name")
    private String name;
    /**
     * 分类ID
     */
    @JsonProperty("CategoryId")
    private Long categoryId;
    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "起始操作时间",name ="TimeStart" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty(value = "TimeStart")
    private LocalDateTime timeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "截止操作时间",name ="TimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty(value = "TimeEnd")
    private LocalDateTime timeEnd;

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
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

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}