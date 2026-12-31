package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * [券核销接口]参数
 */
@ApiModel("[券核销接口]参数")
public class UseCouponParam {

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    /**
     * 验证码
     */
    @ApiModelProperty(value = "验证码", required = true)
    private String VCode;

    /**
     * 核销方
     */
    @ApiModelProperty(value = "核销方（VerificationType枚举）", required = true)
    private int Verification;

    /**
     * 猫酷核销商户ID【商户核销三选一】
     */
    @ApiModelProperty(value = "猫酷核销商户ID【商户核销三选一】", required = false)
    private long McShopID;

    /**
     * CRM商户编号【商户核销三选一】
     */
    @ApiModelProperty(value = "CRM商户编号【商户核销三选一】", required = false)
    private String CrmShopID;

    /**
     * 开发者商户编号【商户核销三选一】
     */
    @ApiModelProperty(value = "开发者商户编号【商户核销三选一】", required = false)
    private String DevShopID;

    /**
     * 核销人ID【必传】【开发者ID】
     */
    @ApiModelProperty(value = "核销人ID【必传】【开发者ID】", required = true)
    private long OperatorID;

    /**
     * 核销人名称【必传】【开发者名称】
     */
    @ApiModelProperty(value = "核销人名称【必传】【开发者名称】", required = true)
    private String OperatorName;

    /**
     * POS机编号【选填】【第三方核销的时候传入的】
     */
    @ApiModelProperty(value = "POS机编号【选填】【第三方核销的时候传入的】", required = false)
    private String POSID;

    /**
     * 流水号【选填】【第三方核销的时候传入的】
     */
    @ApiModelProperty(value = "流水号【选填】【第三方核销的时候传入的】", required = false)
    private String TradeSerialNo;

    /**
     * 订单编号【选填】【第三方核销的时候传入的】
     */
    @ApiModelProperty(value = "订单编号【选填】【第三方核销的时候传入的】", required = false)
    private String OrderNo;

    /**
     * 第三方核销人【选填】【第三方核销的时候传入的】
     */
    @ApiModelProperty(value = "第三方核销人【选填】【第三方核销的时候传入的】", required = false)
    private String ThirdOperator;

    /**
     * 订单金额（门槛金额，如果传入此字段，则在核销有门槛金额的券时会做校验，不符合的无法核销）【选填】
     */
    @ApiModelProperty(value = "订单金额（门槛金额，如果传入此字段，则在核销有门槛金额的券时会做校验，不符合的无法核销）【选填】", required = false)
    private Double OrderAmount;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }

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

    public long getOperatorID() {
        return OperatorID;
    }

    public void setOperatorID(long operatorID) {
        OperatorID = operatorID;
    }

    public String getOperatorName() {
        return OperatorName;
    }

    public void setOperatorName(String operatorName) {
        OperatorName = operatorName;
    }

    public String getPOSID() {
        return POSID;
    }

    public void setPOSID(String posid) {
        POSID = posid;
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
