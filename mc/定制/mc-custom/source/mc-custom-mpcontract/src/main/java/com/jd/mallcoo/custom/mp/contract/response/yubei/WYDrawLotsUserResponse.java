package com.jd.mallcoo.custom.mp.contract.response.yubei;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class WYDrawLotsUserResponse {

    @ApiModelProperty(value = "用户ID")
    private long userId;

    @ApiModelProperty(value = "当前会员卡名称")
    private String cardTitle;

    @ApiModelProperty(value = "积分")
    private double bonus;

    @ApiModelProperty(value = "卡号")
    private String cardNo;

    @ApiModelProperty(value = "手机号")
    private String mobile;

    @ApiModelProperty(value = "抽签商品")
    private List<WYDrawLotsResponse> drawLotsList;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public List<WYDrawLotsResponse> getDrawLotsList() {
        return drawLotsList;
    }

    public void setDrawLotsList(List<WYDrawLotsResponse> drawLotsList) {
        this.drawLotsList = drawLotsList;
    }
}
