package com.jd.mallcoo.custom.mp.contract.request.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
public class PunchInActivityListRequest extends BasePageRequest {
    /**
     * 活动开始时间
     * //搜索活动区间
     */
    @ApiModelProperty(value = "活动开始时间",name ="createTimeStart" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime timeStart;

    /**
     * 活动结束时间
     * //搜索活动区间
     */
    @ApiModelProperty(value = "活动结束时间",name ="createTimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime timeEnd;

    /**
     * 状态
     * -2:下架
     * -1:已结束
     * 0:待开始
     * 1:进行中
     * 默认上架
     */
    private Integer status;
    /**
     * 活动名称
     */
    private String name;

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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
