package com.jd.mallcoo.custom.contract.response.xingheCZK;

import com.jd.mallcoo.custom.contract.dto.jinguanghua.TopImageModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetMyStoredCardResponse {

    @ApiModelProperty(value = "是否开通提货卡")
    private boolean isActivate;

    @ApiModelProperty(value = "电子卡包协议说明")
    private String agreementDescription;

    @ApiModelProperty(value = "开卡广告图")
    private TopImageModel openCardTopImage;
    private List<TopImageModel> openCardImageList;


    @ApiModelProperty(value = "已开卡充值广告图")
    private List<TopImageModel> rechargeAdImageList;

    @ApiModelProperty(value = "用户名")
    private String  userName;

    @ApiModelProperty(value = "昵称")
    private String nickName;

    @ApiModelProperty(value = "头像")
    private String avatar;

    @ApiModelProperty(value = "显示余额")
    private Boolean showBalance;


    @ApiModelProperty(value = "总余额")
    private String totalAmount;

    public String getAgreementDescription() {
        return agreementDescription;
    }

    public void setAgreementDescription(String agreementDescription) {
        this.agreementDescription = agreementDescription;
    }

    public TopImageModel getOpenCardTopImage() {
        return openCardTopImage;
    }

    public void setOpenCardTopImage(TopImageModel openCardTopImage) {
        this.openCardTopImage = openCardTopImage;
    }

    public String getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(String totalAmount) {
        this.totalAmount = totalAmount;
    }

    public boolean isActivate() {
        return isActivate;
    }

    public void setActivate(boolean activate) {
        isActivate = activate;
    }

    public List<TopImageModel> getOpenCardImageList() {
        return openCardImageList;
    }

    public void setOpenCardImageList(List<TopImageModel> openCardImageList) {
        this.openCardImageList = openCardImageList;
    }

    public List<TopImageModel> getRechargeAdImageList() {
        return rechargeAdImageList;
    }

    public void setRechargeAdImageList(List<TopImageModel> rechargeAdImageList) {
        this.rechargeAdImageList = rechargeAdImageList;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public Boolean getShowBalance() {
        return showBalance;
    }

    public void setShowBalance(Boolean showBalance) {
        this.showBalance = showBalance;
    }
}
