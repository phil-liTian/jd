package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 核销详情[券核销接口]【输出】
 */
@ApiModel("核销详情[券核销接口]【输出】")
public class UseCoupon_Out {

    /**
     * 券码
     */
    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    /**
     * 券模板ID
     */
    @ApiModelProperty(value = "券模板ID", required = false)
    private long CVRID;

    /**
     * 券模板编号
     */
    @ApiModelProperty(value = "券模板编号", required = false)
    private String CVRNo;

    /**
     * 核销商户ID
     */
    @ApiModelProperty(value = "核销商户ID", required = false)
    private long UseShopID;

    /**
     * 核销商户名称
     */
    @ApiModelProperty(value = "核销商户名称", required = false)
    private String UseShopName;

    /**
     * 核销人ID
     */
    @ApiModelProperty(value = "核销人ID", required = false)
    private long OperatorID;

    /**
     * 核销人名称
     */
    @ApiModelProperty(value = "核销人名称", required = false)
    private String OperatorName;

    /**
     * 核销时间
     */
    @ApiModelProperty(value = "核销时间", required = false)
    private LocalDateTime OperatorTime;

    /**
     * POS机编号
     */
    @ApiModelProperty(value = "POS机编号", required = false)
    private String POSID;

    /**
     * 流水号
     */
    @ApiModelProperty(value = "流水号", required = false)
    private String TradeSerialNo;

    /**
     * 订单编号
     */
    @ApiModelProperty(value = "订单编号", required = false)
    private String OrderNo;

    /**
     * 第三方核销人
     */
    @ApiModelProperty(value = "第三方核销人", required = false)
    private String ThirdOperator;

    /**
     * 订单金额
     */
    @ApiModelProperty(value = "订单金额", required = false)
    private Double OrderAmount;

    /**
     * 核销结果代码
     */
    @ApiModelProperty(value = "核销结果代码（APIClientCode枚举）", required = false)
    private int Code;

    /**
     * 核销结果描述
     */
    @ApiModelProperty(value = "核销结果描述", required = false)
    private String CodeMsg;

    /**
     * 券平台类别
     */
    @ApiModelProperty(value = "券平台类别（PlatformType 枚举类型）", required = false)
    private int PlatformType;

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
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

    public void setUseShopID(long useShopID) {
        UseShopID = useShopID;
    }

    public String getUseShopName() {
        return UseShopName;
    }

    public void setUseShopName(String useShopName) {
        UseShopName = useShopName;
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

    public int getCode() {
        return Code;
    }

    public void setCode(int code) {
        Code = code;
    }

    public String getCodeMsg() {
        return CodeMsg;
    }

    public void setCodeMsg(String codeMsg) {
        CodeMsg = codeMsg;
    }

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int platformType) {
        PlatformType = platformType;
    }
}
