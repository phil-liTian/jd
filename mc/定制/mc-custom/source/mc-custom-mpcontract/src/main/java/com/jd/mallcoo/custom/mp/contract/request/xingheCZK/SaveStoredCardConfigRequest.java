package com.jd.mallcoo.custom.mp.contract.request.xingheCZK;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfoV3Dto;
import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.TopImageModel;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.PointDeductionModel;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.RechargeAmountModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class SaveStoredCardConfigRequest extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 活动名称
     */
    @ApiModelProperty(value = "活动名称")
    private String activityTitle;

    public String getActivityTitle() {
        return activityTitle;
    }

    public void setActivityTitle(String activityTitle) {
        this.activityTitle = activityTitle;
    }

    /**
     * 开卡广告图
     */
    @ApiModelProperty(value = "开卡广告图")
    private List<TopImageModel> openCardImageList;

    /**
     * 充值广告图
     */
    @ApiModelProperty(value = "充值广告图")
    private List<TopImageModel> rechargeAdImageList;

    /**
     * 顶部轮播文案配置
     */
    @ApiModelProperty(value = "顶部轮播文案配置")
    private List<String> topCarouselConfig;


    /**
     * 转增时效全局配置
     */
    @ApiModelProperty(value = "转增时效全局配置")
    private Integer transferValidity;

    /**
     * 客服电话
     */
    @ApiModelProperty(value = "客服电话")
    private String serviceTel;

    /**
     * 适用商户
     */
    @ApiModelProperty(value = "适用商户")
    private List<ShopInfoV3Dto> shopInfoList;

    /**
     * 储值卡使用规则
     */
    @ApiModelProperty(value = "储值卡使用规则")
    private String usageRules;

    /**
     * 卡详情 底部文案
     */
    @ApiModelProperty(value = "卡详情 底部文案")
    private String bottomTip;

    /**
     * 电子卡包协议说明
     */
    @ApiModelProperty(value = "电子卡包协议说明")
    private String agreementDescription;

    /**
     * 充值类型
     * 1：优惠价充值
     * 2：充值送赠金
     */
    @ApiModelProperty(value = "充值类型")
    private Integer rechargeType;

    /**
     * 充值金额配置
     */
    @ApiModelProperty(value = "充值金额配置")
    private List<RechargeAmountModel> rechargeAmountConfig;

    /**
     * 可用优惠券
     */
    @ApiModelProperty(value = "可用优惠券")
    private boolean isUsableCoupons;

    /**
     * 可用积分
     */
    @ApiModelProperty(value = "可用积分")
    private boolean isUsableBonus;

    /**
     * 积分兑换比例
     */
    @ApiModelProperty(value = "积分兑换比例")
    private Integer pointsRatio;

    /**
     * 成功页广告图
     */
    @ApiModelProperty(value = "成功页广告图")
    private List<TopImageModel> successAdImageList;


    /**
     * 支付顺序说明配置
     */
    @ApiModelProperty(value = "支付顺序说明配置 ")
    private String paymentOrderDescription;

    /**
     * 卡包支付说明
     */
    @ApiModelProperty(value = "卡包支付说明")
    private String paymentDescription;

    /**
     * 绑卡指引
     */
    @ApiModelProperty(value = "绑卡指引")
    private String cardBindingGuide;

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

    public List<String> getTopCarouselConfig() {
        return topCarouselConfig;
    }

    public void setTopCarouselConfig(List<String> topCarouselConfig) {
        this.topCarouselConfig = topCarouselConfig;
    }

    public Integer getTransferValidity() {
        return transferValidity;
    }

    public void setTransferValidity(Integer transferValidity) {
        this.transferValidity = transferValidity;
    }

    public String getServiceTel() {
        return serviceTel;
    }

    public void setServiceTel(String serviceTel) {
        this.serviceTel = serviceTel;
    }

    public List<ShopInfoV3Dto> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoV3Dto> shopInfoList) {
        this.shopInfoList = shopInfoList;
    }

    public String getUsageRules() {
        return usageRules;
    }

    public void setUsageRules(String usageRules) {
        this.usageRules = usageRules;
    }

    public String getBottomTip() {
        return bottomTip;
    }

    public void setBottomTip(String bottomTip) {
        this.bottomTip = bottomTip;
    }

    public String getAgreementDescription() {
        return agreementDescription;
    }

    public void setAgreementDescription(String agreementDescription) {
        this.agreementDescription = agreementDescription;
    }

    public Integer getRechargeType() {
        return rechargeType;
    }

    public void setRechargeType(Integer rechargeType) {
        this.rechargeType = rechargeType;
    }

    public List<RechargeAmountModel> getRechargeAmountConfig() {
        return rechargeAmountConfig;
    }

    public void setRechargeAmountConfig(List<RechargeAmountModel> rechargeAmountConfig) {
        this.rechargeAmountConfig = rechargeAmountConfig;
    }

    public boolean isUsableCoupons() {
        return isUsableCoupons;
    }

    public void setUsableCoupons(boolean usableCoupons) {
        isUsableCoupons = usableCoupons;
    }

    public boolean isUsableBonus() {
        return isUsableBonus;
    }

    public void setUsableBonus(boolean usableBonus) {
        isUsableBonus = usableBonus;
    }

    public Integer getPointsRatio() {
        return pointsRatio;
    }

    public void setPointsRatio(Integer pointsRatio) {
        this.pointsRatio = pointsRatio;
    }

    public List<TopImageModel> getSuccessAdImageList() {
        return successAdImageList;
    }

    public void setSuccessAdImageList(List<TopImageModel> successAdImageList) {
        this.successAdImageList = successAdImageList;
    }

    public String getPaymentOrderDescription() {
        return paymentOrderDescription;
    }

    public void setPaymentOrderDescription(String paymentOrderDescription) {
        this.paymentOrderDescription = paymentOrderDescription;
    }

    public String getPaymentDescription() {
        return paymentDescription;
    }

    public void setPaymentDescription(String paymentDescription) {
        this.paymentDescription = paymentDescription;
    }

    public String getCardBindingGuide() {
        return cardBindingGuide;
    }

    public void setCardBindingGuide(String cardBindingGuide) {
        this.cardBindingGuide = cardBindingGuide;
    }

}
