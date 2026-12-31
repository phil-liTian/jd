package com.jd.mallcoo.service.contract.dto.v1.donation.model;

import com.jd.mallcoo.service.contract.dto.v1.donation.entity.DonationCouponInfoModel;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 获取指定转赠信息 接口回参
 */
@ApiModel("获取指定转赠信息 接口回参")
public class GetDonationInfoByNoModel {

    @ApiModelProperty(value = "转赠标识号", required = false)
    private String DonationNo;

    @ApiModelProperty(value = "赠与人UID", required = false)
    private long BestowUserID;

    @ApiModelProperty(value = "赠与人姓名[CardVoucherInfo.UserName]", required = false)
    private String BestowName;

    @ApiModelProperty(value = "赠与人手机号[CardVoucherInfo.Mobile]", required = false)
    private String BestowMobile;

    @ApiModelProperty(value = "赠与人UID", required = false)
    private long AcceptUserID;

    @ApiModelProperty(value = "赠与人姓名", required = false)
    private String AcceptName;

    @ApiModelProperty(value = "赠与人手机号", required = false)
    private String AcceptMobile;

    @ApiModelProperty(value = "受赠领取时间", required = false)
    private LocalDateTime AcceptTime;

    @ApiModelProperty(value = "转赠状态（DonationState枚举）", required = false)
    private int DonationState;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "商场名称", required = false)
    private String MallName;

    @ApiModelProperty(value = "商场Logo", required = false)
    private String MallLogo;

    @ApiModelProperty(value = "用户头像", required = false)
    private String BestowLogo;

    @ApiModelProperty(value = "对应券相关信息", required = false)
    private DonationCouponInfoModel DonationCouponInfo;

    public String getDonationNo() {
        return DonationNo;
    }

    public void setDonationNo(String donationNo) {
        DonationNo = donationNo;
    }

    public long getBestowUserID() {
        return BestowUserID;
    }

    public void setBestowUserID(long bestowUserID) {
        BestowUserID = bestowUserID;
    }

    public String getBestowName() {
        return BestowName;
    }

    public void setBestowName(String bestowName) {
        BestowName = bestowName;
    }

    public String getBestowMobile() {
        return BestowMobile;
    }

    public void setBestowMobile(String bestowMobile) {
        BestowMobile = bestowMobile;
    }

    public long getAcceptUserID() {
        return AcceptUserID;
    }

    public void setAcceptUserID(long acceptUserID) {
        AcceptUserID = acceptUserID;
    }

    public String getAcceptName() {
        return AcceptName;
    }

    public void setAcceptName(String acceptName) {
        AcceptName = acceptName;
    }

    public String getAcceptMobile() {
        return AcceptMobile;
    }

    public void setAcceptMobile(String acceptMobile) {
        AcceptMobile = acceptMobile;
    }

    public LocalDateTime getAcceptTime() {
        return AcceptTime;
    }

    public void setAcceptTime(LocalDateTime acceptTime) {
        AcceptTime = acceptTime;
    }

    public int getDonationState() {
        return DonationState;
    }

    public void setDonationState(int donationState) {
        DonationState = donationState;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getMallName() {
        return MallName;
    }

    public void setMallName(String mallName) {
        MallName = mallName;
    }

    public String getMallLogo() {
        return MallLogo;
    }

    public void setMallLogo(String mallLogo) {
        MallLogo = mallLogo;
    }

    public String getBestowLogo() {
        return BestowLogo;
    }

    public void setBestowLogo(String bestowLogo) {
        BestowLogo = bestowLogo;
    }

    public DonationCouponInfoModel getDonationCouponInfo() {
        return DonationCouponInfo;
    }

    public void setDonationCouponInfo(DonationCouponInfoModel donationCouponInfo) {
        DonationCouponInfo = donationCouponInfo;
    }


}
