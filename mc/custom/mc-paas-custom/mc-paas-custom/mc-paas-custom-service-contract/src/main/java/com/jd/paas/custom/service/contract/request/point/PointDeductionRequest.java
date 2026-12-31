package com.jd.paas.custom.service.contract.request.point;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class PointDeductionRequest extends BaseMallIDRequest {

    /**
     * 开发者应用ID
     */
    @ApiModelProperty(value = "开发者应用ID")
    @JsonProperty("AppId")
    private String appId;

    /**
     * 该商户在猫酷系统中的唯一编号（与CrmShopID、DevShopID任其选一必填）
     */
    @ApiModelProperty(value = "该商户在猫酷系统中的唯一编号（与CrmShopID、DevShopID任其选一必填）")
    @JsonProperty("McShopID")
    private Long mcShopID;

    /**
     * 该商户在商场CRM系统中的唯一编号（与ShopID、DevShopID任其选一必填）
     */
    @ApiModelProperty(value = "该商户在商场CRM系统中的唯一编号（与ShopID、DevShopID任其选一必填）")
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 该商户在本开发者中的唯一编号，若使用此编号，则需提前将商户对应编号导入猫酷系统（与ShopID、CrmShopID任其选一必填）
     */
    @ApiModelProperty(value = "该商户在本开发者中的唯一编号，若使用此编号，则需提前将商户对应编号导入猫酷系统（与ShopID、CrmShopID任其选一必填）")
    @JsonProperty("DevShopID")
    private String devShopID;

    /**
     * 金额
     */
    @ApiModelProperty(value = "金额")
    @JsonProperty("Amount")
    private double amount;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    @JsonProperty("CardNo")
    private String cardNo;

    @ApiModelProperty(value = "用户ID")
    @JsonProperty("UserID")
    private Long userID;


    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public Long getMcShopID() {
        return mcShopID;
    }

    public void setMcShopID(Long mcShopID) {
        this.mcShopID = mcShopID;
    }

    public String getCrmShopID() {
        return crmShopID;
    }

    public void setCrmShopID(String crmShopID) {
        this.crmShopID = crmShopID;
    }

    public String getDevShopID() {
        return devShopID;
    }

    public void setDevShopID(String devShopID) {
        this.devShopID = devShopID;
    }

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }
}
