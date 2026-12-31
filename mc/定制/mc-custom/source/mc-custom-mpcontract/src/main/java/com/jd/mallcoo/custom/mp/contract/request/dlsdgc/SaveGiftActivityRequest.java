package com.jd.mallcoo.custom.mp.contract.request.dlsdgc;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.response.dlsdgc.GiftBonusBand;
import com.jd.mallcoo.custom.mp.contract.response.dlsdgc.GiftCouponInfoResponse;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;

public class SaveGiftActivityRequest extends IdRequest {

    /*活动名称*/
    @ApiModelProperty(value = "活动名称")
    private String name;

    /*权重*/
    @ApiModelProperty(value = "权重")
    private Integer rank;

    /*背景图片*/
    @ApiModelProperty(value = "背景图片")
    private String image;

    /*活动开始时间*/
    @ApiModelProperty(value = "活动开始时间")
    private String startTimeStr;

    /*活动结束时间*/
    @ApiModelProperty(value = "活动结束时间")
    private String endTimeStr;

    /*积分清零时间*/
    @ApiModelProperty(value = "积分清零时间")
    private String clearTimeStr;

    /*兑礼详情*/
    @ApiModelProperty(value = "兑礼详情")
    private String describe;

    /*兑换规则*/
    @ApiModelProperty(value = "兑换规则")
    private String exchangeRules;

    /*活动状态*/
    //进行中 1
    //已下线 0
    @ApiModelProperty(value = "活动状态")
    private Integer status;

    /*设置积分档位区间*/
    @ApiModelProperty(value = "积分档位区间")
    private List<GiftBonusBand> bonusBandList;

    /*礼品商品券*/
    @ApiModelProperty(value = "礼品商品券")
    private List<GiftCouponInfoResponse> giftCouponInfoList;


    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getStartTimeStr() {
        return startTimeStr;
    }

    public void setStartTimeStr(String startTimeStr) {
        this.startTimeStr = startTimeStr;
    }

    public String getEndTimeStr() {
        return endTimeStr;
    }

    public void setEndTimeStr(String endTimeStr) {
        this.endTimeStr = endTimeStr;
    }

    public String getClearTimeStr() {
        return clearTimeStr;
    }

    public void setClearTimeStr(String clearTimeStr) {
        this.clearTimeStr = clearTimeStr;
    }

    public String getDescribe() {
        return describe;
    }

    public void setDescribe(String describe) {
        this.describe = describe;
    }

    public String getExchangeRules() {
        return exchangeRules;
    }

    public void setExchangeRules(String exchangeRules) {
        this.exchangeRules = exchangeRules;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public List<GiftBonusBand> getBonusBandList() {
        return bonusBandList;
    }

    public void setBonusBandList(List<GiftBonusBand> bonusBandList) {
        this.bonusBandList = bonusBandList;
    }

    public List<GiftCouponInfoResponse> getGiftCouponInfoList() {
        return giftCouponInfoList;
    }

    public void setGiftCouponInfoList(List<GiftCouponInfoResponse> giftCouponInfoList) {
        this.giftCouponInfoList = giftCouponInfoList;
    }
}
