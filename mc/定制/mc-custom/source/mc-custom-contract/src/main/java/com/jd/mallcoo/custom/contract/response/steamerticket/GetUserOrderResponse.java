package com.jd.mallcoo.custom.contract.response.steamerticket;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetUserOrderResponse {

    @ApiModelProperty(value = "手机号")
    private String mobile;

    @ApiModelProperty(value = "昵称")
    private String nickName;

    @ApiModelProperty(value = "姓名")
    private String userName;

    @ApiModelProperty(value = "头像")
    private String avatar;

    @ApiModelProperty(value = "船名")
    private List<String> shipCodeList;

    @ApiModelProperty(value = "航次")
    private List<String> dateList;

    @ApiModelProperty(value = "航次")
    private List<String> voyageList;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public List<String> getShipCodeList() {
        return shipCodeList;
    }

    public void setShipCodeList(List<String> shipCodeList) {
        this.shipCodeList = shipCodeList;
    }

    public List<String> getDateList() {
        return dateList;
    }

    public void setDateList(List<String> dateList) {
        this.dateList = dateList;
    }

    public List<String> getVoyageList() {
        return voyageList;
    }

    public void setVoyageList(List<String> voyageList) {
        this.voyageList = voyageList;
    }
}
