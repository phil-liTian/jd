package com.jd.mallcoo.custom.contract.request.zhonghuan;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025/11/19
 */
public class ReservationEnterNotifyRequest extends BaseMallIDRequest {

    /**
     * 预约单号
     */
    @JsonProperty(value = "OrderNo")
    @ApiModelProperty(value = "预约单号", name = "OrderNo")
    private String orderNo;

    /**
     * 车牌号
     */
    @JsonProperty(value = "PlateNo")
    @ApiModelProperty(value = "车牌号", name = "PlateNo")
    private String  plateNo;
    /**
     *1、已入场；2、未入场
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(value = "车牌号", name = "Type")
    private int type;

    /**
     * 时间，Type传1的时候必填
     */
    @JsonProperty(value = "Time")
    @ApiModelProperty(value = "车牌号", name = "Time")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime time;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public LocalDateTime getTime() {
        return time;
    }

    public void setTime(LocalDateTime time) {
        this.time = time;
    }
}
