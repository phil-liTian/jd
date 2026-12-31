package com.jd.mallcoo.service.contract.dto.v2.openapi.param;

import com.jd.mallcoo.service.contract.dto.v2.openapi.entity.BatchUseCoupon_In;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 开放平台 批量核销卡券接口 入参
 */
@ApiModel("开放平台 批量核销卡券接口 入参")
public class BatchUseCouponParam {

    @ApiModelProperty(value = "商场ID【必传】", required = true)
    private long MallID;

    @ApiModelProperty(value = "核销方【必传】（VerificationType 枚举类型）", required = true)
    private int Verification;

    @ApiModelProperty(value = "猫酷核销商户ID【商户核销三选一】", required = false)
    private long McShopID;

    @ApiModelProperty(value = "CRM商户编号【商户核销三选一】", required = false)
    private String CrmShopID;

    @ApiModelProperty(value = "开发者商户编号【商户核销三选一】", required = false)
    private String DevShopID;

    @ApiModelProperty(value = "是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】", required = true)
    private boolean IsAllSuccess;

    @ApiModelProperty(value = "核销详情集合【必传】", required = true)
    private List<BatchUseCoupon_In> UseInfoList;

    @ApiModelProperty(value = "核销人ID【必传】", required = true)
    private long OperatorID;

    @ApiModelProperty(value = "核销人名称【必传】", required = true)
    private String OperatorName;

    @ApiModelProperty(value = "POS机编号【选填】", required = false)
    private String POSID;

    @ApiModelProperty(value = "流水号【选填】", required = false)
    private String TradeSerialNo;

    @ApiModelProperty(value = "订单编号【选填】", required = false)
    private String OrderNo;

    @ApiModelProperty(value = "第三方核销人【选填】", required = false)
    private String ThirdOperator;

    @ApiModelProperty(value = "订单金额（门槛金额，如果传入此字段，则在核销有门槛金额的券时会做校验，不符合的无法核销）【选填】", required = false)
    private Double OrderAmount;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int Verification) {
        this.Verification = Verification;
    }

    public long getMcShopID() {
        return McShopID;
    }

    public void setMcShopID(long McShopID) {
        this.McShopID = McShopID;
    }

    public String getCrmShopID() {
        return CrmShopID;
    }

    public void setCrmShopID(String CrmShopID) {
        this.CrmShopID = CrmShopID;
    }

    public String getDevShopID() {
        return DevShopID;
    }

    public void setDevShopID(String DevShopID) {
        this.DevShopID = DevShopID;
    }

    public boolean getIsAllSuccess() {
        return IsAllSuccess;
    }

    public void setIsAllSuccess(boolean IsAllSuccess) {
        this.IsAllSuccess = IsAllSuccess;
    }

    public List<BatchUseCoupon_In> getUseInfoList() {
        return UseInfoList;
    }

    public void setUseInfoList(List<BatchUseCoupon_In> UseInfoList) {
        this.UseInfoList = UseInfoList;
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
}
