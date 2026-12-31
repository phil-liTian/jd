package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model;

import java.util.ArrayList;
import java.util.List;

import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.CouponInfo_CheckVCode;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.ShopInfo_CheckVCode;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 校验VCode出参
 */
@ApiModel("校验VCode出参")
public class CheckVCodeModel {

    @ApiModelProperty(value = "券名称(标题)", required = false)
    private String Name;

    @ApiModelProperty(value = "卡券模板ID", required = false)
    private long CardVoucherRuleID;

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "简介", required = false)
    private String Desc;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）", required = false)
    private int Verification;

    @ApiModelProperty(value = "使用时段", required = false)
    private String UsePartTime;

    @ApiModelProperty(value = "客服电话", required = false)
    private String ConsumerHotline;

    @ApiModelProperty(value = "使用须知", required = false)
    private String UseDesc;

    @ApiModelProperty(value = "可被使用的券信息", required = false)
    private List<CouponInfo_CheckVCode> CouponInfos;

    @ApiModelProperty(value = "可使用店铺集合", required = false)
    private List<ShopInfo_CheckVCode> ShopInfo;

    public CheckVCodeModel() {
        CouponInfos = new ArrayList<>();
        ShopInfo = new ArrayList<>();
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public long getCardVoucherRuleID() {
        return CardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long CardVoucherRuleID) {
        this.CardVoucherRuleID = CardVoucherRuleID;
    }

    public String getSubtitle() {
        return Subtitle;
    }

    public void setSubtitle(String Subtitle) {
        this.Subtitle = Subtitle;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String Desc) {
        this.Desc = Desc;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int Verification) {
        this.Verification = Verification;
    }

    public String getUsePartTime() {
        return UsePartTime;
    }

    public void setUsePartTime(String UsePartTime) {
        this.UsePartTime = UsePartTime;
    }

    public String getConsumerHotline() {
        return ConsumerHotline;
    }

    public void setConsumerHotline(String ConsumerHotline) {
        this.ConsumerHotline = ConsumerHotline;
    }

    public String getUseDesc() {
        return UseDesc;
    }

    public void setUseDesc(String UseDesc) {
        this.UseDesc = UseDesc;
    }

    public List<CouponInfo_CheckVCode> getCouponInfos() {
        return CouponInfos;
    }

    public void setCouponInfos(List<CouponInfo_CheckVCode> CouponInfos) {
        this.CouponInfos = CouponInfos;
    }

    public List<ShopInfo_CheckVCode> getShopInfo() {
        return ShopInfo;
    }

    public void setShopInfo(List<ShopInfo_CheckVCode> ShopInfo) {
        this.ShopInfo = ShopInfo;
    }
}
