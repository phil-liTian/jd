package com.jd.mallcoo.custom.contract.request.ghTicket;

import com.jdd.mallcoo.user.login.BaseRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class TicketConsumeRequest extends BaseRequest {
    /**
     * 系统订单号
     */
    @ApiModelProperty(value = "系统订单号")
    private String orderNo;

    /**
     * 调用方订单号
     */
    @ApiModelProperty(value = "调用方订单号")
    private String disOrderNo;

    /**
     * 本次核销数量
     */
    @ApiModelProperty(value = "本次核销数量")
    private int quantity;

    /**
     * 本次核销电子票号集合，个数与核销数一致
     */
    @ApiModelProperty(value = "本次核销电子票号集合，个数与核销数一致")
    private List<String> etickets;

    /**
     * 本次核销使用数量
     */
    @ApiModelProperty(value = "本次核销使用数量")
    private int useQuantity;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getDisOrderNo() {
        return disOrderNo;
    }

    public void setDisOrderNo(String disOrderNo) {
        this.disOrderNo = disOrderNo;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public List<String> getEtickets() {
        return etickets;
    }

    public void setEtickets(List<String> etickets) {
        this.etickets = etickets;
    }

    public int getUseQuantity() {
        return useQuantity;
    }

    public void setUseQuantity(int useQuantity) {
        this.useQuantity = useQuantity;
    }
}
