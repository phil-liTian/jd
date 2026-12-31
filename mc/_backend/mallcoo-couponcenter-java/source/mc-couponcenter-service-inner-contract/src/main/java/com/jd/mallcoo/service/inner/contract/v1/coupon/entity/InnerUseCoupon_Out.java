package com.jd.mallcoo.service.inner.contract.v1.coupon.entity;

import java.time.LocalDateTime;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 核销 接口 返回（内部回参实体）
 */
@ApiModel("核销 接口 返回（内部回参实体）")
public class InnerUseCoupon_Out {

    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    @ApiModelProperty(value = "券模板ID", required = false)
    private long CVRID;

    @ApiModelProperty(value = "券模板编号", required = false)
    private String CVRNo;

    @ApiModelProperty(value = "核销商户ID", required = false)
    private long UseShopID;

    @ApiModelProperty(value = "核销商户名称", required = false)
    private String UseShopName;

    @ApiModelProperty(value = "核销人ID", required = false)
    private long OperatorID;

    @ApiModelProperty(value = "核销人名称", required = false)
    private String OperatorName;

    @ApiModelProperty(value = "核销时间", required = false)
    private LocalDateTime OperatorTime;

    @ApiModelProperty(value = "POS机编号", required = false)
    private String POSID;

    @ApiModelProperty(value = "流水号", required = false)
    private String TradeSerialNo;

    @ApiModelProperty(value = "订单编号", required = false)
    private String OrderNo;

    @ApiModelProperty(value = "第三方核销人", required = false)
    private String ThirdOperator;

    @ApiModelProperty(value = "订单金额", required = false)
    private Double OrderAmount;

    @ApiModelProperty(value = "核销结果代码", required = false)
    private int Code;

    @ApiModelProperty(value = "核销结果描述", required = false)
    private String CodeMsg;

    @ApiModelProperty(value = "使用状态（单券状态）", required = false)
    private int UseState;

    // Getters and Setters

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public long getCVRID() {
        return CVRID;
    }

    public void setCVRID(long CVRID) {
        this.CVRID = CVRID;
    }

    public String getCVRNo() {
        return CVRNo;
    }

    public void setCVRNo(String CVRNo) {
        this.CVRNo = CVRNo;
    }

    public long getUseShopID() {
        return UseShopID;
    }

    public void setUseShopID(long UseShopID) {
        this.UseShopID = UseShopID;
    }

    public String getUseShopName() {
        return UseShopName;
    }

    public void setUseShopName(String UseShopName) {
        this.UseShopName = UseShopName;
    }

    public long getOperatorID() {
        return OperatorID;
    }

    public void setOperatorID(long OperatorID) {
        this.OperatorID = OperatorID;
    }

    public String getOperatorName() {
        return OperatorName;
    }

    public void setOperatorName(String OperatorName) {
        this.OperatorName = OperatorName;
    }

    public LocalDateTime getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(LocalDateTime OperatorTime) {
        this.OperatorTime = OperatorTime;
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

    public void setTradeSerialNo(String TradeSerialNo) {
        this.TradeSerialNo = TradeSerialNo;
    }

    public String getOrderNo() {
        return OrderNo;
    }

    public void setOrderNo(String OrderNo) {
        this.OrderNo = OrderNo;
    }

    public String getThirdOperator() {
        return ThirdOperator;
    }

    public void setThirdOperator(String ThirdOperator) {
        this.ThirdOperator = ThirdOperator;
    }

    public Double getOrderAmount() {
        return OrderAmount;
    }

    public void setOrderAmount(Double OrderAmount) {
        this.OrderAmount = OrderAmount;
    }

    public int getCode() {
        return Code;
    }

    public void setCode(int Code) {
        this.Code = Code;
    }

    public String getCodeMsg() {
        return CodeMsg;
    }

    public void setCodeMsg(String CodeMsg) {
        this.CodeMsg = CodeMsg;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int UseState) {
        this.UseState = UseState;
    }
}
