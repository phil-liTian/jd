package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 太古汇VIC取消预约请求
 * <p>
 * 用于取消已存在的VIC预约记录，需要提供预约记录ID和取消原因，
 * 系统会自动释放对应的桌台资源并记录操作日志
 * </p>
 *
 * @author penghaiqing3
 * @date 2025/10/10
 * @version 1.0
 */
public class VicCancelReservationRequest extends BaseMallIDRequest {
    @ApiModelProperty(value = "预约记录ID", required = true, example = "123456")
    private Long reservationId;

    @ApiModelProperty(value = "取消原因", required = true, example = "客户临时有事无法到场")
    private String cancelReason;

    @ApiModelProperty(value = "1:线上取消, 2:客服台取消")
    private Integer cancelType;

    @ApiModelProperty(value = "操作人ID", example = "1212")
    private Long operatorId;

    @ApiModelProperty(value = "操作人名称", example = "zhangsan")
    private String operatorName;

    private Long userId;

    // Getter and Setter methods


    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getReservationId() {
        return reservationId;
    }

    public void setReservationId(Long reservationId) {
        this.reservationId = reservationId;
    }

    public String getCancelReason() {
        return cancelReason;
    }

    public void setCancelReason(String cancelReason) {
        this.cancelReason = cancelReason;
    }

    public Long getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(Long operatorId) {
        this.operatorId = operatorId;
    }

    public Integer getCancelType() {
        return cancelType;
    }

    public void setCancelType(Integer cancelType) {
        this.cancelType = cancelType;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }
}
