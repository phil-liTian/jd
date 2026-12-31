package com.jd.mallcoo.custom.contract.request.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * 结账请求
 */
public class CheckoutRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "预约单号", required = true)
    private String reservationNo;

    @ApiModelProperty(value = "桌台ID", required = true)
    private String tableId;

    @ApiModelProperty(value = "订单扣除积分")
    private Integer orderBonus ;

    @ApiModelProperty(value = "订单备注")
    private String orderRemark;

    @ApiModelProperty(value = "操作人ID", example = "1212")
    private Long operatorId;

    @ApiModelProperty(value = "操作人名称", example = "zhangsan")
    private String operatorName;

    public String getReservationNo() {
        return reservationNo;
    }

    public void setReservationNo(String reservationNo) {
        this.reservationNo = reservationNo;
    }

    public String getTableId() {
        return tableId;
    }

    public void setTableId(String tableId) {
        this.tableId = tableId;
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

    public Integer getOrderBonus() {
        return orderBonus;
    }

    public void setOrderBonus(Integer orderBonus) {
        this.orderBonus = orderBonus;
    }

    public String getOrderRemark() {
        return orderRemark;
    }

    public void setOrderRemark(String orderRemark) {
        this.orderRemark = orderRemark;
    }
}