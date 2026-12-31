package com.jd.mallcoo.custom.mp.contract.request.taikoo.vic;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 太古汇VIC预约记录详细日志查询请求
 * <p>
 * 用于查询指定预约记录的所有操作日志，包括预约创建、
 * 修改、取消、出餐、离场等各种操作的详细记录
 * </p>
 * 
 * @author penghaiqing3
 * @date 2025/10/10
 * @version 1.0
 */
public class VicReservationOperationLogQueryRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "预约记录ID", required = true, example = "123456")
    private Long reservationRecordId;

    // Getter and Setter methods
    public Long getReservationRecordId() {
        return reservationRecordId;
    }

    public void setReservationRecordId(Long reservationRecordId) {
        this.reservationRecordId = reservationRecordId;
    }
}