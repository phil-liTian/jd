package com.jd.mallcoo.custom.contract.response.cddyc;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.CouponInformationModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class GetGiftPackageConfig {

    @ApiModelProperty(value = "是否有可领取礼品")
    private boolean hasGift;

    public boolean isHasGift() {
        return hasGift;
    }

    public void setHasGift(boolean hasGift) {
        this.hasGift = hasGift;
    }

    /**
     * 规则编码
     */
    @ApiModelProperty(value = "规则编码")
    private String ruleNo;

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    /*是否有开启新人礼包*/
    @ApiModelProperty(value = "是否有开启新人礼包")
    private boolean hasOpenPackage;

    /**
     * 有效期
     */
    @ApiModelProperty(value = "有效期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime startTime;
    /**
     * 有效期
     */
    @ApiModelProperty(value = "有效期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private  LocalDateTime endTime;


    /*资料信息*/
    @ApiModelProperty(value = "资料信息")
    private String info;

    /**
     * 券配置
     */
    @ApiModelProperty(value = "券配置")
    private List<CouponInformationModel> couponInfoList;

    public boolean isHasOpenPackage() {
        return hasOpenPackage;
    }

    public void setHasOpenPackage(boolean hasOpenPackage) {
        this.hasOpenPackage = hasOpenPackage;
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

    public String getInfo() {
        return info;
    }

    public void setInfo(String info) {
        this.info = info;
    }

    public List<CouponInformationModel> getCouponInfoList() {
        return couponInfoList;
    }

    public void setCouponInfoList(List<CouponInformationModel> couponInfoList) {
        this.couponInfoList = couponInfoList;
    }


}
