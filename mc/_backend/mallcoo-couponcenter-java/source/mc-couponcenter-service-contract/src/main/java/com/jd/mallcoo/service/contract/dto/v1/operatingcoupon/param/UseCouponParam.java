package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.UseCoupon_Input;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 券核销接口 入参
 */
@ApiModel("券核销接口 入参")
public class UseCouponParam {

    @ApiModelProperty(value = "商场ID【必传】", required = true)
    private long MallID;

    @ApiModelProperty(value = "商场名称【必传】", required = true)
    private String MallName;

    @ApiModelProperty(value = "核销商户ID【商户核销时必填】", required = true)
    private long UseShopID;

    @ApiModelProperty(value = "核销商户名称【商户核销时必填】", required = true)
    private String UseShopName;

    @ApiModelProperty(value = "是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】", required = true)
    private boolean IsAllSuccess;

    @ApiModelProperty(value = "核销来源【必传】（CouponChangeChannelV2枚举）", required = true)
    private int ChangeChannel;

    @ApiModelProperty(value = "变更平台【必传】（CouponChangePlatformV2枚举）", required = true)
    private int ChangePlatform;

    @ApiModelProperty(value = "核销详情集合【必传】", required = true)
    private List<UseCoupon_Input> UseInfoList;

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

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getMallName() {
        return MallName;
    }

    public void setMallName(String mallName) {
        MallName = mallName;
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

    public boolean getIsAllSuccess() {
        return IsAllSuccess;
    }

    public void setIsAllSuccess(boolean isAllSuccess) {
        IsAllSuccess = isAllSuccess;
    }

    public int getChangeChannel() {
        return ChangeChannel;
    }

    public void setChangeChannel(int changeChannel) {
        ChangeChannel = changeChannel;
    }

    public int getChangePlatform() {
        return ChangePlatform;
    }

    public void setChangePlatform(int changePlatform) {
        ChangePlatform = changePlatform;
    }

    public List<UseCoupon_Input> getUseInfoList() {
        return UseInfoList;
    }

    public void setUseInfoList(List<UseCoupon_Input> useInfoList) {
        UseInfoList = useInfoList;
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
