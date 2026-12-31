package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.donation.model;

import java.time.LocalDateTime;
import java.util.Date;

/**
 * 根据转赠编号获取转赠信息DTO
 */
public class GetDonationInfoByNoDTO {

    /**
     * 转赠标识号
     */
    private String donationNo;

    /**
     * 赠与人UID
     */
    private Long bestowUserID;

    /**
     * 赠与人姓名[CardVoucherInfo.UserName]
     */
    private String bestowName;

    /**
     * 赠与人手机号[CardVoucherInfo.Mobile]
     */
    private String bestowMobile;

    /**
     * 受赠人UID
     */
    private Long acceptUserID;

    /**
     * 受赠人姓名
     */
    private String acceptName;

    /**
     * 受赠人手机号
     */
    private String acceptMobile;

    /**
     * 受赠领取时间
     */
    private LocalDateTime acceptTime;

    /**
     * 转赠状态
     */
    private Integer donationState;

    /**
     * 组织架构节点ID
     */
    private Long nodeID;

    /**
     * 组织架构节点名
     */
    private String nodeName;

    /**
     * 用户头像
     */
    private String bestowLogo;

    /**
     * 当前用户是否已登陆
     */
    private Boolean isLogin;

    /**
     * 对应券相关信息
     */
    private DonationCouponInfoModel donationCouponInfo;

    public String getDonationNo() {
        return donationNo;
    }

    public void setDonationNo(String donationNo) {
        this.donationNo = donationNo;
    }

    public Long getBestowUserID() {
        return bestowUserID;
    }

    public void setBestowUserID(Long bestowUserID) {
        this.bestowUserID = bestowUserID;
    }

    public String getBestowName() {
        return bestowName;
    }

    public void setBestowName(String bestowName) {
        this.bestowName = bestowName;
    }

    public String getBestowMobile() {
        return bestowMobile;
    }

    public void setBestowMobile(String bestowMobile) {
        this.bestowMobile = bestowMobile;
    }

    public Long getAcceptUserID() {
        return acceptUserID;
    }

    public void setAcceptUserID(Long acceptUserID) {
        this.acceptUserID = acceptUserID;
    }

    public String getAcceptName() {
        return acceptName;
    }

    public void setAcceptName(String acceptName) {
        this.acceptName = acceptName;
    }

    public String getAcceptMobile() {
        return acceptMobile;
    }

    public void setAcceptMobile(String acceptMobile) {
        this.acceptMobile = acceptMobile;
    }

    public LocalDateTime getAcceptTime() {
        return acceptTime;
    }

    public void setAcceptTime(LocalDateTime acceptTime) {
        this.acceptTime = acceptTime;
    }

    public Integer getDonationState() {
        return donationState;
    }

    public void setDonationState(Integer donationState) {
        this.donationState = donationState;
    }

    public String getBestowLogo() {
        return bestowLogo;
    }

    public void setBestowLogo(String bestowLogo) {
        this.bestowLogo = bestowLogo;
    }

    public Long getNodeID() {
        return nodeID;
    }

    public void setNodeID(Long nodeID) {
        this.nodeID = nodeID;
    }

    public String getNodeName() {
        return nodeName;
    }

    public void setNodeName(String nodeName) {
        this.nodeName = nodeName;
    }

    public Boolean getIsLogin() {
        return isLogin;
    }

    public void setIsLogin(Boolean isLogin) {
        this.isLogin = isLogin;
    }

    public DonationCouponInfoModel getDonationCouponInfo() {
        return donationCouponInfo;
    }

    public void setDonationCouponInfo(DonationCouponInfoModel donationCouponInfo) {
        this.donationCouponInfo = donationCouponInfo;
    }
}