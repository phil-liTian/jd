package com.jd.mallcoo.custom.mp.contract.response.yubei;

import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class WYDrawLotsDetailResponse extends WYDrawLotsResponse{

    @ApiModelProperty(value = "所需积分")
    private Double bonus;

    @ApiModelProperty(value = "券信息")
    private CouponInformationModel couponInfo;

    @ApiModelProperty(value = "小程序分享配置ShareImage")
    private String shareImage;
    @ApiModelProperty(value = "小程序分享配置ShareTitle")
    private String shareTitle;
    @ApiModelProperty(value = "小程序分享配置ShareContent")
    private String shareContent;

    @ApiModelProperty(value = "卡级配置,支持卡级")
    private List<Integer> memberCardConfigList;

    @ApiModelProperty(value = "备注")
    private String remarks;

    @ApiModelProperty(value = "商品图")
    private String image;
    @ApiModelProperty(value = "商品头图")
    private String detailImage;

    @ApiModelProperty(value = "商品介绍")
    private String detail;

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public CouponInformationModel getCouponInfo() {
        return couponInfo;
    }

    public void setCouponInfo(CouponInformationModel couponInfo) {
        this.couponInfo = couponInfo;
    }

    public String getShareImage() {
        return shareImage;
    }

    public void setShareImage(String shareImage) {
        this.shareImage = shareImage;
    }

    public String getShareTitle() {
        return shareTitle;
    }

    public void setShareTitle(String shareTitle) {
        this.shareTitle = shareTitle;
    }

    public String getShareContent() {
        return shareContent;
    }

    public void setShareContent(String shareContent) {
        this.shareContent = shareContent;
    }

    public List<Integer> getMemberCardConfigList() {
        return memberCardConfigList;
    }

    public void setMemberCardConfigList(List<Integer> memberCardConfigList) {
        this.memberCardConfigList = memberCardConfigList;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getDetailImage() {
        return detailImage;
    }

    public void setDetailImage(String detailImage) {
        this.detailImage = detailImage;
    }

    public String getDetail() {
        return detail;
    }

    public void setDetail(String detail) {
        this.detail = detail;
    }
}
