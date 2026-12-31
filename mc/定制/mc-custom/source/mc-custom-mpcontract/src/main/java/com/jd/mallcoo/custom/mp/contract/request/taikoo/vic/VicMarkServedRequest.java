package com.jd.mallcoo.custom.mp.contract.request.taikoo.vic;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 太古汇VIC标记出餐请求
 * <p>
 * 用于标记客户的下午茶或餐饮服务已经送达，
 * 更新预约记录的出餐状态和出餐时间
 * </p>
 * 
 * @author penghaiqing3
 * @date 2025/10/10
 * @version 1.0
 */
public class VicMarkServedRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "预约记录ID", required = true, example = "123456")
    private Long reservationId;

    @ApiModelProperty(value = "出餐备注", example = "下午茶套餐已送达")
    private String servedRemark;

    // Getter and Setter methods
    public Long getReservationId() {
        return reservationId;
    }

    public void setReservationId(Long reservationId) {
        this.reservationId = reservationId;
    }

    public String getServedRemark() {
        return servedRemark;
    }

    public void setServedRemark(String servedRemark) {
        this.servedRemark = servedRemark;
    }
}