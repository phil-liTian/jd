package com.jd.mallcoo.custom.contract.dto.shangjia;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;

import java.util.List;

@ApiModel(value = "尚嘉中心-车场获取优惠信息")
public class ParkDiscountResponse {

    /**
     * 车牌类型：1：普通车牌；2：至尊车牌；
     */
    @JsonProperty("Type")
    private Integer type;

    @JsonProperty("CardNo")
    private String cardNo;

    @JsonProperty("NickName")
    private String nickName;

    @JsonProperty("Avatar")
    private String avatar;

    @JsonProperty("CardName")
    private String cardName;

    @JsonProperty("Score")
    private Double score;

    @JsonProperty("CardTypeID")
    private int cardTypeID;

//    @JsonProperty("CouponInfoList")
//    private List<ParkDiscountCouponInfoModel> couponInfoList;

    @JsonProperty("PointDiscount")
    private ParkDiscountPointInfoModel pointDiscount;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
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

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public Double getScore() {
        return score;
    }

    public void setScore(Double score) {
        this.score = score;
    }

    public int getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(int cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

//    public List<ParkDiscountCouponInfoModel> getCouponInfoList() {
//        return couponInfoList;
//    }
//
//    public void setCouponInfoList(List<ParkDiscountCouponInfoModel> couponInfoList) {
//        this.couponInfoList = couponInfoList;
//    }

    public ParkDiscountPointInfoModel getPointDiscount() {
        return pointDiscount;
    }

    public void setPointDiscount(ParkDiscountPointInfoModel pointDiscount) {
        this.pointDiscount = pointDiscount;
    }
}
