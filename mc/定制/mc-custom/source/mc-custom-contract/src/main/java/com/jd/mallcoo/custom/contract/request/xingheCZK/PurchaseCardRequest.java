package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

public class PurchaseCardRequest extends BaseUserIdRequest {

    /**
     * 登记编号 //关联值 充值表/购卡订单表
     */
    @ApiModelProperty(value = "登记编号")
    private String registrationNo;

    @ApiModelProperty(value = "储值卡活动ID")
    private long cardActivityID;

    @ApiModelProperty(value = "购买数量")
    private int num;


    @ApiModelProperty(value = "抵扣券-券码")
    private List<String> vCodeList;

    @ApiModelProperty(value = "使用积分")
    private Integer useBonus;

    @ApiModelProperty(value = "支付回调地址")
    private String callbackUrl;

    public String getCallbackUrl() {
        return callbackUrl;
    }

    public void setCallbackUrl(String callbackUrl) {
        this.callbackUrl = callbackUrl;
    }

    public List<String> getvCodeList() {
        return vCodeList;
    }

    public void setvCodeList(List<String> vCodeList) {
        this.vCodeList = vCodeList;
    }

    public Integer getUseBonus() {
        return useBonus;
    }

    public void setUseBonus(Integer useBonus) {
        this.useBonus = useBonus;
    }

    public String getRegistrationNo() {
        return registrationNo;
    }

    public void setRegistrationNo(String registrationNo) {
        this.registrationNo = registrationNo;
    }

    public long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(long cardActivityID) {
        this.cardActivityID = cardActivityID;
    }

    public int getNum() {
        return num;
    }

    public void setNum(int num) {
        this.num = num;
    }
}
