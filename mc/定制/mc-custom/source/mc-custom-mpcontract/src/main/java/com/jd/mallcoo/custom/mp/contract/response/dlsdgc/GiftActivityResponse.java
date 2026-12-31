package com.jd.mallcoo.custom.mp.contract.response.dlsdgc;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class GiftActivityResponse extends BaseDto {

    @ApiModelProperty(value = "可用积分")
    private Double usableBonus;
    @ApiModelProperty(value = "会员卡号")
    private String cardNo;
    @ApiModelProperty(value = "用户名")
    private String nickName;
    @ApiModelProperty(value = "会员卡级")
    private String level;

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
    private LocalDateTime startTime;

    /*活动结束时间*/
    @ApiModelProperty(value = "活动结束时间")
    private LocalDateTime endTime;

    /*积分清零时间*/
    @ApiModelProperty(value = "积分清零时间")
    private LocalDateTime clearTime;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("活动开始时间")
    private String startTimeStr;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("活动结束时间")
    private String endTimeStr;

    /*积分清零时间*/
    @ApiModelProperty(value = "积分清零时间")
    private String clearTimeStr;

    /**
     * 兑礼详情
     */
    @ApiModelProperty("兑礼详情")
    private String describe;

    /**
     * 活动规则
     */
    @ApiModelProperty("活动规则")
    private String exchangeRules;


    /**
     * 记录创建时间
     */
    @ApiModelProperty("更新时间")
    private String updateTimeStr;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("创建时间")
    private String createTimeStr;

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

    public Double getUsableBonus() {
        return usableBonus;
    }

    public void setUsableBonus(Double usableBonus) {
        this.usableBonus = usableBonus;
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

    public String getLevel() {
        return level;
    }

    public void setLevel(String level) {
        this.level = level;
    }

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

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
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

    public LocalDateTime getClearTime() {
        return clearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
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

    public String getUpdateTimeStr() {
        return updateTimeStr;
    }

    public void setUpdateTimeStr(String updateTimeStr) {
        this.updateTimeStr = updateTimeStr;
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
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
