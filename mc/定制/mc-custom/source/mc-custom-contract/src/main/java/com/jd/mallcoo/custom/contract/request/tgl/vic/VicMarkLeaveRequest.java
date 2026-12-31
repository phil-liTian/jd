package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 太古汇VIC标记离场请求
 * <p>
 * 用于标记客户已离开VIC区域，完成本次预约服务，
 * 系统会自动释放桌台资源并更新预约状态为已完成
 * </p>
 * 
 * @author penghaiqing3
 * @date 2025/10/10
 * @version 1.0
 */
public class VicMarkLeaveRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "预约记录ID", required = true, example = "123456")
    private Long reservationId;

    @ApiModelProperty(value = "操作人ID", example = "1212")
    private Long operatorId;

    @ApiModelProperty(value = "操作人名称", example = "zhangsan")
    private String operatorName;

    // Getter and Setter methods
    public Long getReservationId() {
        return reservationId;
    }

    public void setReservationId(Long reservationId) {
        this.reservationId = reservationId;
    }

    public Long getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(Long operatorId) {
        this.operatorId = operatorId;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }
}