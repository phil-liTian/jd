package com.jd.mallcoo.service.contract.dto.v2.openapi.model;

import java.time.LocalDateTime;
import java.util.List;

import com.jd.mallcoo.service.contract.dto.v2.openapi.entity.BatchUseCoupon_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 开放平台 批量核销卡券接口
 */
@ApiModel("开放平台 批量核销卡券接口")
public class BatchUseCouponModel {

    @ApiModelProperty(value = "猫酷核销商户ID", required = false)
    private long McShopID;

    @ApiModelProperty(value = "CRM商户编号", required = false)
    private String CrmShopID;

    @ApiModelProperty(value = "开发者商户编号", required = false)
    private String DevShopID;

    @ApiModelProperty(value = "POS机编号", required = false)
    private String POSID;

    @ApiModelProperty(value = "流水号", required = false)
    private String TradeSerialNo;

    @ApiModelProperty(value = "订单编号", required = false)
    private String OrderNo;

    @ApiModelProperty(value = "第三方核销人名称", required = false)
    private String ThirdOperator;

    @ApiModelProperty(value = "订单金额【第三方核销的时候传入的】", required = false)
    private Double OrderAmount;

    @ApiModelProperty(value = "核销详情集合", required = false)
    private List<BatchUseCoupon_Out> UseInfoList;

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

    public List<BatchUseCoupon_Out> getUseInfoList() {
        return UseInfoList;
    }

    public void setUseInfoList(List<BatchUseCoupon_Out> useInfoList) {
        UseInfoList = useInfoList;
    }
}
