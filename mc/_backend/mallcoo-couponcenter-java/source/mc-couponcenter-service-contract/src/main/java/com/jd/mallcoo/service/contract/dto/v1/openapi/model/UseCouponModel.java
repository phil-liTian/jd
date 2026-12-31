package com.jd.mallcoo.service.contract.dto.v1.openapi.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * [券核销接口]返回结果
 */
@ApiModel("[券核销接口]返回结果")
public class UseCouponModel {

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）", required = false)
    private int Verification;

    @ApiModelProperty(value = "猫酷核销商户ID", required = false)
    private long McShopID;

    @ApiModelProperty(value = "CRM商户编号", required = false)
    private String CrmShopID;

    @ApiModelProperty(value = "开发者商户编号", required = false)
    private String DevShopID;

    @ApiModelProperty(value = "核销时间", required = false)
    private LocalDateTime OperatorTime;

    @ApiModelProperty(value = "POS机ID【第三方核销的时候传入的】", required = false)
    private String POSID;

    @ApiModelProperty(value = "流水号【第三方核销的时候传入的】", required = false)
    private String TradeSerialNo;

    @ApiModelProperty(value = "订单编号【第三方核销的时候传入的】", required = false)
    private String OrderNo;

    @ApiModelProperty(value = "第三方核销人名称【第三方核销的时候传入的】", required = false)
    private String ThirdOperator;

    @ApiModelProperty(value = "订单金额【第三方核销的时候传入的】", required = false)
    private Double OrderAmount;

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int verification) {
        Verification = verification;
    }

    public long getMcShopID() {
        return McShopID;
    }

    public void setMcShopID(long mcShopID) {
        McShopID = mcShopID;
    }

    public String getCrmShopID() {
        return CrmShopID;
    }

    public void setCrmShopID(String crmShopID) {
        CrmShopID = crmShopID;
    }

    public String getDevShopID() {
        return DevShopID;
    }

    public void setDevShopID(String devShopID) {
        DevShopID = devShopID;
    }

    public LocalDateTime getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(LocalDateTime operatorTime) {
        OperatorTime = operatorTime;
    }

    public String getPOSID() {
        return POSID;
    }

    public void setPOSID(String POSID) {
        this.POSID = POSID;
    }

    public String getTradeSerialNo() {
        return TradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        TradeSerialNo = tradeSerialNo;
    }

    public String getOrderNo() {
        return OrderNo;
    }

    public void setOrderNo(String orderNo) {
        OrderNo = orderNo;
    }

    public String getThirdOperator() {
        return ThirdOperator;
    }

    public void setThirdOperator(String thirdOperator) {
        ThirdOperator = thirdOperator;
    }

    public Double getOrderAmount() {
        return OrderAmount;
    }

    public void setOrderAmount(Double orderAmount) {
        OrderAmount = orderAmount;
    }
}
