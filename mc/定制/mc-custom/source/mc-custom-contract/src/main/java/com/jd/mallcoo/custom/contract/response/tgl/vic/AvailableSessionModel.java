package com.jd.mallcoo.custom.contract.response.tgl.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalTime;
import java.util.List;

/**
 * 查询是否可预约响应
 * 返回指定日期和人数下的可预约场次信息
 * @author system
 * @date 2025/10/16
 */
public class AvailableSessionModel {
    /**
     * 场次时间
     * 格式：HH:mm
     */
    @ApiModelProperty(value = "场次时间")
    private String sessionTime;

    /**
     * 是否可预约
     * true：可预约，false：不可预约
     */
    @ApiModelProperty(value = "是否可预约")
    private Boolean available;

    /**
     * 获取场次时间
     * @return 场次时间
     */
    public String getSessionTime() {
        return sessionTime;
    }

    /**
     * 设置场次时间
     * @param sessionTime 场次时间
     */
    public void setSessionTime(String sessionTime) {
        this.sessionTime = sessionTime;
    }

    /**
     * 获取是否可预约
     * @return 是否可预约
     */
    public Boolean getAvailable() {
        return available;
    }

    /**
     * 设置是否可预约
     * @param available 是否可预约
     */
    public void setAvailable(Boolean available) {
        this.available = available;
    }
}